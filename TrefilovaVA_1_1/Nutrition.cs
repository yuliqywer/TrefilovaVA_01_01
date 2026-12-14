using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrefilovaVA_1_1
{
    public class Nutrition
    {
        private string _productName;
        private double _protein;
        private double _carbs;

        public string ProductName
        {
            get => _productName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название продукта не может быть пустым");
                _productName = value;
            }
        }
        public double Protein
        {
            get => _protein;
            set 
            {
                if(value < 0)
                    throw new ArgumentException("Количество белка не может быть отрицательным");
                _protein = value;
            }
        }

        public double Carbs
        {
            get => _carbs;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество углеводов не может быть отрицательным");
                _carbs = value;
            }
        }

        public Nutrition(string productName, double protein, double carbs)
        {
            ProductName = productName;
            Protein = protein;
            Carbs = carbs;
        }

        public virtual double GetQuality()
        {
            return Carbs * 8.0 + Protein * 5.0;
        }

        public virtual string GetInfo()
        {
            return $"Продукт: {ProductName}\n" +
                       $"Белки: {Protein:F2} г\n" +
                       $"Углеводы: {Carbs:F2} г\n" +
                       $"Качество Q: {GetQuality():F2}";
        }
    }
}
