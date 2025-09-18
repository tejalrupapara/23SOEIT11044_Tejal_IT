using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23SOEIT11044_Tejal_IT
{
    internal class Pattern
    {
      


    
        static void Main()
        {
            int number = 1;
            int rows = 4; 

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(number + " ");
                    number++;
                }
                Console.WriteLine();
            }

            Console.ReadLine(); 
        }
    }




}
