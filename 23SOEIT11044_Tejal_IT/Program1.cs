using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23SOEIT11044_Tejal_IT
{
    internal class Program1
    {
       
            // Demo class with private instance variable n1 and static variable n2
class Demo
        {
            private int n1;
            private static int n2 = 20;

            // Constructor to initialize n1
            public Demo(int value)
            {
                n1 = value;
            }

            // Property to get n1 value (optional if you want direct access)
            public int N1
            {
                get { return n1; }
                set { n1 = value; }
            }

            // Static property to get n2 value
            public static int N2
            {
                get { return n2; }
            }
        }

        // Another class to perform addition and multiplication using Demo class members
        class DemoImplemented
        {
            public int Add(Demo obj)
            {
                return obj.N1 + Demo.N2;
            }

            public int Multiply(Demo obj)
            {
                return obj.N1 * Demo.N2;
            }
        }

        // Example usage
        class Program
        {
            static void Main(string[] args)
            {
                Demo d = new Demo(10);  // n1 = 10
                DemoImplemented demoImpl = new DemoImplemented();

                int sum = demoImpl.Add(d);
                int product = demoImpl.Multiply(d);

                Console.WriteLine($"Sum: {sum}");
                Console.WriteLine($"Product: {product}");
            }
        }

    }
}

