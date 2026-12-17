using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int choice;

          
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

             
                while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 0 && choice != 1))
                {
                    Console.WriteLine("Invalid input.");
                    Console.WriteLine("=== Parking Fee ===");
                    Console.WriteLine("1. Calculate parking fees");
                    Console.WriteLine("0. Exit");
                    Console.Write("Choice: ");
                }

               
                switch (choice)
                {
                    case 1:
                        int vehicleCount;
                        Console.Write("Vehicle count: ");
                        while (!int.TryParse(Console.ReadLine(), out vehicleCount) || vehicleCount < 1 || vehicleCount > 20)
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write("Vehicle count: ");
                        }

                      
                        decimal totalRevenue = 0m;
                        int motorcycleCount = 0;
                        int carCount = 0;

                     
                        for (int i = 1; i <= vehicleCount; i++)
                        {
                            int vehicleType;
                            Console.Write($"Vehicle {i} type (1/2): ");
                            while (!int.TryParse(Console.ReadLine(), out vehicleType) || (vehicleType != 1 && vehicleType != 2))
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write($"Vehicle {i} type (1/2): ");
                            }

                            int hours;
                            Console.Write("Hours: ");
                            while (!int.TryParse(Console.ReadLine(), out hours) || hours < 1 || hours > 24)
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write("Hours: ");
                            }

                      
                            decimal rate = 0m;
                            switch (vehicleType)
                            {
                                case 1:
                                    rate = MotorcycleRate;
                                    motorcycleCount++;
                                    break;
                                case 2:
                                    rate = CarRate;
                                    carCount++;
                                    break;
                            }

                            decimal discountRate;
                            if (hours >= 10)
                            {
                                discountRate = HighDiscount;
                            }
                            else if (hours >= 5)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = 0m;
                            }

                         
                            decimal grossFee = hours * rate;
                            decimal discountAmount = grossFee * discountRate;
                            decimal netFee = grossFee - discountAmount;

                            totalRevenue += netFee;

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                        }

                      
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        break;

                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;
                }
            } while (choice != 0);
        }
    }
}

