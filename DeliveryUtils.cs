using System;

namespace GNET71_OOP05
{
    internal static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            PrintSeparator();
        }
    }
}