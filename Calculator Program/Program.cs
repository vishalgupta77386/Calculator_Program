using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter the First Number : ");
                int Number1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter  the second Number : ");
                int Number2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Operator : (+ , - , * , /) : ");
                int Operator = Convert.ToChar(Console.ReadLine());

                double result = 0;

                switch (Operator)
                {
                    case '+':
                        result = Number1 + Number2;
                        Console.WriteLine("Result : " + result);
                        break;

                    case '-':
                        result = Number1 - Number2;
                        Console.WriteLine("Result : " + result);
                        break;

                    case '*':
                        result = Number1 * Number2;
                        Console.WriteLine("Result : " + result);
                        break;

                    case '/':

                        if(Number2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed");
                        } else
                        {
                            result = Number1 / Number2;
                            Console.WriteLine("Result : " + result);
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid Operator! Please enter +, -, * or /");
                        break;

                }
            }
            catch(FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Calculator program ended");
            }

        }
    }
}
