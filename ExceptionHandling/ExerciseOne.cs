using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    internal class ExerciseOne
    {
        public static int[] GetUserInputs()
        {
            Console.WriteLine("Please enter one number");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter another number");
            int number2 = int.Parse(Console.ReadLine());

            return [number1, number2];
        }

        public static int DivideUserInputs()
        {
            int[] inputNumbers;

            try  
            {
               inputNumbers = GetUserInputs();
            }
            catch (FormatException e)
            {
                
                    Console.WriteLine(e.Message);
                    inputNumbers = GetUserInputs();
            }

            //try
            //{
            //    inputNumbers = GetUserInputs();
            //}
            catch (DivideByZeroException e)
            {
                Console.WriteLine(e.Message);
                inputNumbers = GetUserInputs();
            }


            int answer = Divide(inputNumbers[0], inputNumbers[1])
            return answer;
        }

        public static int Divide(int number1, int number2)
        {
            return number1 / number2;
        }
    }
}
