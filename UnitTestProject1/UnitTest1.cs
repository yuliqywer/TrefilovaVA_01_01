using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrefilovaVA_1_1;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        //ТЕСТЫ БАЗОВОГО КЛАССА

        [TestMethod]
        public void BaseClass_Quality_CalculatedCorrectly()
        {
            // Создаем продукт: Молоко, Белки 40, Углеводы 15
            var n = new Nutrition("Молоко", 40, 15);

            // Формула: Q = 15*8 + 40*5 = 120 + 200 = 320
            Assert.AreEqual(320.00, n.GetQuality(), 0.01);
        }

        [TestMethod]
        public void BaseClass_GetInfo_ContainsCorrectValues()
        {
            var n = new Nutrition("Молоко", 40, 15);
            string info = n.GetInfo();

            StringAssert.Contains(info, "Белки: 40,00");
            StringAssert.Contains(info, "Углеводы: 15,00");
        }

        // ТЕСТЫ КЛАССА-ПОТОМКА

        [TestMethod]
        public void DerivedClass_Qp_CalculatedCorrectly_LowFat()
        {
            // Молоко: Белки 40, Углеводы 15, Жиры 9
            var n = new NutritionWithFat("Молоко", 40, 15, 9);

            // Qp = 320*1.2 + 9*9 = 384 + 81 = 465
            Assert.AreEqual(465.00, n.Qp(), 0.01);
        }

        [TestMethod]
        public void DerivedClass_Qp_CalculatedCorrectly_HighFat()
        {
            // Сливки: Белки 40, Углеводы 15, Жиры 25
            var n = new NutritionWithFat("Сливки", 40, 15, 25);

            // Qp = 320*1.5 + 25*10 = 480 + 250 = 730
            Assert.AreEqual(730.00, n.Qp(), 0.01);
        }

        
    }
}
