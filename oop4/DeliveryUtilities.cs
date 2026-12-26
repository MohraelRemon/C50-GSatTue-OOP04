using System;
using System.Collections.Generic;
using System.Text;

namespace oop4
{
    internal  static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("========================================");
        }

        public static void PrintSystemTitle(string title = "Delivery Center")
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }
}
