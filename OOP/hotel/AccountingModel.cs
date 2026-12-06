using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HotelAccounting;

//создайте класс AccountingModel здесь

public class AccountingModel : ModelBase
{

    private double price;
    public double Price
    {
        get => price;
        set
        {
            if (value < 0 || double.IsNaN(value))
                throw new ArgumentException("Цена за ночь должна быть неотрицательной.", nameof(value));

            if (price == value)
                return;

            var newTotal = CalculateTotal(value, nightsCount, discount);
            price = value;
            SetCalculatedTotal(newTotal, nameof(Price));
        }
    }

    private int nightsCount = 1;
    public int NightsCount
    {
        get => nightsCount;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество ночей должно быть положительным.", nameof(value));

            if (nightsCount == value)
                return;

            var newTotal = CalculateTotal(price, value, discount);
            nightsCount = value;
            SetCalculatedTotal(newTotal, nameof(NightsCount));
        }
    }

    private double discount;
    public double Discount
    {
        get => discount;
        set
        {
            if (discount == value)
                return;

            var newTotal = CalculateTotal(price, nightsCount, value);
            discount = value;
            SetCalculatedTotal(newTotal, nameof(Discount));
        }
    }

    private double total;
    public double Total
    {
        get => total;
        set
        {
            if (value < 0 || double.IsNaN(value))
                throw new ArgumentException("Сумма счёта должна быть неотрицательной.", nameof(value));

            if (total == value)
                return;

            var subtotal = price * nightsCount;
            if (subtotal == 0)
                throw new ArgumentException("При нулевой стоимости до скидки итог может быть только нулевым.", nameof(value));

            var newDiscount = (subtotal - value) / subtotal * 100;
            var calculatedTotal = CalculateTotal(price, nightsCount, newDiscount);
            if (double.IsInfinity(calculatedTotal) != double.IsInfinity(value) ||
                (calculatedTotal == 0) != (value == 0))
            {
                throw new ArgumentException("Для этой суммы нельзя вычислить скидку.", nameof(value));
            }

            var discountChanged = discount != newDiscount;
            discount = newDiscount;
            total = value;
            Notify(nameof(Total));
            if (discountChanged)
                Notify(nameof(Discount));
        }
    }

    private void SetCalculatedTotal(double newTotal, string changedProperty)
    {
        var totalChanged = total != newTotal;
        total = newTotal;

        Notify(changedProperty);
        if (totalChanged)
            Notify(nameof(Total));
    }

    private static double CalculateTotal(double price, int nightsCount, double discount)
    {
        var calculatedTotal = price * nightsCount * (1 - discount / 100);
        if (calculatedTotal < 0 || double.IsNaN(calculatedTotal))
            throw new ArgumentException("При этих значениях сумма счёта должна быть неотрицательной.");

        return calculatedTotal;
    }
}