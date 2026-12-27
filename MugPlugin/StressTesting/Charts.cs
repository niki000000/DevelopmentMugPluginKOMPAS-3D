namespace StressTesting
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Linq;

    /// <summary>Строит графики по журналу после завершения замеров.</summary>
    internal static class Charts
    {
        /// <summary>Отступ слева для подписей шкалы значений.</summary>
        private const int Left = 152;

        /// <summary>Ширина области данных в пикселях.</summary>
        private const int Width = 1050;

        /// <summary>Высота области данных в пикселях.</summary>
        private const int Height = 490;

        /// <summary>Ордината горизонтальной оси в пикселях.</summary>
        private const int BaseLine = 580;

        /// <summary>Создаёт три рисунка рядом с исходной таблицей.</summary>
        /// <param name="path">Путь к журналу текущего прогона.</param>
        internal static void Save(string path)
        {
            var time = new List<double>();
            var memory = new List<double>();
            var processor = new List<double>();
            foreach (string row in File.ReadLines(path).Skip(1))
            {
                string[] cells = row.Split('\t');
                time.Add(double.Parse(cells[1]));
                memory.Add(double.Parse(cells[2]));
                processor.Add(double.Parse(cells[3]));
            }

            string folder = Path.GetDirectoryName(path);
            Draw(
                Path.Combine(folder, "Memory.png"),
                memory,
                "Занятая оперативная память, ГБ");
            Draw(
                Path.Combine(folder, "Cpu.png"),
                processor,
                "Загрузка процессора, %");

            // Интервалы по 100 мс укрупняются для длинных построений.
            int scale = (int)Math.Ceiling(time.Max() / 1000);
            int step = 100 * Math.Max(1, scale);
            int last = Math.Max(1, (int)Math.Ceiling(time.Max() / step));
            var counts = new double[last];
            foreach (double value in time)
            {
                int index = Math.Max(0, (int)Math.Ceiling(value / step) - 1);
                counts[index]++;
            }

            Draw(
                Path.Combine(folder, "Duration.png"),
                counts,
                "Количество построенных деталей",
                step);
        }

        /// <summary>Выбирает шаг шкалы из ряда 1, 2, 5, 10.</summary>
        /// <param name="target">Минимальный шаг.</param>
        /// <returns>Округлённый вверх шаг.</returns>
        private static double TickStep(double target)
        {
            double factor = Math.Pow(10, Math.Floor(Math.Log10(target)));
            var steps = new[] { 1, 2, 5, 10 };
            return factor * steps.First(value => value * factor >= target);
        }

        /// <summary>Рисует ряд данных или гистограмму длительности.</summary>
        /// <param name="path">Имя выходного рисунка.</param>
        /// <param name="values">Значения в порядке измерения.</param>
        /// <param name="title">Название вертикальной шкалы.</param>
        /// <param name="bin">Шаг в мс или ноль для графика.</param>
        private static void Draw(
            string path,
            IList<double> values,
            string title,
            int bin = 0)
        {
            bool histogram = bin > 0;
            double low = histogram ? 0 : values.Min();
            double high = values.Max();
            double unit = histogram ? 1 : 0.0001;
            double tick = TickStep(Math.Max(unit, (high - low) / 6));
            double start = Math.Max(0, Math.Floor(low / tick) - 1) * tick;
            int rows = Math.Max(2, (int)Math.Ceiling((high - start) / tick));
            double span = rows * tick;
            int columns = histogram ? values.Count : values.Count - 1;
            float dx = (float)Width / Math.Max(1, columns);

            using (var bitmap = new Bitmap(1300, 700))
            using (var canvas = Graphics.FromImage(bitmap))
            using (var text = new Font("Segoe UI", 22, GraphicsUnit.Pixel))
            using (var heading = new Font(
                "Segoe UI",
                34,
                FontStyle.Bold,
                GraphicsUnit.Pixel))
            using (var align = new StringFormat())
            {
                canvas.Clear(Color.White);
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.DrawString(title, heading, Brushes.Black, Left, 15);
                align.LineAlignment = StringAlignment.Center;
                align.Alignment = StringAlignment.Far;
                for (int i = 0; i <= rows; i++)
                {
                    float y = BaseLine - ((float)i * Height / rows);
                    string label = (start + (i * tick)).ToString("0.####");
                    canvas.DrawLine(Pens.LightGray, Left, y, Left + Width, y);
                    canvas.DrawString(
                        label,
                        text,
                        Brushes.Black,
                        Left - 15,
                        y,
                        align);
                }

                align.Alignment = StringAlignment.Center;
                int stride = histogram
                    ? 1
                    : (int)TickStep(Math.Max(1, columns / 9.0));
                int first = histogram ? 0 : 1;
                int last = histogram ? columns : values.Count;
                int position = first;
                while (position <= last)
                {
                    int number = histogram ? position * bin : position;
                    float x = Left + ((position - first) * dx);
                    canvas.DrawLine(Pens.LightGray, x, 90, x, BaseLine);
                    canvas.DrawString(
                        number.ToString(),
                        text,
                        Brushes.Black,
                        x,
                        BaseLine + 25,
                        align);
                    position = ((position / stride) + 1) * stride;
                }

                string axis = histogram
                    ? "Время построения, мс"
                    : "Номер построения";
                canvas.DrawString(
                    axis,
                    text,
                    Brushes.Black,
                    Left + (Width / 2),
                    BaseLine + 74,
                    align);
                canvas.DrawLine(Pens.Black, Left, 90, Left, BaseLine);
                canvas.DrawLine(
                    Pens.Black,
                    Left,
                    BaseLine,
                    Left + Width,
                    BaseLine);

                DrawSeries(canvas, values, start, span, dx, histogram);
                bitmap.Save(path, ImageFormat.Png);
            }
        }

        /// <summary>Отображает значения на подготовленной сетке.</summary>
        /// <param name="canvas">Область рисования.</param>
        /// <param name="values">Данные измерений или частоты.</param>
        /// <param name="start">Начало вертикальной шкалы.</param>
        /// <param name="span">Размах вертикальной шкалы.</param>
        /// <param name="dx">Шаг по горизонтали в пикселях.</param>
        /// <param name="histogram">Признак столбчатой диаграммы.</param>
        private static void DrawSeries(
            Graphics canvas,
            IList<double> values,
            double start,
            double span,
            float dx,
            bool histogram)
        {
            using (var stroke = new Pen(Color.SteelBlue, 3))
            {
                var previous = PointF.Empty;
                for (int i = 0; i < values.Count; i++)
                {
                    float x = Left + (i * dx);
                    float h = (float)((values[i] - start) * Height / span);
                    float y = BaseLine - h;
                    if (histogram)
                    {
                        canvas.FillRectangle(
                            Brushes.Teal,
                            x + 1,
                            y,
                            dx - 2,
                            h);
                    }
                    else
                    {
                        if (i > 0)
                        {
                            canvas.DrawLine(
                                stroke,
                                previous,
                                new PointF(x, y));
                        }

                        if (values.Count <= 100)
                        {
                            canvas.FillEllipse(
                                Brushes.SteelBlue,
                                x - 4,
                                y - 4,
                                8,
                                8);
                        }

                        previous = new PointF(x, y);
                    }
                }
            }
        }
    }
}
