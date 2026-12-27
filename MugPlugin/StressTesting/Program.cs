namespace StressTesting
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Text;
    using Core;
    using Wrapper;

    /// <summary>Многократное построение кружки в КОМПАС-3D.</summary>
    internal static class Program
    {
        /// <summary>Запрос остановки после текущей детали.</summary>
        private static volatile bool _stopRequested;

        /// <summary>Запускает серию построений в потоке STA.</summary>
        /// <param name="args">Необязательное число итераций.</param>
        /// <returns>Ноль при успешном завершении серии.</returns>
        [STAThread]
        private static int Main(string[] args)
        {
            int limit = 0;
            if (args.Length > 1 || (args.Length == 1
                && (!int.TryParse(args[0], out limit) || limit < 1)))
            {
                Console.Error.WriteLine(
                    "Укажите одно положительное число или опустите его.");
                return 2;
            }

            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
            {
                Console.Error.WriteLine("Нужны Windows и КОМПАС-3D.");
                return 1;
            }

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Console.CancelKeyPress += StopTesting;
            try
            {
                string directory = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "TestResults",
                    DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff"));
                Directory.CreateDirectory(directory);
                Console.WriteLine($"Результаты в папке {directory}");
                Console.WriteLine("Для остановки нажмите Ctrl+C.");
                RunSeries(directory, limit);
                return 0;
            }
            catch (Exception error) when (error is InvalidOperationException
                || error is IOException
                || error is UnauthorizedAccessException
                || error is ExternalException)
            {
                Console.Error.WriteLine(error.Message);
                return 1;
            }
            finally
            {
                Console.CancelKeyPress -= StopTesting;
            }
        }

        /// <summary>Сохраняет результаты после каждого построения.</summary>
        /// <param name="directory">Отдельная папка этой серии.</param>
        /// <param name="limit">Число итераций или 0 до Ctrl+C.</param>
        private static void RunSeries(string directory, int limit)
        {
            var parameters = new Parameters
            {
                HeightL = 135,
                WallThicknessH = 7,
                HandleThicknessM = 11,
                HandleOuterDiameterN = 81,
                BodyDiameterR = 110,
                BottomThicknessB = 7,
                HandleOffsetS = 0,
            };
            var builder = new MugBuilder();
            string path = Path.Combine(directory, "Measurements.tsv");
            int count = 0;
            using (var stream = new FileStream(
                path,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.Read))
            using (var writer = new StreamWriter(stream, Encoding.UTF8))
            {
                writer.AutoFlush = true;
                const string Header = "Итерация\tВремя, мс\tОЗУ, ГБ\tЦП, %";
                writer.WriteLine(Header);
                Console.WriteLine(Header);
                while (!_stopRequested && (limit == 0 || count < limit))
                {
                    var load = new SystemLoad();
                    TimeSpan time = builder.Build(
                        parameters,
                        closeAfterBuild: true);
                    double cpu = load.ReadProcessor();
                    double memory = SystemLoad.ReadMemory();
                    count++;
                    string line = $"{count}\t{time.TotalMilliseconds:F3}" +
                        $"\t{memory:F4}\t{cpu:F2}";
                    writer.WriteLine(line);
                    Console.WriteLine(line);
                }
            }

            if (count > 0)
            {
                Charts.Save(path);
            }

            Console.WriteLine($"Завершено построений — {count}.");
        }

        /// <summary>Завершает начатое построение и запись.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Событие остановки консоли.</param>
        private static void StopTesting(
            object sender,
            ConsoleCancelEventArgs args)
        {
            args.Cancel = true;
            _stopRequested = true;
        }
    }
}
