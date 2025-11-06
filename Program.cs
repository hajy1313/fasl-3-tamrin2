using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_2_fasl_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("EnterNumber : ");
            long n = Convert.ToInt64(Console.ReadLine());
            long temp;
            long sum = 0;
            while (n >= 1)
            {
                long b = n % 10;
                sum += b;
                n /= 10;
                
                if (sum >= 10)
                {
                    temp = sum;
                    sum = n;
                    n = temp;
                }

            }
            Console.WriteLine(sum);

            





        }
    }
}
