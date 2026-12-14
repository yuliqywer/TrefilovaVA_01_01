using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TrefilovaVA_1_1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBase_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var n = new Nutrition(
                    TxtName.Text,
                    ParseDouble(TxtProtein.Text),
                    ParseDouble(TxtCarbs.Text));

                TxtOutput.Text = "Базовый объект\n" + n.GetInfo();
            }
            catch (Exception ex)
            { 
            MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void BtnDerived_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var n = new NutritionWithFat(
                    TxtName.Text,
                    ParseDouble(TxtProtein.Text),
                    ParseDouble(TxtCarbs.Text),
                    ParseDouble(TxtFat.Text));

                TxtOutput.Text = "Объект-потомок\n" + n.GetInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private static double ParseDouble(string text)
        {
            return double.Parse(text.Replace(',', '.'), CultureInfo.InvariantCulture);
        }
    }
}
