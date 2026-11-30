using DriveLab.UILogic;
using DriveLabLibrary.Models;
using DriveLabLibrary.UILogic;

namespace DriveLabLibrary.DataAccess
{
    public static class DeviceDataHandler
    {
        public static void BeginRemovalOfDeviceFromStorage(DataStoredInMemory dataStorage)
        {
            bool initiateRemoval = false;
            bool successfullyRemoved = false;

            string? serialNumber = ValidateSerialNumber(dataStorage, "deletion");

            initiateRemoval = UserPrompts.ConfirmRemovalChoice();

            if (initiateRemoval == true)
            {
                successfullyRemoved = dataStorage.RemoveDeviceFromStorage(serialNumber);
            }

            UserPrompts.FinalizeRemovalProcess(initiateRemoval, successfullyRemoved);
        }


        public static void BeginUpdateOfExistingDeviceInformation(DataStoredInMemory dataStorage)
        {
            bool initiateUpdate = false;
            bool successfullyUpdated = false;
            int userChoice = 0;
            string? newValueToUpdate = "";

            string? serialNumber = ValidateSerialNumber(dataStorage, "update");

            (userChoice, newValueToUpdate) = PrepareDeviceInformationUpdate(dataStorage, serialNumber);

            initiateUpdate = UserPrompts.ConfirmUpdateOfDeviceInformation();

            if (initiateUpdate == true)
            {
                successfullyUpdated = dataStorage.UpdateSerialNumber(serialNumber, userChoice, newValueToUpdate);
            }

            UserPrompts.FinalizeUpdateProcess(initiateUpdate, successfullyUpdated);
        }

        public static void RegisterNewDevice(DataStoredInMemory dataStorage)
        {
            string? model = UserPrompts.AskUserForInput("What is the Model of your device?");

            string? serialNumber = ValidateSerialNumber(dataStorage, "creation");

            string? type = UserPrompts.AskUserForInput("What is your device type?");

            string? capacity = UserPrompts.AskUserForInput("What is the capacity(GB) of your device? ");

            //All input DATA must be fully validated before being passed on for storage
            dataStorage.SaveNewDevice(model, serialNumber, type, capacity);

            Console.WriteLine("New device successfully registered!");
            Thread.Sleep(2000);
            Console.Clear();
        }

        private static string ValidateSerialNumber(DataStoredInMemory dataStorage, string purpose)
        {
            bool AskAgain = false;
            string serialNumber = string.Empty;

            do
            {
                if (purpose.Contains("creation"))
                {
                    InitiateCreationProcess(dataStorage, out AskAgain, out serialNumber);
                }
                else if (purpose.Contains("deletion"))
                {
                    InitiateDeletionProcess(dataStorage, out AskAgain, out serialNumber);
                }
                else if (purpose.Contains("update"))
                {
                    InitiateUpdateProcess(dataStorage, out AskAgain, out serialNumber);
                }

            } while (AskAgain);

            return serialNumber;
        }

        private static void InitiateUpdateProcess(DataStoredInMemory dataStorage, out bool AskAgain, out string serialNumber)
        {
            serialNumber = UserPrompts.AskUserForInput("What is the corresponding serial number you wish to update");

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

        private static void InitiateDeletionProcess(DataStoredInMemory dataStorage, out bool AskAgain, out string serialNumber)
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

        private static void InitiateCreationProcess(DataStoredInMemory dataStorage, out bool AskAgain, out string serialNumber)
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

        private static (int,string) PrepareDeviceInformationUpdate(DataStoredInMemory dataStorage, string serialNumber)
        {

            DisplayData.DisplayDeviceInformation(dataStorage, serialNumber);

            int userChoice = UserPrompts.AskForInformationToUpdate();

            string newValueToUpdate = ChooseAttributeToUpdate(userChoice);

            DisplayData.DisplayDeviceInformation(dataStorage, serialNumber, userChoice, newValueToUpdate);

            return (userChoice, newValueToUpdate);
        }

        private static string ChooseAttributeToUpdate(int choice)
        {
            string newValueToReturn = "";

            switch (choice)
            {
                case 1:
                    newValueToReturn = CaptureNewDeviceModel();
                    break;
                case 2:
                    newValueToReturn = CaptureNewDeviceStorageType();
                    break;
                case 3:
                    newValueToReturn = CaptureNewDeviceCapacity();
                    break;
                default:
                    UserPrompts.PromptInvalidChoice();
                    break;
            }

            return newValueToReturn;
        }

        private static string CaptureNewDeviceModel()
        {
            string newModel = UserPrompts.AskUserForInput("What is the new model you wish to update to: ");

            return newModel;
        }

        private static string CaptureNewDeviceStorageType()
        {
            string newType= UserPrompts.AskUserForInput("What is the new type you wish to update to: ");

            return newType;
        }

        private static string CaptureNewDeviceCapacity()
        {
            
            string newCapcity = UserPrompts.AskUserForInput("What is the new capacity you wish to update to: ");

            return newCapcity;
        }
    }
}
