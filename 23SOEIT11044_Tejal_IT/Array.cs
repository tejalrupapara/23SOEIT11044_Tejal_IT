using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23SOEIT11044_Tejal_IT
{
    internal class Array
    {
      
        static void Main()
        {
            int[] array = { 5, 8, 2, 9, 1, 7 };

            Console.Write("Enter the element to search: ");
            int target = Convert.ToInt32(Console.ReadLine());

          
            int found = 0;

            
            foreach (int element in array)
            {
                if (element == target)
                {
                    found = 1;
                    break;
                }
            }

            
            Console.WriteLine(found);
        }
    }


}
