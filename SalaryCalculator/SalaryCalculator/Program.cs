using System;

class SalaryCalculator
{
    static void Main(string[] args)
    {
        // ─── Employee Database ───────────────────────────────────────────────
        string Emp_Database = "Peter,Jabu,Sam,Piet,Mark,Allen,Mohammed,John,Matlhaku";
        string[] employeeList = Emp_Database.Split(',');

        // ─── Header ──────────────────────────────────────────────────────────
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║        EMPLOYEE SALARY CALCULATOR        ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();

        // ─── Input: Employee Name ─────────────────────────────────────────
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  Enter Employee Name : ");
        Console.ResetColor();
        string employeeName = Console.ReadLine()?.Trim();

        // ─── Validate Employee Exists ─────────────────────────────────────
        bool found = false;
        foreach (string emp in employeeList)
        {
            if (emp.Trim().Equals(employeeName, StringComparison.OrdinalIgnoreCase))
            {
                found = true;
                employeeName = emp.Trim(); // use exact casing from database
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✖  ERROR: Employee '{employeeName}' does not exist in the system.");
            Console.WriteLine("     Please check the name and try again.");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Press any key to exit...");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        // ─── Input: Hourly Rate ───────────────────────────────────────────
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  Enter Hourly Rate (R): ");
        Console.ResetColor();
        decimal hourlyRate;
        while (!decimal.TryParse(Console.ReadLine(), out hourlyRate) || hourlyRate <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("  ✖  Invalid rate. Please enter a positive number: ");
            Console.ResetColor();
        }

        // ─── Input: Hours Worked ──────────────────────────────────────────
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  Enter Hours Worked   : ");
        Console.ResetColor();
        int hoursWorked;
        while (!int.TryParse(Console.ReadLine(), out hoursWorked) || hoursWorked <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("  ✖  Invalid hours. Please enter a positive whole number: ");
            Console.ResetColor();
        }

        // ─── Enforce 40-Hour Cap ──────────────────────────────────────────
        if (hoursWorked > 40)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠  Hours worked ({hoursWorked}) exceed the maximum of 40.");
            Console.WriteLine("     Hours have been capped at 40 for salary calculation.");
            Console.ResetColor();
            hoursWorked = 40;
        }

        // ─── Calculate Salary ─────────────────────────────────────────────
        decimal totalSalary = hourlyRate * hoursWorked;

        // ─── Output ───────────────────────────────────────────────────────
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ════════════════════════════════════════");
        Console.WriteLine("                  OUTPUT");
        Console.WriteLine("  ════════════════════════════════════════");
        Console.ResetColor();
        Console.WriteLine();

        // Line 1: "Peter Your Salary will be R:9000"
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"  {employeeName} ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("Your Salary will be ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"R:{totalSalary:0}");

        // "because:"
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  because:");
        Console.ResetColor();

        // "You Worked: 30 Hours"
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  You Worked: ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{hoursWorked} ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Hours");

        // "Your Rate is R 300"
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  Your Rate is ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"R {hourlyRate:0}");

        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ════════════════════════════════════════");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  Press any key to exit...");
        Console.ResetColor();
        Console.ReadKey();
    }
}