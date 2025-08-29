using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InflationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double newInflationNumber = 0.00;
            double originalNumber = 0.00;
            int inflationRateInt = 0; ;
            double inflationRate = 0.00;
            int numberOfYears = 0;
            bool allValid = true;

            do
            {
                Console.Write("Enter a starting amount: ");
            } while (!double.TryParse(Console.ReadLine(), out originalNumber));

            do
            {
                Console.Write("Enter an estimated yearly inflation rate: ");
            } while (!double.TryParse(Console.ReadLine(), out inflationRate));

            inflationRate = inflationRate / 100.0;

            do
            {
                Console.Write("Enter the number of years: ");
            } while (!int.TryParse(Console.ReadLine(), out numberOfYears));


            double inflationDifference;
            newInflationNumber = originalNumber;

            for (int i = 0; i < numberOfYears; i++)
            {
                inflationDifference = newInflationNumber * inflationRate;
                newInflationNumber = newInflationNumber + inflationDifference;

                Console.WriteLine("After year {0}, it will take ${1} to buy what ${2} can buy today.", i + 1, newInflationNumber.ToString("F2"), originalNumber.ToString("F2"));
            }
        }
    }
}
