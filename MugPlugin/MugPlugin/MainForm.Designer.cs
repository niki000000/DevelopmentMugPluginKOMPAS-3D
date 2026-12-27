namespace MugPlugin
{
    using System.Drawing;
    using System.Windows.Forms;

    /// <summary>Содержит элементы главного окна и их расположение.</summary>
    public sealed partial class MainForm
    {
        /// <summary>Основные области формы.</summary>
        private TableLayoutPanel _mainTable;

        /// <summary>Названия, значения и ограничения размеров.</summary>
        private TableLayoutPanel _inputTable;

        /// <summary>Подписи и значения зависимых диапазонов.</summary>
        private TableLayoutPanel _rangeTable;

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

        /// <summary>Подпись толщины дна.</summary>
        private Label _bottomLabel;

        /// <summary>Независимая толщина дна B.</summary>
        private TextBox _bottomTextBox;

        /// <summary>Допустимая толщина дна.</summary>
        private Label _bottomLimitLabel;

        /// <summary>Подпись смещения ручки.</summary>
        private Label _offsetLabel;

        /// <summary>Смещение ручки по высоте S.</summary>
        private TextBox _offsetTextBox;

        /// <summary>Пределы смещения при текущих L и N.</summary>
        private Label _offsetLimitLabel;

        /// <summary>Единицы измерения и направление смещения.</summary>
        private Label _unitLabel;

        /// <summary>Группа «Управление».</summary>
        private GroupBox _controlGroup;

        /// <summary>Кнопка создания новой детали.</summary>
        private Button _buildButton;

        /// <summary>Группа «Справочная схема изделия».</summary>
        private GroupBox _drawingGroup;

        /// <summary>Пояснение к схеме сечения.</summary>
        private Label _schemeLabel;

        /// <summary>Продольное сечение с семью размерами.</summary>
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
            _mainTable = new TableLayoutPanel();
            _inputTable = new TableLayoutPanel();
            _rangeTable = new TableLayoutPanel();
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
            _bottomLabel = new Label();
            _bottomTextBox = new TextBox();
            _bottomLimitLabel = new Label();
            _offsetLabel = new Label();
            _offsetTextBox = new TextBox();
            _offsetLimitLabel = new Label();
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
            _mainTable.SuspendLayout();
            _inputGroup.SuspendLayout();
            _inputTable.SuspendLayout();
            _controlGroup.SuspendLayout();
            _drawingGroup.SuspendLayout();
            _rangeGroup.SuspendLayout();
            _rangeTable.SuspendLayout();
            SuspendLayout();

            _mainTable.ColumnCount = 2;
            _mainTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 56F));
            _mainTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 44F));
            _mainTable.Controls.Add(_inputGroup, 0, 0);
            _mainTable.SetRowSpan(_inputGroup, 2);
            _mainTable.Controls.Add(_controlGroup, 0, 2);
            _mainTable.Controls.Add(_drawingGroup, 1, 0);
            _mainTable.Controls.Add(_rangeGroup, 1, 1);
            _mainTable.SetRowSpan(_rangeGroup, 2);
            _mainTable.Controls.Add(_statusLabel, 0, 3);
            _mainTable.SetColumnSpan(_statusLabel, 2);
            _mainTable.Dock = DockStyle.Fill;
            _mainTable.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            _mainTable.Name = "_mainTable";
            _mainTable.RowCount = 4;
            _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 67.9F));
            _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 5.8F));
            _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 17.5F));
            _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 8.8F));
            _mainTable.TabIndex = 0;
            _mainTable.TabStop = false;
            _mainTable.Padding = new Padding(4, 3, 5, 5);

            _inputGroup.Controls.Add(_inputTable);
            _inputGroup.Dock = DockStyle.Fill;
            _inputGroup.Margin = new Padding(5, 4, 5, 3);
            _inputGroup.Name = "_inputGroup";
            _inputGroup.Padding = new Padding(12, 2, 12, 7);
            _inputGroup.Text = "Ввод параметров кружки";
            _inputGroup.TabIndex = 0;
            _inputGroup.TabStop = false;

            _inputTable.ColumnCount = 3;
            _inputTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 46F));
            _inputTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 22F));
            _inputTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 32F));
            _inputTable.Controls.Add(_fieldLabel, 0, 0);
            _inputTable.Controls.Add(_valueLabel, 1, 0);
            _inputTable.Controls.Add(_ruleLabel, 2, 0);
            _inputTable.Controls.Add(_heightLabel, 0, 1);
            _inputTable.Controls.Add(_heightTextBox, 1, 1);
            _inputTable.Controls.Add(_heightLimitLabel, 2, 1);
            _inputTable.Controls.Add(_wallLabel, 0, 2);
            _inputTable.Controls.Add(_wallTextBox, 1, 2);
            _inputTable.Controls.Add(_wallLimitLabel, 2, 2);
            _inputTable.Controls.Add(_sectionLabel, 0, 3);
            _inputTable.Controls.Add(_sectionTextBox, 1, 3);
            _inputTable.Controls.Add(_sectionLimitLabel, 2, 3);
            _inputTable.Controls.Add(_handleLabel, 0, 4);
            _inputTable.Controls.Add(_handleTextBox, 1, 4);
            _inputTable.Controls.Add(_handleLimitLabel, 2, 4);
            _inputTable.Controls.Add(_diameterLabel, 0, 5);
            _inputTable.Controls.Add(_diameterTextBox, 1, 5);
            _inputTable.Controls.Add(_diameterLimitLabel, 2, 5);
            _inputTable.Controls.Add(_bottomLabel, 0, 6);
            _inputTable.Controls.Add(_bottomTextBox, 1, 6);
            _inputTable.Controls.Add(_bottomLimitLabel, 2, 6);
            _inputTable.Controls.Add(_offsetLabel, 0, 7);
            _inputTable.Controls.Add(_offsetTextBox, 1, 7);
            _inputTable.Controls.Add(_offsetLimitLabel, 2, 7);
            _inputTable.Controls.Add(_unitLabel, 0, 8);
            _inputTable.SetColumnSpan(_unitLabel, 3);
            _inputTable.Dock = DockStyle.Fill;
            _inputTable.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            _inputTable.Name = "_inputTable";
            _inputTable.RowCount = 9;
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            _inputTable.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            _inputTable.TabIndex = 0;
            _inputTable.TabStop = false;

            _fieldLabel.Dock = DockStyle.Fill;
            _fieldLabel.Margin = new Padding(3, 0, 3, 0);
            _fieldLabel.Name = "_fieldLabel";
            _fieldLabel.Text = "Параметр";
            _fieldLabel.TextAlign = ContentAlignment.MiddleLeft;

            _valueLabel.Dock = DockStyle.Fill;
            _valueLabel.Margin = new Padding(5, 0, 7, 0);
            _valueLabel.Name = "_valueLabel";
            _valueLabel.Text = "Значение";
            _valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            _ruleLabel.Dock = DockStyle.Fill;
            _ruleLabel.Margin = new Padding(7, 0, 2, 0);
            _ruleLabel.Name = "_ruleLabel";
            _ruleLabel.Text = "Ограничение";
            _ruleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightLabel.Dock = DockStyle.Fill;
            _heightLabel.Margin = new Padding(3, 0, 3, 0);
            _heightLabel.Name = "_heightLabel";
            _heightLabel.Text = "Высота кружки L";
            _heightLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _heightTextBox.Margin = new Padding(5, 3, 7, 3);
            _heightTextBox.Name = "_heightTextBox";
            _heightTextBox.AccessibleName = "L";
            _heightTextBox.TabIndex = 0;

            _heightLimitLabel.Dock = DockStyle.Fill;
            _heightLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _heightLimitLabel.Name = "_heightLimitLabel";
            _heightLimitLabel.Text = "70–200 мм";
            _heightLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _wallLabel.Dock = DockStyle.Fill;
            _wallLabel.Margin = new Padding(3, 0, 3, 0);
            _wallLabel.Name = "_wallLabel";
            _wallLabel.Text = "Толщина стенок H";
            _wallLabel.TextAlign = ContentAlignment.MiddleLeft;

            _wallTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _wallTextBox.Margin = new Padding(5, 3, 7, 3);
            _wallTextBox.Name = "_wallTextBox";
            _wallTextBox.AccessibleName = "H";
            _wallTextBox.TabIndex = 1;

            _wallLimitLabel.Dock = DockStyle.Fill;
            _wallLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _wallLimitLabel.Name = "_wallLimitLabel";
            _wallLimitLabel.Text = "4–10 мм";
            _wallLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _sectionLabel.Dock = DockStyle.Fill;
            _sectionLabel.Margin = new Padding(3, 0, 3, 0);
            _sectionLabel.Name = "_sectionLabel";
            _sectionLabel.Text = "Толщина ручки M";
            _sectionLabel.TextAlign = ContentAlignment.MiddleLeft;

            _sectionTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _sectionTextBox.Margin = new Padding(5, 3, 7, 3);
            _sectionTextBox.Name = "_sectionTextBox";
            _sectionTextBox.AccessibleName = "M";
            _sectionTextBox.TabIndex = 2;

            _sectionLimitLabel.Dock = DockStyle.Fill;
            _sectionLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _sectionLimitLabel.Name = "_sectionLimitLabel";
            _sectionLimitLabel.Text = "7–15 мм";
            _sectionLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleLabel.Dock = DockStyle.Fill;
            _handleLabel.Margin = new Padding(3, 0, 3, 0);
            _handleLabel.Name = "_handleLabel";
            _handleLabel.Text = "Наружный диаметр ручки N";
            _handleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _handleTextBox.Margin = new Padding(5, 3, 7, 3);
            _handleTextBox.Name = "_handleTextBox";
            _handleTextBox.AccessibleName = "N";
            _handleTextBox.TabIndex = 3;

            _handleLimitLabel.Dock = DockStyle.Fill;
            _handleLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _handleLimitLabel.Name = "_handleLimitLabel";
            _handleLimitLabel.Text = "0,3L ≤ N ≤ 0,9L";
            _handleLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _diameterLabel.Dock = DockStyle.Fill;
            _diameterLabel.Margin = new Padding(3, 0, 3, 0);
            _diameterLabel.Name = "_diameterLabel";
            _diameterLabel.Text = "Диаметр кружки R";
            _diameterLabel.TextAlign = ContentAlignment.MiddleLeft;

            _diameterTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _diameterTextBox.Margin = new Padding(5, 3, 7, 3);
            _diameterTextBox.Name = "_diameterTextBox";
            _diameterTextBox.AccessibleName = "R";
            _diameterTextBox.TabIndex = 4;

            _diameterLimitLabel.Dock = DockStyle.Fill;
            _diameterLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _diameterLimitLabel.Name = "_diameterLimitLabel";
            _diameterLimitLabel.Text = "70–150 мм";
            _diameterLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _bottomLabel.Dock = DockStyle.Fill;
            _bottomLabel.Margin = new Padding(3, 0, 3, 0);
            _bottomLabel.Name = "_bottomLabel";
            _bottomLabel.Text = "Толщина дна B";
            _bottomLabel.TextAlign = ContentAlignment.MiddleLeft;

            _bottomTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _bottomTextBox.Margin = new Padding(5, 3, 7, 3);
            _bottomTextBox.Name = "_bottomTextBox";
            _bottomTextBox.AccessibleName = "B";
            _bottomTextBox.TabIndex = 5;

            _bottomLimitLabel.Dock = DockStyle.Fill;
            _bottomLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _bottomLimitLabel.Name = "_bottomLimitLabel";
            _bottomLimitLabel.Text = "4–10 мм";
            _bottomLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _offsetLabel.Dock = DockStyle.Fill;
            _offsetLabel.Margin = new Padding(3, 0, 3, 0);
            _offsetLabel.Name = "_offsetLabel";
            _offsetLabel.Text = "Смещение ручки S";
            _offsetLabel.TextAlign = ContentAlignment.MiddleLeft;

            _offsetTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _offsetTextBox.Margin = new Padding(5, 3, 7, 3);
            _offsetTextBox.Name = "_offsetTextBox";
            _offsetTextBox.AccessibleName = "S";
            _offsetTextBox.TabIndex = 6;

            _offsetLimitLabel.Dock = DockStyle.Fill;
            _offsetLimitLabel.Margin = new Padding(7, 0, 2, 0);
            _offsetLimitLabel.Name = "_offsetLimitLabel";
            _offsetLimitLabel.AutoEllipsis = true;
            _offsetLimitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _unitLabel.Dock = DockStyle.Fill;
            _unitLabel.Margin = new Padding(3, 0, 3, 0);
            _unitLabel.Name = "_unitLabel";
            _unitLabel.Text =
                "Размеры в мм. S от середины корпуса, «+» вверх, «−» вниз.";
            _unitLabel.TextAlign = ContentAlignment.MiddleLeft;

            _controlGroup.Controls.Add(_buildButton);
            _controlGroup.Dock = DockStyle.Fill;
            _controlGroup.Margin = new Padding(5, 4, 5, 3);
            _controlGroup.Name = "_controlGroup";
            _controlGroup.Padding = new Padding(16, 13, 16, 17);
            _controlGroup.Text = "Управление";
            _controlGroup.TabIndex = 1;
            _controlGroup.TabStop = false;

            _buildButton.Dock = DockStyle.Fill;
            _buildButton.Name = "_buildButton";
            _buildButton.Text = "Построить";
            _buildButton.TabIndex = 0;
            _buildButton.UseVisualStyleBackColor = true;

            _drawingGroup.Controls.Add(_schemePictureBox);
            _drawingGroup.Controls.Add(_schemeLabel);
            _drawingGroup.Dock = DockStyle.Fill;
            _drawingGroup.Margin = new Padding(5, 4, 5, 3);
            _drawingGroup.Name = "_drawingGroup";
            _drawingGroup.Padding = new Padding(13, 3, 13, 10);
            _drawingGroup.Text = "Справочная схема изделия";
            _drawingGroup.TabIndex = 2;
            _drawingGroup.TabStop = false;

            _schemeLabel.Dock = DockStyle.Top;
            _schemeLabel.Name = "_schemeLabel";
            _schemeLabel.Height = 29;
            _schemeLabel.Text = "Разрез кружки. На схеме S > 0.";
            _schemeLabel.TextAlign = ContentAlignment.MiddleLeft;

            _schemePictureBox.Dock = DockStyle.Fill;
            _schemePictureBox.Name = "_schemePictureBox";
            _schemePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            _schemePictureBox.TabStop = false;
            _schemePictureBox.AccessibleName =
                "Сечение кружки с размерами L, H, M, N, R, B и S";

            _rangeGroup.Controls.Add(_rangeTable);
            _rangeGroup.Dock = DockStyle.Fill;
            _rangeGroup.Margin = new Padding(5, 4, 5, 3);
            _rangeGroup.Name = "_rangeGroup";
            _rangeGroup.Padding = new Padding(12, 3, 10, 7);
            _rangeGroup.Text = "Расчёт зависимых параметров";
            _rangeGroup.TabIndex = 3;
            _rangeGroup.TabStop = false;

            _rangeTable.ColumnCount = 2;
            _rangeTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 32F));
            _rangeTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 68F));
            _rangeTable.Controls.Add(_heightRangeTitleLabel, 0, 0);
            _rangeTable.Controls.Add(_heightRangeLabel, 1, 0);
            _rangeTable.Controls.Add(_handleRangeTitleLabel, 0, 1);
            _rangeTable.Controls.Add(_handleRangeLabel, 1, 1);
            _rangeTable.Controls.Add(_openingTitleLabel, 0, 2);
            _rangeTable.Controls.Add(_openingLabel, 1, 2);
            _rangeTable.Dock = DockStyle.Fill;
            _rangeTable.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            _rangeTable.Name = "_rangeTable";
            _rangeTable.RowCount = 3;
            _rangeTable.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33333F));
            _rangeTable.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33333F));
            _rangeTable.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33334F));
            _rangeTable.TabIndex = 0;
            _rangeTable.TabStop = false;

            _heightRangeTitleLabel.Dock = DockStyle.Fill;
            _heightRangeTitleLabel.Margin = new Padding(3, 0, 3, 0);
            _heightRangeTitleLabel.Name = "_heightRangeTitleLabel";
            _heightRangeTitleLabel.Text = "Диапазон L";
            _heightRangeTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _heightRangeLabel.Dock = DockStyle.Fill;
            _heightRangeLabel.Margin = new Padding(3, 0, 3, 0);
            _heightRangeLabel.Name = "_heightRangeLabel";
            _heightRangeLabel.TextAlign = ContentAlignment.MiddleLeft;
            _heightRangeLabel.AutoEllipsis = true;

            _handleRangeTitleLabel.Dock = DockStyle.Fill;
            _handleRangeTitleLabel.Margin = new Padding(3, 0, 3, 0);
            _handleRangeTitleLabel.Name = "_handleRangeTitleLabel";
            _handleRangeTitleLabel.Text = "Диапазон N";
            _handleRangeTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _handleRangeLabel.Dock = DockStyle.Fill;
            _handleRangeLabel.Margin = new Padding(3, 0, 3, 0);
            _handleRangeLabel.Name = "_handleRangeLabel";
            _handleRangeLabel.TextAlign = ContentAlignment.MiddleLeft;
            _handleRangeLabel.AutoEllipsis = true;

            _openingTitleLabel.Dock = DockStyle.Fill;
            _openingTitleLabel.Margin = new Padding(3, 0, 3, 0);
            _openingTitleLabel.Name = "_openingTitleLabel";
            _openingTitleLabel.Text = "Условие N";
            _openingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            _openingLabel.Dock = DockStyle.Fill;
            _openingLabel.Margin = new Padding(3, 0, 3, 0);
            _openingLabel.Name = "_openingLabel";
            _openingLabel.TextAlign = ContentAlignment.MiddleLeft;
            _openingLabel.AutoEllipsis = true;

            _statusLabel.Dock = DockStyle.Fill;
            _statusLabel.Margin = new Padding(5, 5, 5, 5);
            _statusLabel.Name = "_statusLabel";
            _statusLabel.AccessibleName = "Состояние";
            _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            _statusLabel.BorderStyle = BorderStyle.FixedSingle;
            _statusLabel.Padding = new Padding(8, 0, 0, 0);

            AcceptButton = _buildButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(914, 563);
            Controls.Add(_mainTable);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Кружка — КОМПАС-3D";
            _rangeTable.ResumeLayout(false);
            _rangeGroup.ResumeLayout(false);
            _drawingGroup.ResumeLayout(false);
            _controlGroup.ResumeLayout(false);
            _inputTable.ResumeLayout(false);
            _inputTable.PerformLayout();
            _inputGroup.ResumeLayout(false);
            _mainTable.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
