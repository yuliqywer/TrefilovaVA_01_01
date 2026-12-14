using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrefilovaVA_1_1
{
    public class NutritionWithFat : Nutrition
    {
        private double _fat;
        public double Fat
        {
            get => _fat;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество жиров не может быть отрицательным");
                _fat = value;
            }
        }

        public NutritionWithFat(string productName, double protein, double carbs, double fat)
            : base(productName, protein, carbs)
        {
            Fat = fat;
        }

        public double Qp()
        {
            double q = base.GetQuality();
            if (Fat <= 20.0)
                return q * 1.2 + Fat * 9.0;
            else
                return q * 1.5 + Fat * 10.0;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $"\nЖиры: {Fat:F2} г\n" +
                   $"Качество Qp: {Qp():F2}";
        }
    }
}
