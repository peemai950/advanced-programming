using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;
            const decimal BaseFeeUpTo1Kg = 35m;
            const decimal BaseFeeUpTo5Kg = 60m;
            const decimal BaseFeeUpTo10Kg = 100m;
            const decimal BaseFeeOver10Kg = 150m;

            // TODO 1: รับข้อมูลผู้ส่งและพัสดุ
            Console.Write("Sender name: ");
            string? senderName = Console.ReadLine();

            Console.Write("Weight (kg): ");
            string? weightInput = Console.ReadLine();

            Console.Write("Distance (km): ");
            string? distanceInput = Console.ReadLine();

            Console.Write("Service (1=Standard, 2=Express): ");
            string? serviceInput = Console.ReadLine();

            Console.Write("Member (Y/N): ");
            string? memberInput = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            bool isWeightValid = decimal.TryParse(weightInput, out decimal weight);
            bool isDistanceValid = decimal.TryParse(distanceInput, out decimal distance);
            bool isServiceValid = int.TryParse(serviceInput, out int serviceType);

            string trimmedMember = (memberInput ?? string.Empty).Trim();
            bool isMember = trimmedMember.Equals("Y", StringComparison.OrdinalIgnoreCase);
            bool isNonMember = trimmedMember.Equals("N", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(senderName)
                || !isWeightValid
                || weight <= 0m
                || !isDistanceValid
                || distance <= 0m
                || !isServiceValid
                || (serviceType != 1 && serviceType != 2)
                || (!isMember && !isNonMember))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            string trimmedSender = senderName.Trim();

            // TODO 3: คำนวณค่าจัดส่งพื้นฐาน
            decimal baseFee;
            if (weight <= 1m)
            {
                baseFee = BaseFeeUpTo1Kg;
            }
            else if (weight <= 5m)
            {
                baseFee = BaseFeeUpTo5Kg;
            }
            else if (weight <= 10m)
            {
                baseFee = BaseFeeUpTo10Kg;
            }
            else
            {
                baseFee = BaseFeeOver10Kg;
            }

            // TODO 4: คำนวณค่าระยะทาง
            decimal distanceFee = distance * DistanceRate;

            // TODO 5: คำนวณค่าบริการเพิ่มเติม
            decimal extraFee;
            string serviceName;
            if (serviceType == 2)
            {
                extraFee = ExpressFee;
                serviceName = "Express";
            }
            else
            {
                extraFee = 0m;
                serviceName = "Standard";
            }

            // TODO 6: คำนวณส่วนลดสมาชิก
            decimal total = baseFee + distanceFee + extraFee;
            decimal discount = isMember ? total * MemberDiscount : 0m;
            decimal afterDiscount = total - discount;

            // TODO 7: คำนวณภาษีและยอดสุทธิ
            decimal vat = afterDiscount * VatRate;
            decimal netAmount = afterDiscount + vat;

            // TODO 8: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender       : {trimmedSender}");
            Console.WriteLine($"Service      : {serviceName}");
            Console.WriteLine($"Weight       : {weight:N2} kg");
            Console.WriteLine($"Base fee     : {baseFee:N2}");
            Console.WriteLine($"Distance fee : {distanceFee:N2}");
            Console.WriteLine($"Extra fee    : {extraFee:N2}");
            Console.WriteLine($"Total        : {total:N2}");
            Console.WriteLine($"Discount     : {discount:N2}");
            Console.WriteLine($"VAT          : {vat:N2}");
            Console.WriteLine($"Net amount   : {netAmount:N2} Baht");
        }
    }
}
