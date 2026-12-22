namespace MugPlugin
{
    using System.Drawing;
    using System.Windows.Forms;

    /// <summary>Содержит элементы главного окна и их расположение.</summary>
    public sealed partial class MainForm
    {
        /// <summary>Группа «Ввод параметров кружки».</summary>
        private GroupBox _inputGroup;

        /// <summary>Подпись «Параметр».</summary>
        private Label _fieldLabel;

        /// <summary>Подпись «Значение».</summary>
        private Label _valueLabel;

        /// <summary>Подпись «Ограничение».</summary>
        private Label _ruleLabel;

        /// <summary>Подпись «Высота кружки L».</summary>
        private Label _heightLabel;

        /// <summary>Поле размера L.</summary>
        private TextBox _heightTextBox;

        /// <summary>Подпись «70–200 мм».</summary>
        private Label _heightLimitLabel;

        /// <summary>Подпись «Толщина стенок H».</summary>
        private Label _wallLabel;

        /// <summary>Поле размера H.</summary>
        private TextBox _wallTextBox;

        /// <summary>Подпись «4–10 мм».</summary>
        private Label _wallLimitLabel;

        /// <summary>Подпись «Толщина ручки M».</summary>
        private Label _sectionLabel;

        /// <summary>Поле размера M.</summary>
        private TextBox _sectionTextBox;

        /// <summary>Подпись «7–15 мм».</summary>
        private Label _sectionLimitLabel;

        /// <summary>Подпись «Наружный диаметр ручки N».</summary>
        private Label _handleLabel;

        /// <summary>Поле размера N.</summary>
        private TextBox _handleTextBox;

        /// <summary>Подпись «0,3L ≤ N ≤ 0,9L».</summary>
        private Label _handleLimitLabel;

        /// <summary>Подпись «Диаметр кружки R».</summary>
        private Label _diameterLabel;

        /// <summary>Поле размера R.</summary>
        private TextBox _diameterTextBox;

        /// <summary>Подпись «70–150 мм».</summary>
        private Label _diameterLimitLabel;

        /// <summary>
        /// Подпись «Все размеры в мм. Толщина дна равна H.».
        /// </summary>
        private Label _unitLabel;

        /// <summary>Группа «Управление».</summary>
        private GroupBox _controlGroup;

        /// <summary>Кнопка создания новой детали.</summary>
        private Button _buildButton;

        /// <summary>Группа «Справочная схема изделия».</summary>
        private GroupBox _drawingGroup;

        /// <summary>Подпись «Схема не изменяется при вводе.».</summary>
        private Label _schemeLabel;

        /// <summary>Чертёж кружки из проекта системы.</summary>
        private PictureBox _schemePictureBox;

        /// <summary>Группа «Расчёт зависимых параметров».</summary>
        private GroupBox _rangeGroup;

        /// <summary>Подпись «Диапазон L».</summary>
        private Label _heightRangeTitleLabel;

        /// <summary>Результат расчёта «Диапазон L».</summary>
        private Label _heightRangeLabel;

        /// <summary>Подпись «Диапазон N».</summary>
        private Label _handleRangeTitleLabel;

        /// <summary>Результат расчёта «Диапазон N».</summary>
        private Label _handleRangeLabel;

        /// <summary>Подпись «Условие N».</summary>
        private Label _openingTitleLabel;

        /// <summary>Результат расчёта «Условие N».</summary>
        private Label _openingLabel;

        /// <summary>Состояние ввода и построения.</summary>
        private Label _statusLabel;

        /// <summary>Освобождает копию чертежа вместе с формой.</summary>
        /// <param name="disposing">
        /// Признак явного освобождения ресурсов.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && _schemePictureBox != null)
            {
                _schemePictureBox.Image?.Dispose();
                _schemePictureBox.Image = null;
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Создаёт и размещает стандартные элементы Windows Forms.
        /// </summary>
        private void InitializeComponent()
        {
            _inputGroup = new GroupBox();
            _fieldLabel = new Label();
            _valueLabel = new Label();
            _ruleLabel = new Label();
            _heightLabel = new Label();
            _heightTextBox = new TextBox();
            _heightLimitLabel = new Label();
            _wallLabel = new Label();
            _wallTextBox = new TextBox();
            _wallLimitLabel = new Label();
            _sectionLabel = new Label();
            _sectionTextBox = new TextBox();
            _sectionLimitLabel = new Label();
            _handleLabel = new Label();
            _handleTextBox = new TextBox();
            _handleLimitLabel = new Label();
            _diameterLabel = new Label();
            _diameterTextBox = new TextBox();
            _diameterLimitLabel = new Label();
            _unitLabel = new Label();
            _controlGroup = new GroupBox();
            _buildButton = new Button();
            _drawingGroup = new GroupBox();
            _schemeLabel = new Label();
            _schemePictureBox = new PictureBox();
            _rangeGroup = new GroupBox();
            _heightRangeTitleLabel = new Label();
            _heightRangeLabel = new Label();
            _handleRangeTitleLabel = new Label();
            _handleRangeLabel = new Label();
            _openingTitleLabel = new Label();
            _openingLabel = new Label();
            _statusLabel = new Label();
            _inputGroup.SuspendLayout();
            _controlGroup.SuspendLayout();
            _drawingGroup.SuspendLayout();
            _rangeGroup.SuspendLayout();
            SuspendLayout();

            _inputGroup.Controls.Add(_fieldLabel);
            _inputGroup.Controls.Add(_valueLabel);
            _inputGroup.Controls.Add(_ruleLabel);
            _inputGroup.Controls.Add(_heightLabel);
            _inputGroup.Controls.Add(_heightTextBox);
            _inputGroup.Controls.Add(_heightLimitLabel);
            _inputGroup.Controls.Add(_wallLabel);
            _inputGroup.Controls.Add(_wallTextBox);
            _inputGroup.Controls.Add(_wallLimitLabel);
            _inputGroup.Controls.Add(_sectionLabel);
            _inputGroup.Controls.Add(_sectionTextBox);
            _inputGroup.Controls.Add(_sectionLimitLabel);
            _inputGroup.Controls.Add(_handleLabel);
            _inputGroup.Controls.Add(_handleTextBox);
            _inputGroup.Controls.Add(_handleLimitLabel);
            _inputGroup.Controls.Add(_diameterLabel);
            _inputGroup.Controls.Add(_diameterTextBox);
            _inputGroup.Controls.Add(_diameterLimitLabel);
            _inputGroup.Controls.Add(_unitLabel);
            _inputGroup.Location = new Point(9, 7);
            _inputGroup.Name = "_inputGroup";
            _inputGroup.Size = new Size(495, 402);
            _inputGroup.Text = "Ввод параметров кружки";
            _inputGroup.TabIndex = 0;
            _inputGroup.TabStop = false;

            _fieldLabel.Location = new Point(16, 20);
            _fieldLabel.Name = "_fieldLabel";
            _fieldLabel.Size = new Size(201, 22);
            _fieldLabel.Text = "Параметр";
            _fieldLabel.TextAlign = ContentAlignment.MiddleLeft;

            _valueLabel.Location = new Point(225, 20);
            _valueLabel.Name = "_valueLabel";
            _valueLabel.Size = new Size(85, 22);
            _valueLabel.Text = "Значение";
            _valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            _ruleLabel.Location = new Point(326, 20);
            _ruleLabel.Name = "_ruleLabel";
            _ruleLabel.Size = new Size(150, 22);
            _ruleLabel.Text = "Ограничение";
            _ruleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightLabel.Location = new Point(16, 49);
            _heightLabel.Name = "_heightLabel";
            _heightLabel.Size = new Size(207, 27);
            _heightLabel.Text = "Высота кружки L";
            _heightLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightTextBox.Location = new Point(225, 51);
            _heightTextBox.Name = "_heightTextBox";
            _heightTextBox.Size = new Size(84, 25);
            _heightTextBox.AccessibleName = "L";
            _heightTextBox.TabIndex = 0;

            _heightLimitLabel.Location = new Point(326, 49);
            _heightLimitLabel.Name = "_heightLimitLabel";
            _heightLimitLabel.Size = new Size(155, 27);
            _heightLimitLabel.Text = "70–200 мм";
            _heightLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _wallLabel.Location = new Point(16, 114);
            _wallLabel.Name = "_wallLabel";
            _wallLabel.Size = new Size(207, 27);
            _wallLabel.Text = "Толщина стенок H";
            _wallLabel.TextAlign = ContentAlignment.MiddleLeft;

            _wallTextBox.Location = new Point(225, 116);
            _wallTextBox.Name = "_wallTextBox";
            _wallTextBox.Size = new Size(84, 25);
            _wallTextBox.AccessibleName = "H";
            _wallTextBox.TabIndex = 1;

            _wallLimitLabel.Location = new Point(326, 114);
            _wallLimitLabel.Name = "_wallLimitLabel";
            _wallLimitLabel.Size = new Size(155, 27);
            _wallLimitLabel.Text = "4–10 мм";
            _wallLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _sectionLabel.Location = new Point(16, 179);
            _sectionLabel.Name = "_sectionLabel";
            _sectionLabel.Size = new Size(207, 27);
            _sectionLabel.Text = "Толщина ручки M";
            _sectionLabel.TextAlign = ContentAlignment.MiddleLeft;

            _sectionTextBox.Location = new Point(225, 181);
            _sectionTextBox.Name = "_sectionTextBox";
            _sectionTextBox.Size = new Size(84, 25);
            _sectionTextBox.AccessibleName = "M";
            _sectionTextBox.TabIndex = 2;

            _sectionLimitLabel.Location = new Point(326, 179);
            _sectionLimitLabel.Name = "_sectionLimitLabel";
            _sectionLimitLabel.Size = new Size(155, 27);
            _sectionLimitLabel.Text = "7–15 мм";
            _sectionLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleLabel.Location = new Point(16, 244);
            _handleLabel.Name = "_handleLabel";
            _handleLabel.Size = new Size(207, 27);
            _handleLabel.Text = "Наружный диаметр ручки N";
            _handleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleTextBox.Location = new Point(225, 246);
            _handleTextBox.Name = "_handleTextBox";
            _handleTextBox.Size = new Size(84, 25);
            _handleTextBox.AccessibleName = "N";
            _handleTextBox.TabIndex = 3;

            _handleLimitLabel.Location = new Point(326, 244);
            _handleLimitLabel.Name = "_handleLimitLabel";
            _handleLimitLabel.Size = new Size(155, 27);
            _handleLimitLabel.Text = "0,3L ≤ N ≤ 0,9L";
            _handleLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _diameterLabel.Location = new Point(16, 309);
            _diameterLabel.Name = "_diameterLabel";
            _diameterLabel.Size = new Size(207, 27);
            _diameterLabel.Text = "Диаметр кружки R";
            _diameterLabel.TextAlign = ContentAlignment.MiddleLeft;

            _diameterTextBox.Location = new Point(225, 311);
            _diameterTextBox.Name = "_diameterTextBox";
            _diameterTextBox.Size = new Size(84, 25);
            _diameterTextBox.AccessibleName = "R";
            _diameterTextBox.TabIndex = 4;

            _diameterLimitLabel.Location = new Point(326, 309);
            _diameterLimitLabel.Name = "_diameterLimitLabel";
            _diameterLimitLabel.Size = new Size(155, 27);
            _diameterLimitLabel.Text = "70–150 мм";
            _diameterLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _unitLabel.Location = new Point(16, 362);
            _unitLabel.Name = "_unitLabel";
            _unitLabel.Size = new Size(465, 27);
            _unitLabel.Text = "Все размеры в мм. Толщина дна равна H.";
            _unitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _controlGroup.Controls.Add(_buildButton);
            _controlGroup.Location = new Point(9, 416);
            _controlGroup.Name = "_controlGroup";
            _controlGroup.Size = new Size(495, 90);
            _controlGroup.Text = "Управление";
            _controlGroup.TabIndex = 1;
            _controlGroup.TabStop = false;

            _buildButton.Location = new Point(16, 31);
            _buildButton.Name = "_buildButton";
            _buildButton.Size = new Size(463, 40);
            _buildButton.Text = "Построить";
            _buildButton.TabIndex = 0;
            _buildButton.UseVisualStyleBackColor = true;

            _drawingGroup.Controls.Add(_schemeLabel);
            _drawingGroup.Controls.Add(_schemePictureBox);
            _drawingGroup.Location = new Point(514, 7);
            _drawingGroup.Name = "_drawingGroup";
            _drawingGroup.Size = new Size(390, 370);
            _drawingGroup.Text = "Справочная схема изделия";
            _drawingGroup.TabIndex = 2;
            _drawingGroup.TabStop = false;

            _schemeLabel.Location = new Point(14, 20);
            _schemeLabel.Name = "_schemeLabel";
            _schemeLabel.Size = new Size(362, 23);
            _schemeLabel.Text = "Схема не изменяется при вводе.";
            _schemeLabel.TextAlign = ContentAlignment.MiddleLeft;

            _schemePictureBox.Location = new Point(13, 48);
            _schemePictureBox.Name = "_schemePictureBox";
            _schemePictureBox.Size = new Size(364, 311);
            _schemePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            _schemePictureBox.TabStop = false;
            _schemePictureBox.AccessibleName = "Чертёж L, H, M, N, R";

            _rangeGroup.Controls.Add(_heightRangeTitleLabel);
            _rangeGroup.Controls.Add(_heightRangeLabel);
            _rangeGroup.Controls.Add(_handleRangeTitleLabel);
            _rangeGroup.Controls.Add(_handleRangeLabel);
            _rangeGroup.Controls.Add(_openingTitleLabel);
            _rangeGroup.Controls.Add(_openingLabel);
            _rangeGroup.Location = new Point(514, 384);
            _rangeGroup.Name = "_rangeGroup";
            _rangeGroup.Size = new Size(390, 122);
            _rangeGroup.Text = "Расчёт зависимых параметров";
            _rangeGroup.TabIndex = 3;
            _rangeGroup.TabStop = false;

            _heightRangeTitleLabel.Location = new Point(15, 23);
            _heightRangeTitleLabel.Name = "_heightRangeTitleLabel";
            _heightRangeTitleLabel.Size = new Size(113, 26);
            _heightRangeTitleLabel.Text = "Диапазон L";
            _heightRangeTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightRangeLabel.Location = new Point(131, 23);
            _heightRangeLabel.Name = "_heightRangeLabel";
            _heightRangeLabel.Size = new Size(246, 26);
            _heightRangeLabel.TextAlign = ContentAlignment.MiddleLeft;
            _heightRangeLabel.AutoEllipsis = true;

            _handleRangeTitleLabel.Location = new Point(15, 54);
            _handleRangeTitleLabel.Name = "_handleRangeTitleLabel";
            _handleRangeTitleLabel.Size = new Size(113, 26);
            _handleRangeTitleLabel.Text = "Диапазон N";
            _handleRangeTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleRangeLabel.Location = new Point(131, 54);
            _handleRangeLabel.Name = "_handleRangeLabel";
            _handleRangeLabel.Size = new Size(246, 26);
            _handleRangeLabel.TextAlign = ContentAlignment.MiddleLeft;
            _handleRangeLabel.AutoEllipsis = true;

            _openingTitleLabel.Location = new Point(15, 85);
            _openingTitleLabel.Name = "_openingTitleLabel";
            _openingTitleLabel.Size = new Size(113, 26);
            _openingTitleLabel.Text = "Условие N";
            _openingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _openingLabel.Location = new Point(131, 85);
            _openingLabel.Name = "_openingLabel";
            _openingLabel.Size = new Size(246, 26);
            _openingLabel.TextAlign = ContentAlignment.MiddleLeft;
            _openingLabel.AutoEllipsis = true;

            _statusLabel.Location = new Point(9, 515);
            _statusLabel.Name = "_statusLabel";
            _statusLabel.Size = new Size(895, 38);
            _statusLabel.AccessibleName = "Состояние";
            _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            _statusLabel.BorderStyle = BorderStyle.FixedSingle;
            _statusLabel.Padding = new Padding(8, 0, 0, 0);

            AcceptButton = _buildButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(914, 563);
            Controls.Add(_inputGroup);
            Controls.Add(_controlGroup);
            Controls.Add(_drawingGroup);
            Controls.Add(_rangeGroup);
            Controls.Add(_statusLabel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Кружка — КОМПАС-3D";
            _inputGroup.ResumeLayout(false);
            _controlGroup.ResumeLayout(false);
            _drawingGroup.ResumeLayout(false);
            _rangeGroup.ResumeLayout(false);
            _inputGroup.PerformLayout();
            ResumeLayout(false);
        }
    }
}
