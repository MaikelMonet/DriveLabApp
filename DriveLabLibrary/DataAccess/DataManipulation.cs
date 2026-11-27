using DriveLabLibrary.UILogic;

namespace DriveLabLibrary.DataAccess
{
    public static class DataManipulation
    {
        public static void InitiateRemovalOfDeviceFromStorage(DataStoredInMemory dataStorage)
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


        public static void UpdateExistingDeviceInformation(DataStoredInMemory dataStorage)
        {
            bool initiateUpdate = false;
            bool successfullyUpdated = false;

            string? serialNumber = ValidateSerialNumber(dataStorage, "update");

            //initiateUpdate = UserPrompts.ConfirmRemovalChoice();

            if (initiateUpdate == true)
            {
                successfullyUpdated = dataStorage.RemoveDeviceFromStorage(serialNumber);
            }

            UserPrompts.FinalizeRemovalProcess(initiateUpdate, successfullyUpdated);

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
                    // TODO - Extract to private method "InitiateCreationProcess"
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
                else if (purpose.Contains("deletion"))
                {
                    // TODO - Extract to private method "InitiateDeletionProcess"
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
                else if (purpose.Contains("update"))
                {
                    // TODO - Extract to private method "InitiateUpdateProcess"
                    serialNumber = UserPrompts.AskUserForInput("What is the corresponding serial number you wish to update");

                    if (dataStorage.IsSerialNumberAlreadyInStorage(serialNumber))
                    {
                        DisplayData.DisplayDeviceInformation(dataStorage, serialNumber);

                        int userChoice = UserPrompts.AskForIformationToUpdate();

                        ChooseAttributeToUpdate(userChoice);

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

        private static void ChooseAttributeToUpdate(int choice)
        {
            switch (choice)
            {
                case 1:
                    // Handle Model update
                    break;
                case 2:
                    // Handle Storage Type update
                    break;
                case 3:
                    // Handle Capacity update
                    break;
                default:
                    UserPrompts.PromptInvalidChoice();
                    break;
            }
        }

}
}
