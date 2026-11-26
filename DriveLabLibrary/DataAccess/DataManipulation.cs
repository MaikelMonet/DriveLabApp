using DriveLabLibrary.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.DataAccess
{
    public static class DataManipulation
    {
        public static void RemoveDeviceFromStorage(DataStoredInMemory dataStorage)
        {
            bool forCreation = false;
            bool initiateRemoval = false;
            bool successfullyRemoved = false;

            string? serialNumber = ValidateSerialNumber(dataStorage, forCreation);

            initiateRemoval = UserPrompts.ComfirmRemovalChoice();

            if (initiateRemoval == true)
            {
                successfullyRemoved = dataStorage.RemoveDeviceFromStorage(serialNumber);
            }

            UserPrompts.FinalizeRemovalProcess(initiateRemoval, successfullyRemoved);
        }

        public static void RegisterNewDevice(DataStoredInMemory dataStorage)
        {
            bool forCreation = true;

            string? model = UserPrompts.AskUserForInput("What is the Model of your device?");

            string? serialNumber = ValidateSerialNumber(dataStorage, forCreation);

            string? type = UserPrompts.AskUserForInput("What is your device type?");

            string? capacity = UserPrompts.AskUserForInput("What is the capacity(GB) of your device? ");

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
                    serialNumber = UserPrompts.AskUserForInput("What is the serial number for your device:");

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
                    serialNumber = UserPrompts.AskUserForInput("What is the corresponding serial number for the device you wish to remove:");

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

        
    }
}
