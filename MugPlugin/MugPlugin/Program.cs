namespace MugPlugin
{
    using System;
    using System.Globalization;
    using System.Threading;
    using System.Windows.Forms;

    /// <summary>
    /// Запускает интерфейс плагина в однопоточном окружении COM.
    /// </summary>
    internal static class Program
    {
        /// <summary>Открывает форму ввода размеров.</summary>
        [STAThread]
        private static void Main()
        {
            Thread.CurrentThread.CurrentCulture =
                CultureInfo.GetCultureInfo("ru-RU");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
