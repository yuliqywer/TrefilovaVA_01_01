using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrefilovaVA_1_1;

namespace TestProject1
{
    [TestClass]
    public class NutritionTests
    {
        // ===== 1. ТЕСТЫ БАЗОВОГО КЛАССА (Nutrition) =====

        [TestMethod]
        public void BaseClass_Quality_CalculatedCorrectly()
        {
            // Arrange
            var n = new Nutrition("Молоко", 40, 15);

            // Act
            double result = n.GetQuality();

            // Assert: Q = 15*8 + 40*5 = 120 + 200 = 320
            Assert.AreEqual(320.00, result, 0.01);
        }

        [TestMethod]
        public void BaseClass_GetInfo_ContainsCorrectValues()
        {
            // Arrange
            var n = new Nutrition("Молоко", 40, 15);

            // Act
            string info = n.GetInfo();

            // Assert
            StringAssert.Contains(info, "Белки: 40,00");
            StringAssert.Contains(info, "Углеводы: 15,00");
        }

        [TestMethod]
        public void BaseClass_NegativeProtein_ThrowsException()
        {
            try
            {
                // Пытаемся создать объект с отрицательным белком
                var n = new Nutrition("Молоко", -5, 15);

                // Если ошибка не выбросилась, тест провален
                Assert.Fail("Ожидалось исключение ArgumentException, но его не было.");
            }
            catch (System.ArgumentException)
            {
                // Если исключение сработало — всё отлично, тест пройден
            }
        }

        [TestMethod]
        public void BaseClass_NegativeCarbs_ThrowsException()
        {
            try
            {
                // Пытаемся создать объект с отрицательными углеводами
                var n = new Nutrition("Молоко", 40, -10);
                Assert.Fail("Ожидалось исключение ArgumentException, но его не было.");
            }
            catch (System.ArgumentException)
            {
                // Тест пройден
            }
        }


        // ===== 2. ТЕСТЫ КЛАССА-ПОТОМКА (NutritionWithFat) =====

        [TestMethod]
        public void DerivedClass_Qp_CalculatedCorrectly_LowFat()
        {
            // Arrange
            // Q = 320 (из первого теста), P = 9 (жиры от 0 до 20)
            var n = new NutritionWithFat("Молоко", 40, 15, 9);

            // Act
            double result = n.Qp();

            // Assert: Qp = 320*1.2 + 9*9 = 384 + 81 = 465
            Assert.AreEqual(465.00, result, 0.01);
        }

        [TestMethod]
        public void DerivedClass_Qp_CalculatedCorrectly_HighFat()
        {
            // Arrange
            // Q = 320, P = 25 (жиры > 20)
            var n = new NutritionWithFat("Сливки", 40, 15, 25);

            // Act
            double result = n.Qp();

            // Assert: Qp = 320*1.5 + 25*10 = 480 + 250 = 730
            Assert.AreEqual(730.00, result, 0.01);
        }

        [TestMethod]
        public void DerivedClass_NegativeFat_ThrowsException()
        {
            try
            {
                var n = new NutritionWithFat("Молоко", 40, 15, -1);
                Assert.Fail("Ожидалось исключение ArgumentException, но его не было.");
            }
            catch (System.ArgumentException)
            {
                // Тест пройден
            }
        }

        [TestMethod]
        public void DerivedClass_GetInfo_ContainsQp()
        {
            var n = new NutritionWithFat("Молоко", 40, 15, 9);

            string info = n.GetInfo();

            StringAssert.Contains(info, "Качество Qp:");
        }
    }
}