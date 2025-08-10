using System;
using System.Collections.Generic;

using FinalProjectMod10App;

namespace FinalProjectMod10App
{
    class Program
    {
        static void Main()
        {
            List<Subcontractor> subcontractors = new List<Subcontractor>();
            bool adding = true;

            while (adding)
            {
                Console.Write("Enter contractor name: ");
                string name = Console.ReadLine()!;

                Console.Write("Enter contractor number: ");
                int number = int.Parse(Console.ReadLine()!);

                Console.Write("Enter start date (yyyy-mm-dd): ");
                DateTime startDate = DateTime.Parse(Console.ReadLine()!);

                Console.Write("Enter shift (1 = Day, 2 = Night): ");
                int shift = int.Parse(Console.ReadLine()!);

                Console.Write("Enter hourly pay rate: ");
                double hourlyRate = double.Parse(Console.ReadLine()!);

                Subcontractor sub = new Subcontractor(name, number, startDate, shift, hourlyRate);
                subcontractors.Add(sub);

                Console.Write("Enter hours worked: ");
                float hoursWorked = float.Parse(Console.ReadLine()!);

                float pay = sub.ComputePay(hoursWorked);
                Console.WriteLine($"Pay for {sub.ContractorName}: ${pay:F2}");

                Console.Write("Add another subcontractor? (y/n): ");
                string choice = Console.ReadLine()!.ToLower();
                adding = (choice == "y");
            }

            Console.WriteLine("\nSummary of Subcontractors:");
            foreach (var sc in subcontractors)
            {
                Console.WriteLine($"{sc.ContractorName} | #{sc.ContractorNumber} | Shift: {sc.Shift} | Rate: {sc.HourlyPayRate:C}");
            }
        }
    }
}
