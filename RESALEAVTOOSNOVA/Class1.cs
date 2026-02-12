using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RESALEAVTOOSNOVA
{
    internal class Class1
    {
        public class CarService
        {
            public decimal CalculateTotal(decimal price, decimal percent)
            {
                if (price < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");

                return price + price * percent / 100;
            }
        }

    }
}
