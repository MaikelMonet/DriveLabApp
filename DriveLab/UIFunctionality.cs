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

            DataStoredInMemory newStorage = new DataStoredInMemory();

            Console.WriteLine("Welcome to DriveLab!");

            while (!exit)
            {
                DisplayMenu();

                Console.Write("Enter your choice: ");

                int choice = int.TryParse(Console.ReadLine(), out choice) ? choice : 0;

                switch (choice)
                {
                    case 1:
                        RegisterNewDevice(newStorage);
                        break;
                    case 2:
                        // Handle Start Test
                        break;
                    case 3:
                        // Handle View Test Results
                        break;
                    case 4:
                        DisplayCurrentDevices(newStorage);
                        break;
                    case 5:
                        ExitApplication();
                        exit = true;
                        break;
                    default:
                        PromptInvalidChoice();
                        break;
                }
            }
        }

        public static void DisplayMenu()
        {
            Console.WriteLine("Please chose from the following options:");
            Console.WriteLine("1. Register Device");
            Console.WriteLine("2. Start Test");
            Console.WriteLine("3. View Test Results");
            Console.WriteLine("4. View registered devices");
            Console.WriteLine("5. Exit");
        }

        private static void ExitApplication()
        {
            Console.Clear();
            Console.WriteLine("Exiting the application...");
            Console.WriteLine("Thank you for using the application.");
        }
        private static void PromptInvalidChoice()
        {
            Console.WriteLine("Invalid choice. Please try again.");
            Thread.Sleep(2000); // Wait for 2 seconds before clearing the console
            Console.Clear();
        }

        private static void RegisterNewDevice(DataStoredInMemory dataStorage)
        {
            Console.WriteLine("What is the Model of your device?");
            string? model = InputDataValidation.ValidateString(Console.ReadLine());

            Console.WriteLine("What is the Serial Number of your device?");
            string? serialNumber = InputDataValidation.ValidateString(Console.ReadLine());

            Console.WriteLine("What is your device type?");
            string? type = InputDataValidation.ValidateType(Console.ReadLine());

            Console.WriteLine("What is the capacity of your device?");
            int? capacity = InputDataValidation.ValidateCapacity(Console.ReadLine());

            //All input DATA must be fully validated before beinged passed on for storage
            dataStorage.SaveNewDevice(model, serialNumber, type, capacity);

            Console.WriteLine("New device successfully registered!");
            Thread.Sleep(2000);
            Console.Clear();
        }

        private static void DisplayCurrentDevices(DataStoredInMemory dataStorage)
        {
            Console.Clear();
            Console.WriteLine("These are the devices currently registered with us: ");
            Console.WriteLine("====================================================");
            Console.WriteLine();

            foreach (DeviceModel device in dataStorage.ExposeCurrentMemory())
            {
                Console.WriteLine($"Model: {device.Model}, Serial Number: {device.SerialNumber}, Type: {device.Type}, Capacity: {device.CapacityGB} GB");
            }

            Console.WriteLine();
        }
    }
}
