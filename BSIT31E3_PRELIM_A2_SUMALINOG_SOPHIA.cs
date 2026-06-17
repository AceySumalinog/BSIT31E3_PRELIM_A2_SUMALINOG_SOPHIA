using System;

namespace BSIT31E3_PRELIM_A2_SUMALINOG_SOPHIA
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter first number (or 'exit' to quit): ");
                string input1 = Console.ReadLine().Trim();

                if (input1.ToLower() == "exit")
                {
                    Console.WriteLine("Program ended.");
                    break;
                }

                if (!double.TryParse(input1, out double num1))
                {
                    Console.WriteLine("Invalid number — try again.\n");
                    continue;
                }

                Console.Write("Enter second number: ");
                string input2 = Console.ReadLine().Trim();
                if (!double.TryParse(input2, out double num2))
                {
                    Console.WriteLine("Invalid number — try again.\n");
                    continue;
                }

                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine().Trim();

                double result = 0;
                bool valid = true;

                switch (op)
                {
                    case "+": result = num1 + num2; break;
                    case "-": result = num1 - num2; break;
                    case "*": result = num1 * num2; break;
                    case "/":
                        if (num2 == 0)
                        {
                            Console.WriteLine("Cannot divide by zero.\n");
                            continue;
                        }
                        result = num1 / num2;
                        break;
                    default:
                        Console.WriteLine("Only use + - * /\n");
                        valid = false;
                        break;
                }

                if (valid) Console.WriteLine($"Result: {result}\n");
            }
        }
    }
}
