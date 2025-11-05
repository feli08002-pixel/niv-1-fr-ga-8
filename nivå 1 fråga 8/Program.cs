using System;

namespace Nivå_1_fråga_8
{
    class Program
    {
        static void Main(string[] args)
           {
            int sum = 1;
            
            for (int i = 1; i <= 5; i++)
            {
                sum *= i;
                
            }
            Console.WriteLine(sum);
        }
    }
}
