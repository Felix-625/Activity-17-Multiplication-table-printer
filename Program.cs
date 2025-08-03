using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_17_Multiplication_table_printer
{
    internal class Program
    {
        static void Main(string[] args)
        {

                int number;
                int result;
                // Ask user to input a number
                Console.Write("Enter a number: ");
                number = int.Parse(Console.ReadLine());

                //Display the number entered
                Console.WriteLine($"\nMultiplication Table for #{number}:\n");

                // Loop from 1 to 10 and multiply the entered number
                for (int i = 1; i <= 10; i++)
                {
                    result = number * i;
                    // print result
                    Console.WriteLine($"{number} x {i} = {result}");
                }
            
        }

    }
}

