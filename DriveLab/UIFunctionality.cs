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
                        RemoveDeviceFromStorage(newStorage);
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

        private static void RemoveDeviceFromStorage(DataStoredInMemory dataStorage)
        {
            bool forCreation = false;
            bool initiateRemoval = false;
            bool successfullyRemoved = false;

            string? serialNumber = ValidateSerialNumber(dataStorage, forCreation);

            initiateRemoval = ComfirmRemovalChoice();

            if (initiateRemoval == true)
            {
                successfullyRemoved = dataStorage.RemoveDeviceFromStorage(serialNumber);
            }

            FinalizeRemovalProcess(initiateRemoval, successfullyRemoved);
        }

        private static void FinalizeRemovalProcess(bool goAheadWithRemoval, bool successfullyRemoved)
        {
            if (successfullyRemoved == true)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("Device was successfully removed!");
                Console.WriteLine("================================");
            }
            else if (goAheadWithRemoval == false)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("Cancelling Removal");
                Console.WriteLine("================================");
            }
            else
            {
                //TODO a loop is required around here....
                Console.WriteLine("There was an error with the removal");
                Console.WriteLine("Please try again");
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

        private static void RegisterNewDevice(DataStoredInMemory dataStorage)
        {
            bool forCreation = true;

            string? model = AskUserForInput("What is the Model of your device?");

            string? serialNumber = ValidateSerialNumber(dataStorage, forCreation);

            string? type = AskUserForInput("What is your device type?");

            string? capacity = AskUserForInput("What is the capacity(GB) of your device? ");

            //All input DATA must be fully validated before being passed on for storage
            dataStorage.SaveNewDevice(model, serialNumber, type, capacity);

            Console.WriteLine("New device successfully registered!");
            Thread.Sleep(2000);
            Console.Clear();
        }

        private static string ValidateSerialNumber(DataStoredInMemory dataStorage, bool forCreation)
        {
            bool AskAgain = false;
            string serialNumber;

            do
            {
                if (forCreation == true)
                {
                    serialNumber = AskUserForInput("What is the serial number for your device:");

                    if (dataStorage.IsSerialNumberAlreadyInStorage(serialNumber))
                    {
                        Console.WriteLine("This device is already registered");
                        Console.WriteLine("Please try another");
                        AskAgain = true;
                    }
                    else
                    {
                        AskAgain = false;
                    } 
                }
                else
                {
                    serialNumber = AskUserForInput("What is the corresponding serial number for the device you wish to remove:");

                    if (dataStorage.IsSerialNumberAlreadyInStorage(serialNumber))
                    {
                        AskAgain = false;
                    }
                    else
                    {
                        Console.WriteLine("Serial number not found, Please try again");
                        AskAgain = true;
                    }
                }

            } while (AskAgain);

            return serialNumber;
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

        private static string AskUserForInput(string question)
        {
            string? output = "";

            do
            {
                Console.WriteLine($"{question}");

                output = Console.ReadLine();

            } while (InputDataValidation.ValidateString(output!,question) == false);

            return output!;
        }

        private static bool ComfirmRemovalChoice()
        {
            bool goAheadWithRemoval = false;
            string? userResponse = "no";

            do
            {
                Console.WriteLine("Are you sure you wish to remove the device? yes/no ");

                userResponse = Console.ReadLine()?.Trim();

                if (userResponse?.ToLower() == "no")
                {
                    goAheadWithRemoval = false;
                    break;
                }
                else if (userResponse?.ToLower() == "yes")
                {
                    goAheadWithRemoval = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid response!");
                } 

            } while (true);

            return goAheadWithRemoval;
           
        }
    }
}
