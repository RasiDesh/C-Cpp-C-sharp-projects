// A simple menu-driven calculator

using System;

public class calculator
{
    // addition
    static int Add(int a, int b) => a + b;

    // multiplication
    static int Mul(int a, int b) => a * b;

    // subtraction
    static int Sub(int a, int b)
    {
        if (a > b)
        { 
            return a - b;
        }
        else
        {
            return b - a;
        }
    }

     // division
    static int Div(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Division by zero");
            return 0;
        }
        return a / b;
    }

    // remainder
    static int Mod(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Division by zero");
            return 0;
        }
        return a % b;
    }

    public static void Main(string[] args)
    {
        int choice = 0;

        while (choice != 6)   // loop until Exit
        {
            Console.WriteLine("\n--- Calculator Menu ---");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Modulus");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            if (choice >= 1 && choice <= 5)
            {
                Console.Write("Enter first number: ");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter second number: ");
                int b = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1: Console.WriteLine("Result = " + Add(a, b)); break;
                    case 2: Console.WriteLine("Result = " + Sub(a, b)); break;
                    case 3: Console.WriteLine("Result = " + Mul(a, b)); break;
                    case 4: Console.WriteLine("Result = " + Div(a, b)); break;
                    case 5: Console.WriteLine("Result = " + Mod(a, b)); break;
                }
            }
            else if (choice != 6)
            {
                Console.WriteLine("Invalid choice, try again.");
            }
        }

        Console.WriteLine("Exiting Calculator. Goodbye!");
    }
}


