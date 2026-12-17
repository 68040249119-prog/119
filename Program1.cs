using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1
            Console.Write("Customer name: ");
            string? customerName = Console.ReadLine();

            Console.Write("Previous meter: ");
            string? previousMeterText = Console.ReadLine();

            Console.Write("Current meter: ");
            string? currentMeterText = Console.ReadLine();

            // TODO 2
            bool validPrevious = int.TryParse(previousMeterText, out int previousMeter);
            bool validCurrent = int.TryParse(currentMeterText, out int currentMeter);

            if (string.IsNullOrWhiteSpace(customerName)
                || !validPrevious || !validCurrent
                || previousMeter < 0 || currentMeter < 0
                || currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3
            int unitsUsed = currentMeter - previousMeter;

            // TODO 4
            decimal ratePerUnit;
            if (unitsUsed <= 150)
            {
                ratePerUnit = LowRate;
            }
            else if (unitsUsed <= 400)
            {
                ratePerUnit = MediumRate;
            }
            else
            {
                ratePerUnit = HighRate;
            }

            // TODO 5
            decimal electricityCost = unitsUsed * ratePerUnit;
            decimal subtotal = electricityCost + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal totalPayment = subtotal + vat;

            // TODO 6
            Console.WriteLine("\n=== Electricity Bill ===");
            Console.WriteLine($"Customer     : {customerName}");
            Console.WriteLine($"Units used   : {unitsUsed}");
            Console.WriteLine($"Rate per unit: {ratePerUnit:N2}");
            Console.WriteLine($"Electricity  : {electricityCost:N2}");
            Console.WriteLine($"Service fee  : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal     : {subtotal:N2}");
            Console.WriteLine($"VAT          : {vat:N2}");
            Console.WriteLine($"Total payment: {totalPayment:N2} Baht");
        }
    }
}

//1.
