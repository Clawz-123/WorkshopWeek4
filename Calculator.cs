using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkshopWeek4
{
    internal class Calculator
    {

        // Method without return type
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Methods with return types
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method with default parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
