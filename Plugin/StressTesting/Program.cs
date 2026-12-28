namespace StressTesting
{
    using System;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using Microsoft.VisualBasic.Devices;
    using Model;
    using Wrapper;

    /// <summary>
    /// Консольное приложение для проведения нагрузочного тестирования
    /// плагина построения 3D-модели компьютерной аудиоколонки.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Коэффициент перевода объёма памяти из байтов
        /// в гигабайты (1 / 2^30).
        /// </summary>
        private const double GigabyteInByte =
            0.000000000931322574615478515625;

        /// <summary>
        /// Точка входа консольного приложения. Запрашивает режим
        /// нагрузки, выполняет циклическое построение и закрытие
        /// 3D-моделей в КОМПАС-3D, записывая метрики в лог-файл.
        /// </summary>
        private static void Main()
        {
            Console.WriteLine("Выберите набор параметров:");
            Console.WriteLine("1 - Минимальные параметры");
            Console.WriteLine("2 - Средние параметры (по умолчанию)");
            Console.WriteLine("3 - Максимальные параметры");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            SpeakerParameters parameters = CreateParameters(choice);
            string fileName = GetLogFileName(choice);

            AudioSpeakerBuilder builder = new AudioSpeakerBuilder();
            Stopwatch stopWatch = new Stopwatch();
            PerformanceCounter cpuCounter = new PerformanceCounter(
                "Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue();

            int count = 0;

            Console.WriteLine(
                "Тест запущен. Нажмите любую клавишу для остановки...");

            using (StreamWriter streamWriter =
                new StreamWriter(fileName))
            {
                streamWriter.WriteLine(
                    "Итерация\tВремя\tЦП (%)\tОЗУ (ГБ)");

                while (!Console.KeyAvailable)
                {
                    stopWatch.Start();
                    builder.Build(parameters);
                    stopWatch.Stop();

                    // Закрываем текущий документ после построения
                    builder.CloseCurrentDocument();

                    float cpuUsage = cpuCounter.NextValue();
                    ComputerInfo computerInfo = new ComputerInfo();
                    double usedMemory =
                        (computerInfo.TotalPhysicalMemory
                        - computerInfo.AvailablePhysicalMemory)
                        * GigabyteInByte;

                    string line = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}\t{1:hh\\:mm\\:ss\\.fff}\t{2:F2}\t{3:F8}",
                        ++count,
                        stopWatch.Elapsed,
                        cpuUsage,
                        usedMemory);

                    streamWriter.WriteLine(line);
                    streamWriter.Flush();
                    stopWatch.Reset();
                }
            }

            Console.ReadKey(true);
            cpuCounter.Dispose();

            ComputerInfo endInfo = new ComputerInfo();
            double totalGb =
                endInfo.TotalPhysicalMemory * GigabyteInByte;
            Console.WriteLine($"End {totalGb:F2} GB");
        }

        /// <summary>
        /// Формирует набор параметров аудиоколонки в соответствии
        /// с выбранным режимом нагрузочного тестирования.
        /// </summary>
        /// <param name="choice">Номер режима («1», «2» или «3»).</param>
        /// <returns>Экземпляр <see cref="SpeakerParameters"/>.</returns>
        private static SpeakerParameters CreateParameters(string choice)
        {
            if (choice == "1")
            {
                return new SpeakerParameters
                {
                    Height = 200.0,
                    Width = 150.0,
                    Depth = 120.0,
                    WallThickness = 5.0,
                    LowerDiameter = 100.0,
                    UpperDiameter = 40.0,
                    IsFilletEnabled = true,
                    FilletRadius = 2.0,
                    IsLegsEnabled = true,
                    LegHeight = 2.0
                };
            }

            if (choice == "3")
            {
                return new SpeakerParameters
                {
                    Height = 500.0,
                    Width = 300.0,
                    Depth = 240.0,
                    WallThickness = 15.0,
                    LowerDiameter = 250.0,
                    UpperDiameter = 190.0,
                    IsFilletEnabled = true,
                    FilletRadius = 10.0,
                    IsLegsEnabled = true,
                    LegHeight = 7.0
                };
            }

            return new SpeakerParameters
            {
                Height = 350.0,
                Width = 225.0,
                Depth = 180.0,
                WallThickness = 10.0,
                LowerDiameter = 175.0,
                UpperDiameter = 115.0,
                IsFilletEnabled = true,
                FilletRadius = 5.0,
                IsLegsEnabled = true,
                LegHeight = 4.0
            };
        }

        /// <summary>
        /// Возвращает имя текстового файла для записи результатов
        /// замеров в зависимости от выбранного режима тестирования.
        /// </summary>
        /// <param name="choice">Номер режима («1», «2» или «3»).</param>
        /// <returns>Имя выходного файла лога.</returns>
        private static string GetLogFileName(string choice)
        {
            if (choice == "1")
            {
                return "log_min.txt";
            }

            if (choice == "3")
            {
                return "log_max.txt";
            }

            return "log_avg.txt";
        }
    }
}