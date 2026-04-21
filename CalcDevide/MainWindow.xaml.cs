using System;
using System.Windows;
using System.Globalization;
using ConsoleCalcApp;

namespace CalcDevide
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            submitBtn.Click += SubmitBtnOnClick;
        }

        private void SubmitBtnOnClick(object sender, RoutedEventArgs e)
        {
            var a = elsoSzam.Text;
            var b = masodikSzam.Text;
            
            try
            {
                CalcApp.VerifyNumbers(a, b);
                double valA = double.Parse(a, CultureInfo.InvariantCulture);
                double valB = double.Parse(b, CultureInfo.InvariantCulture);
                
                double result = CalcApp.Divide(valA, valB);
                eredmeny.Text = $"Eredmény: {result}";
                masodikSzam.Text = String.Empty;
                elsoSzam.Text = String.Empty;
            }
            catch (DivideByZeroException)
            {
                eredmeny.Text = "Hiba: Az osztó nem lehet nulla!";
                masodikSzam.Text = String.Empty;
                elsoSzam.Text = String.Empty;
            }
            catch (FormatException)
            {
                eredmeny.Text = "Hiba: Csak számokat adj meg!";
                masodikSzam.Text = String.Empty;
                elsoSzam.Text = String.Empty;
            }
        }
    }
}