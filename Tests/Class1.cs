using System;
using System.Collections.Generic;
using System.Text;
public class CarService
{
    public decimal CalculateTotal(decimal price, decimal commissionPercent)
    {
        if (price < 0)
            throw new ArgumentException("Цена не может быть отрицательной");

        if (commissionPercent < 0)
            throw new ArgumentException("Комиссия не может быть отрицательной");

        return price + price * commissionPercent / 100;
    }
}

