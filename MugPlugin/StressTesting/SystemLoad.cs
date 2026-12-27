namespace StressTesting
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Threading;

    /// <summary>Измеряет загрузку всей системы за одну итерацию.</summary>
    internal sealed class SystemLoad
    {
        /// <summary>Суммарные тики простоя к началу построения.</summary>
        private readonly long _idle;

        /// <summary>Суммарные тики всех ядер к началу построения.</summary>
        private readonly long _total;

        /// <summary>Запоминает начальные показания счётчиков.</summary>
        internal SystemLoad()
        {
            _total = ReadTime(out _idle);
        }

        /// <summary>Читает объём занятой физической памяти системы.</summary>
        /// <returns>Занятая оперативная память, ГБ.</returns>
        internal static double ReadMemory()
        {
            const double BytesPerGigabyte = 1024.0 * 1024 * 1024;
            var status = new MemoryStatus();
            if (!GlobalMemoryStatusEx(status))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            return (status.Total - status.Available) / BytesPerGigabyte;
        }

        /// <summary>Вычисляет долю времени работы всех ядер.</summary>
        /// <returns>Средняя загрузка процессора, %.</returns>
        internal double ReadProcessor()
        {
            long idle;
            long elapsed = ReadTime(out idle) - _total;
            if (elapsed == 0)
            {
                // На коротком шаге ждём следующего тика счётчика.
                Thread.Sleep(20);
                elapsed = ReadTime(out idle) - _total;
            }

            if (elapsed <= 0)
            {
                const string Message = "Не обновились счётчики процессора.";
                throw new InvalidOperationException(Message);
            }

            double busy = elapsed - (idle - _idle);
            return 100 * busy / elapsed;
        }

        /// <summary>Считывает системные счётчики времени Windows.</summary>
        /// <param name="idle">Тики простоя.</param>
        /// <param name="kernel">Тики ядра, включая простой.</param>
        /// <param name="user">Тики пользовательских процессов.</param>
        /// <returns>Признак успешного чтения.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(
            out long idle,
            out long kernel,
            out long user);

        /// <summary>Получает состояние физической памяти.</summary>
        /// <param name="status">Буфер MEMORYSTATUSEX.</param>
        /// <returns>Признак успешного чтения.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(
            [In, Out] MemoryStatus status);

        /// <summary>Складывает системное и пользовательское время.</summary>
        /// <param name="idle">Время простоя всех ядер.</param>
        /// <returns>Общее процессорное время в единицах по 100 нс.</returns>
        private static long ReadTime(out long idle)
        {
            long kernel;
            long user;
            if (!GetSystemTimes(out idle, out kernel, out user))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            return kernel + user;
        }

        /// <summary>
        /// Начало структуры MEMORYSTATUSEX. Остальные поля зарезервированы
        /// до полного размера структуры, требуемого Windows.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = 64)]
        private sealed class MemoryStatus
        {
            /// <summary>Размер всего буфера, включая резерв.</summary>
            [FieldOffset(0)]
            private readonly uint _length = 64;

            /// <summary>Общий объём физической памяти.</summary>
            [FieldOffset(8)]
            private readonly ulong _total;

            /// <summary>Доступный объём физической памяти.</summary>
            [FieldOffset(16)]
            private readonly ulong _available;

            /// <summary>Получает общий объём ОЗУ в байтах.</summary>
            internal ulong Total => _total;

            /// <summary>Получает объём свободной ОЗУ в байтах.</summary>
            internal ulong Available => _available;
        }
    }
}
