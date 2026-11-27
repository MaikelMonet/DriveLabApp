using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.UILogic
{
    public static class DisplayMenus
    {
        public static void DisplayStartMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("Please choose from the following options: ");
            Console.WriteLine("1. Register Device");
            Console.WriteLine("2. Start Test");
            Console.WriteLine("3. View Test Results");
            Console.WriteLine("4. Remove available devices");
            Console.WriteLine("5. View registered devices");
            Console.WriteLine("6. Update existing device information");
            Console.WriteLine("7. Exit");
            Console.WriteLine("====================================================");
            Console.WriteLine();
            Console.Write("Enter your choice: ");
            Console.WriteLine();
        }

        public static void DisplayDevicePropertyMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("Please choose which attribute you wish to update: ");
            Console.WriteLine("1. Update Model");
            Console.WriteLine("2. Update Storage Type");
            Console.WriteLine("3. Update Capacity");
            Console.WriteLine("====================================================");
            Console.WriteLine();
            Console.Write("Enter your choice: ");
            Console.WriteLine();
        }
    }
}
