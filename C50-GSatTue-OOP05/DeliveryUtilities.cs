using System;

namespace C50_GSatTue_OOP05
{
    public static class DeliveryUtilities
    {
        private const int LineWidth = 42;

        public static void PrintSeparator()
        {
            Console.WriteLine(new string('=', LineWidth));
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            PrintSeparator();
            Console.WriteLine();
        }
    }
}
