using NUnit.Framework;
using System;
using System.Threading.Tasks;
using RESALEAVTOOSNOVA;

namespace RESALEAVTOOSNOVA.Tests
{
    /// Класс нагрузочного тестирования.
    /// Проверяется устойчивость метода CalculateTotal при высокой нагрузке.
    public class CarServiceLoadTests
    {
        private CarService _service;

        [SetUp]
        public void Setup()
        {
            _service = new CarService();
        }

        /// Стресс-тест: 100 000 последовательных вычислений.
        /// Проверяется, что метод не вызывает ошибок и выполняется корректно.
        [Test]
        public void StressTest_100000_linecomputation()
        {
            for (int i = 0; i < 100000; i++)
            {
                decimal result = _service.CalculateTotal(100000, 10);

                // Проверяем корректность результата при каждой итерации
                Assert.That(result, Is.EqualTo(110000m));
            }
        }

        /// Нагрузочный тест с параллельными вычислениями.
        /// Проверяется потокобезопасность метода.
        [Test]
        public void StressTest_Parallelcomputation()
        {
            Parallel.For(0, 100000, i =>
            {
                decimal result = _service.CalculateTotal(200000, 15);

                // Проверяем корректность результата
                if (result != 230000m)
                {
                    throw new Exception("Ошибка в параллельных вычислениях");
                }
            });

            Assert.Pass("Параллельное выполнение завершено успешно.");
        }


        /// Тест на длительную работу (имитация высокой нагрузки).
        /// Проверяем, что приложение не зависает.

        [Test]
        public void StressTest_Longtermload()
        {
            for (int i = 0; i < 1_000_000; i++)
            {
                _service.CalculateTotal(500000, 5);
            }

            Assert.Pass("Метод выдержал 1 000 000 вызовов.");
        }


        /// Проверка использования памяти.
        /// Сравнивается объем памяти до и после большого количества вызовов.

        [Test]
        public void StressTest_MemmoryTest()
        {
            long memoryBefore = GC.GetTotalMemory(true);

            for (int i = 0; i < 500000; i++)
            {
                _service.CalculateTotal(100000, 10);
            }

            long memoryAfter = GC.GetTotalMemory(true);

            long difference = memoryAfter - memoryBefore;

            // Проверяем, что потребление памяти не превышает допустимый предел (50 МБ)
            Assert.That(difference, Is.LessThan(50_000_000));
        }
    }
}
