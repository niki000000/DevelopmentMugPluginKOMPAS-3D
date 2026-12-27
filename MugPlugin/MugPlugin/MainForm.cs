namespace MugPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;
    using Core;
    using Wrapper;

    /// <summary>
    /// Отображает размеры, ограничения и состояние построения кружки.
    /// </summary>
    public sealed partial class MainForm : Form
    {
        /// <summary>
        /// Текущие размеры. Неверный текст представлен значением NaN.
        /// </summary>
        private readonly Parameters _parameters = new Parameters();

        /// <summary>Построитель, принадлежащий этой форме.</summary>
        private readonly MugBuilder _builder = new MugBuilder();

        /// <summary>
        /// Поля в порядке ввода с ключами из результата Validate.
        /// </summary>
        private readonly Dictionary<string, TextBox> _fields;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MainForm"/>.
        /// Заполняет поля до подписки на события изменения текста.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _fields = new Dictionary<string, TextBox>
            {
                { nameof(Parameters.HeightL), _heightTextBox },
                { nameof(Parameters.WallThicknessH), _wallTextBox },
                { nameof(Parameters.HandleThicknessM), _sectionTextBox },
                { nameof(Parameters.HandleOuterDiameterN), _handleTextBox },
                { nameof(Parameters.BodyDiameterR), _diameterTextBox },
                { nameof(Parameters.BottomThicknessB), _bottomTextBox },
                { nameof(Parameters.HandleOffsetS), _offsetTextBox },
            };

            _heightTextBox.Text = _parameters.HeightL.ToString();
            _wallTextBox.Text = _parameters.WallThicknessH.ToString();
            _sectionTextBox.Text = _parameters.HandleThicknessM.ToString();
            _handleTextBox.Text = _parameters.HandleOuterDiameterN.ToString();
            _diameterTextBox.Text = _parameters.BodyDiameterR.ToString();
            _bottomTextBox.Text = _parameters.BottomThicknessB.ToString();
            _offsetTextBox.Text = _parameters.HandleOffsetS.ToString();

            foreach (TextBox field in _fields.Values)
            {
                field.TextChanged += ParametersChanged;
            }

            _schemePictureBox.Image = ReadScheme();
            _buildButton.Click += BuildButtonClick;
            CheckInputs();
        }

        /// <summary>
        /// Копирует справочный чертёж из ресурсов приложения.
        /// </summary>
        /// <returns>Изображение, независимое от потока ресурсов.</returns>
        private static Bitmap ReadScheme()
        {
            const string Name = "MugPlugin.Assets.Mug.png";
            var assembly = typeof(MainForm).Assembly;
            using (Stream stream = assembly.GetManifestResourceStream(Name))
            using (var original = Image.FromStream(stream))
            {
                return new Bitmap(original);
            }
        }

        /// <summary>Реагирует на набор, вставку и удаление текста.</summary>
        /// <param name="sender">Поле ввода.</param>
        /// <param name="e">Данные события.</param>
        private void ParametersChanged(object sender, EventArgs e)
        {
            CheckInputs();
        }

        /// <summary>
        /// Заново считывает семь размеров перед каждой проверкой.
        /// </summary>
        /// <returns>Ошибки текущего ввода для модального окна.</returns>
        private Dictionary<string, string> CheckInputs()
        {
            _parameters.HeightL = Parameters.ParseInput(_heightTextBox.Text);
            _parameters.WallThicknessH =
                Parameters.ParseInput(_wallTextBox.Text);
            _parameters.HandleThicknessM =
                Parameters.ParseInput(_sectionTextBox.Text);
            _parameters.HandleOuterDiameterN =
                Parameters.ParseInput(_handleTextBox.Text);
            _parameters.BodyDiameterR =
                Parameters.ParseInput(_diameterTextBox.Text);
            _parameters.BottomThicknessB =
                Parameters.ParseInput(_bottomTextBox.Text);
            _parameters.HandleOffsetS =
                Parameters.ParseInput(_offsetTextBox.Text);

            var errors = _parameters.Validate();
            var invalid = new List<string>();
            foreach (var pair in _fields)
            {
                bool failed = errors.ContainsKey(pair.Key);
                pair.Value.BackColor = failed
                    ? Color.MistyRose
                    : SystemColors.Window;
                if (failed)
                {
                    invalid.Add(pair.Value.AccessibleName);
                }
            }

            UpdateRanges(errors.ContainsKey(nameof(Parameters.HeightL)));
            if (invalid.Count == 0)
            {
                SetStatus(
                    "Параметры заданы корректно. Готово к построению.",
                    Color.DarkGreen);
            }
            else
            {
                string names = string.Join(", ", invalid);
                SetStatus(
                    $"Проверьте {names}. Подробности по кнопке «Построить».",
                    Color.Firebrick);
            }

            return errors;
        }

        /// <summary>
        /// Обновляет подсказки, сохраняя исходный текст в полях.
        /// </summary>
        /// <param name="heightError">
        /// Размеры L и N несовместимы или высота задана неверно.
        /// </param>
        private void UpdateRanges(bool heightError)
        {
            double limit = _parameters.MaxHandleOffsetS;
            _offsetLimitLabel.Text = heightError || double.IsNaN(limit)
                ? "Проверьте L и N"
                : $"±{limit:G15} мм";

            UpdateHeightRange();
            UpdateHandleRange();
        }

        /// <summary>Вычисляет подсказку для L по N и S.</summary>
        private void UpdateHeightRange()
        {
            double minimum = _parameters.MinHeightL;
            double maximum = _parameters.MaxHeightL;
            if (double.IsNaN(minimum) || minimum > maximum)
            {
                _heightRangeLabel.Text = "Проверьте N и S";
            }
            else
            {
                // Округление внутрь гарантирует допустимость подсказки.
                double start = Math.Round(minimum * 1000, 9);
                double end = Math.Round(maximum * 1000, 9);
                double lowerHint = Math.Ceiling(start) / 1000;
                double upperHint = Math.Floor(end) / 1000;
                _heightRangeLabel.Text =
                    $"{lowerHint:0.###}–{upperHint:0.###} мм";
            }
        }

        /// <summary>Показывает пределы N с учётом M, L и S.</summary>
        private void UpdateHandleRange()
        {
            double height = _parameters.HeightL;
            double section = _parameters.HandleThicknessM;
            bool validSection = section >= Parameters.MinimumSection
                && section <= Parameters.MaximumSection;
            _openingLabel.Text = validSection
                ? $"N > {2 * section:G15} мм (2M)"
                : "N > 2M, проверьте M";

            if (double.IsNaN(height) || height < Parameters.MinimumHeight
                || height > Parameters.MaximumHeight)
            {
                _handleRangeLabel.Text = "Проверьте L";
                return;
            }

            double lower = _parameters.MinHandleOuterDiameterN;
            double upper = _parameters.MaxHandleOuterDiameterN;
            if (double.IsNaN(upper) || upper < lower
                || (validSection && upper <= 2 * section))
            {
                _handleRangeLabel.Text = "Проверьте M и S";
                return;
            }

            _handleRangeLabel.Text = validSection && 2 * section >= lower
                ? $"{2 * section:G15} < N ≤ {upper:G15} мм"
                : $"{lower:G15}–{upper:G15} мм";
        }

        /// <summary>
        /// Повторно проверяет данные до первого обращения к САПР.
        /// </summary>
        /// <param name="sender">Кнопка построения.</param>
        /// <param name="e">Данные события.</param>
        private void BuildButtonClick(object sender, EventArgs e)
        {
            var errors = CheckInputs();
            if (errors.Count != 0)
            {
                ShowErrors(errors);
                return;
            }

            _buildButton.Enabled = false;
            _inputGroup.Enabled = false;
            UseWaitCursor = true;
            SetStatus(
                "Строится новая деталь в КОМПАС-3D…",
                SystemColors.ControlText);
            _statusLabel.Refresh();

            try
            {
                _builder.Build(_parameters);
                SetStatus(
                    "Кружка построена. Деталь открыта в КОМПАС-3D.",
                    Color.DarkGreen);
            }
            catch (InvalidOperationException error)
            {
                UseWaitCursor = false;
                SetStatus("Построение прервано.", Color.Firebrick);
                MessageBox.Show(
                    this,
                    error.Message,
                    "Ошибка построения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                _inputGroup.Enabled = true;
                _buildButton.Enabled = true;
            }
        }

        /// <summary>
        /// Показывает каждую причину один раз и выбирает первое ошибочное
        /// поле.
        /// </summary>
        /// <param name="errors">Ошибки размеров.</param>
        private void ShowErrors(Dictionary<string, string> errors)
        {
            string separator = Environment.NewLine + Environment.NewLine;
            var messages = errors.Values
                .SelectMany(text => text.Split('\n'))
                .Select(text => text.Trim())
                .Distinct();
            string message = string.Join(separator, messages);
            MessageBox.Show(
                this,
                message,
                "Некорректные параметры",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            var field = _fields.First(pair => errors.ContainsKey(pair.Key));
            TextBox first = field.Value;
            first.Focus();
            first.SelectAll();
        }

        /// <summary>Обновляет текст и цвет единой строки состояния.</summary>
        /// <param name="message">Текст результата.</param>
        /// <param name="color">Цвет текста.</param>
        private void SetStatus(string message, Color color)
        {
            _statusLabel.Text = message;
            _statusLabel.ForeColor = color;
        }
    }
}
