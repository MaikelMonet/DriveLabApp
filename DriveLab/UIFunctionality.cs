using DriveLabLibrary.BusinessLogic;
using DriveLabLibrary.DataAccess;
using DriveLabLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLab
{
    public class UIFunctionality
    {

        public static void BeginProgram()
        {
            bool exit = false;

            DataStoredInMemory newStorage = new();

            Console.WriteLine("Welcome to DriveLab!");

            while (exit == false)
            {
                DisplayMenu();

                Console.Write("Enter your choice: ");

                int choice = int.TryParse(Console.ReadLine(), out choice) ? choice : 0;

                switch (choice)
                {
                    case 1:
                        DataManipulation.RegisterNewDevice(newStorage);
                        break;
                    case 2:
                        // Handle Start Test
                        break;
                    case 3:
                        // Handle View Test Results
                        break;
                    case 4:
                        DataManipulation.RemoveDeviceFromStorage(newStorage);
                        break;
                    case 5:
                        DisplayCurrentDevices(newStorage);
                        break;
                    case 6:
                        ExitApplication();
                        exit = true;
                        break;
                    default:
                        PromptInvalidChoice();
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("Please chose from the following options:");
            Console.WriteLine("1. Register Device");
            Console.WriteLine("2. Start Test");
            Console.WriteLine("3. View Test Results");
            Console.WriteLine("4. Remove available devices");
            Console.WriteLine("5. View registered devices");
            Console.WriteLine("6. Exit");
            Console.WriteLine("====================================================");
            Console.WriteLine();
        }

        private static void ExitApplication()
        {
            Console.Clear();
            Console.WriteLine("Exiting ...");
            Console.WriteLine("Thank you for using the application.");
        }
        private static void PromptInvalidChoice()
        {
            Console.WriteLine("Invalid choice. Please try again.");
            Thread.Sleep(2000); // Wait for 2 seconds before clearing the console
            Console.Clear();
        }

        private static void DisplayCurrentDevices(DataStoredInMemory dataStorage)
        {
            if (dataStorage.ExposeCurrentMemory().Any())
            {
                Console.Clear();
                Console.WriteLine("These are the devices currently registered with us: ");
                Console.WriteLine("====================================================");
                Console.WriteLine();

                foreach (DeviceModel device in dataStorage.ExposeCurrentMemory())
                {
                    Console.WriteLine($"Model: {device.Model} | Serial Number: {device.SerialNumber} | Type: {device.Type} | Capacity: {device.CapacityGB} GB");
                }

                Console.WriteLine("====================================================");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("====================================================");
                Console.WriteLine("There are currently no devices registered with us");
                Console.WriteLine("Register some please!! ");
                Console.WriteLine("====================================================");
                Console.WriteLine();
                Thread.Sleep(3000);
                Console.Clear();
            }
        }

    }
}
