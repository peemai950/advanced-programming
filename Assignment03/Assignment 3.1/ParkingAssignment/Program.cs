using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int choice;

            // TODO 1: สร้างเมนูและวนซ้ำ
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                string? choiceInput = Console.ReadLine();
                if (!int.TryParse(choiceInput, out choice))
                {
                    choice = -1;
                }

                switch (choice)
                {
                    case 1:
                    {
                        int vehicleCount;
                        Console.Write("Vehicle count: ");
                        while (!int.TryParse(Console.ReadLine(), out vehicleCount)
                            || vehicleCount < 1
                            || vehicleCount > 20)
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write("Vehicle count: ");
                        }

                        decimal totalRevenue = 0m;
                        int motorcycleCount = 0;
                        int carCount = 0;

                        // TODO 3: วนรับประเภทรถและชั่วโมง
                        for (int i = 1; i <= vehicleCount; i++)
                        {
                            int vehicleType;
                            Console.Write($"Vehicle {i} type (1/2): ");
                            while (!int.TryParse(Console.ReadLine(), out vehicleType)
                                || (vehicleType != 1 && vehicleType != 2))
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write($"Vehicle {i} type (1/2): ");
                            }

                            int hours;
                            Console.Write("Hours: ");
                            while (!int.TryParse(Console.ReadLine(), out hours)
                                || hours < 1
                                || hours > 24)
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write("Hours: ");
                            }

                            // TODO 4: เลือกอัตราและส่วนลด
                            decimal hourlyRate = 0m;
                            switch (vehicleType)
                            {
                                case 1:
                                    hourlyRate = MotorcycleRate;
                                    break;
                                case 2:
                                    hourlyRate = CarRate;
                                    break;
                            }

                            if (vehicleType == 1)
                            {
                                motorcycleCount++;
                            }
                            else
                            {
                                carCount++;
                            }

                            decimal discountRate;
                            if (hours <= 4)
                            {
                                discountRate = 0m;
                            }
                            else if (hours <= 9)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = HighDiscount;
                            }

                            // TODO 5: คำนวณและสะสมผลรายคัน
                            decimal grossFee = hours * hourlyRate;
                            decimal discount = grossFee * discountRate;
                            decimal netFee = grossFee - discount;
                            totalRevenue += netFee;

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                        }

                        // TODO 6: แสดงรายงานและกลับสู่เมนู
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        break;
                    }

                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;

                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            } while (choice != 0);
        }
    }
}
