using DriveLabLibrary.DataAccess;
using DriveLabLibrary.Models;
using DriveLabLibrary.UILogic;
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
                DisplayMenus.DisplayStartMenu();

                int choice = int.TryParse(Console.ReadLine(), out choice) ? choice : 0;

                switch (choice)
                {
                    case 1:
                        DeviceDataHandler.RegisterNewDevice(newStorage);
                        break;
                    case 2:
                        // Handle Start Test
                        break;
                    case 3:
                        // Handle View Test Results
                        break;
                    case 4:
                        DeviceDataHandler.BeginRemovalOfDeviceFromStorage(newStorage);
                        break;
                    case 5:
                        DisplayCurrentDevices(newStorage);
                        break;
                    case 6:
                        DeviceDataHandler.BeginUpdateOfExistingDeviceInformation(newStorage);
                        break;
                    case 7:
                        ExitApplication();
                        exit = true;
                        break;
                    default:
                        UserPrompts.PromptInvalidChoice();
                        break;
                }
            }
        }

        private static void ExitApplication()
        {
            Console.Clear();
            Console.WriteLine("Exiting ...");
            Console.WriteLine("Thank you for using the application.");
        }

        private static void DisplayCurrentDevices(DataStoredInMemory dataStorage)
        {
            if (dataStorage.ExposeCurrentMemory().Any())
            {
                Console.Clear();
                Console.WriteLine("These are the devices currently registered with us: ");
                Console.WriteLine("====================================================");
                Console.WriteLine();

                DisplayData.DisplayRegisteredDevices(dataStorage);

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
