using System;
using System.Globalization;

namespace ConsoleCalcApp;
    public class CalcApp
    {
        static void Main(string[] args)
        {
            Console.Write("Egyik szám: ");
            string a = Console.ReadLine();
            Console.Write("Másik szám: ");
            string b = Console.ReadLine();
            Console.WriteLine(double.Parse(a)/double.Parse(b));
            Console.WriteLine(int.Parse(a)/int.Parse(b));
            try
            {
                VerifyNumbers(a, b);
                
                double nA = double.Parse(a, CultureInfo.InvariantCulture);
                double nB = double.Parse(b, CultureInfo.InvariantCulture);
                
                double result = Divide(nA, nB);
                Console.WriteLine($"Eredmény: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba: {ex.Message}");
            }
            Console.ReadKey();
        }


        public static void VerifyNumbers(string a, string b)
        {
            bool isValid = double.TryParse(a, NumberStyles.Any, CultureInfo.InvariantCulture, out _) && 
                           double.TryParse(b, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
            if (!isValid)
                throw new FormatException("Csak számokat adj meg!");
        }

        public static double Divide(double a, double b)
        {
            double hv = Math.Max(a, b);
            double lv = Math.Min(a, b);
            
            if (lv == 0)
                throw new DivideByZeroException("Az osztó nem lehet nulla!");
            
            return ((double)hv / lv) == -0 ? 0 : (double)hv/lv;
        }
    }
