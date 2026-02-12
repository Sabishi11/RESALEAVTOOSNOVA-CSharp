using NUnit.Framework;
using System;
using RESALEAVTOOSNOVA; // Подключаем основной проект

namespace RESALEAVTOOSNOVA.Tests
{
    /// <summary>
    /// Класс тестов для проверки бизнес-логики расчета стоимости автомобиля.
    public class CarServiceTests
    {
        private CarService _service;

        [SetUp]
        public void Setup()
        {
            _service = new CarService();
        }

        [Test]
        public void CalculateTotal_correctdata_bringtrueresult()
        {
            decimal price = 100000;
            decimal commission = 10;

            decimal result = _service.CalculateTotal(price, commission);

            // Проверяем правильность формулы расчета
            Assert.That(result, Is.EqualTo(110000m));
        }

        /// <summary>
        /// Проверка граничного случая: комиссия равна 0.
        
        [Test]
        public void CalculateTotal_Zerocommission_Bringoriginalprice()
        {
            decimal result = _service.CalculateTotal(500000, 0);

            Assert.That(result, Is.EqualTo(500000m));
        }

        /// Проверка ветви if (price < 0).
        
        [Test]
        public void CalculateTotal_Negativeprice_Removesexceptions()
        {
            Assert.That(
                () => _service.CalculateTotal(-1000, 10),
                Throws.TypeOf<ArgumentException>()
            );
        }

        /// Проверка ветви if (commissionPercent < 0).
        [Test]
        public void CalculateTotal_NegativeCommision_Removesexceptions()
        {
            Assert.That(
                () => _service.CalculateTotal(100000, -5),
                Throws.TypeOf<ArgumentException>()
            );
        }

        /// Проверка работы метода при больших значениях (граничный случай).
        /// Проверяем отсутствие переполнения и корректность вычисления.
        [Test]
        public void CalculateTotal_Bignumbers_Workscorrectly()
        {
            decimal result = _service.CalculateTotal(1_000_000_000, 20);

            Assert.That(result, Is.EqualTo(1_200_000_000m));
        }

        /// Дополнительная проверка: результат всегда должен быть больше исходной цены
        /// при положительной комиссии.
        [Test]
        public void CalculateTotal_Positivecommission_ResultMoreThenOriginalPrice()
        {
            decimal result = _service.CalculateTotal(200000, 15);

            Assert.That(result, Is.GreaterThan(200000m));
        }
    }
}
