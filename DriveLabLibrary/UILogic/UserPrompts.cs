using DriveLab.UILogic;
using DriveLabLibrary.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.UILogic
{
    public static class UserPrompts
    {
        public static bool ConfirmRemovalChoice()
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

        public static bool ConfirmUpdateOfDeviceInformation()
        {
            bool goAheadWithUpdate = false;
            string? userResponse = "no";

            do
            {
                Console.WriteLine("Are you sure you wish to update this device? yes/no ");

                userResponse = Console.ReadLine()?.Trim();

                if (userResponse?.ToLower() == "no")
                {
                    goAheadWithUpdate = false;
                    break;
                }
                else if (userResponse?.ToLower() == "yes")
                {
                    goAheadWithUpdate = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid response!");
                }

            } while (true);

            return goAheadWithUpdate;
        }

        public static int AskForInformationToUpdate()
        {
            bool validChoice = false;
            int choice = 0;

            //TODO - test this!
            while (validChoice == false)
            {
                DisplayMenus.DisplayDevicePropertyMenu();

                choice = int.TryParse(Console.ReadLine(), out choice) ? choice : 0;

                if (choice < 0 || choice > 3)
                {
                    UserPrompts.PromptInvalidChoice();
                }
                else
                {
                    validChoice = true;
                }
            }

            return choice;
        }
        public static void FinalizeRemovalProcess(bool goAheadWithRemoval, bool successfullyRemoved)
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

        public static void FinalizeUpdateProcess(bool goAheadWithUpdate, bool successfullyUpdated)
        {

            if (successfullyUpdated == true)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("Device was successfully updated!");
                Console.WriteLine("================================");
            }
            else if (goAheadWithUpdate == false)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("Cancelling Update");
                Console.WriteLine("================================");
            }
            else
            {
                //TODO a loop is required around here....
                Console.WriteLine("There was an error with the update");
                Console.WriteLine("Please try again");
            }

        }

        public static string AskUserForInput(string question)
        {
            string? output = "";

            do
            {
                Console.WriteLine($"{question}");

                output = Console.ReadLine();

            } while (InputDataValidation.ValidateString(output!, question) == false);

            return output!;
        }

        public static void PromptUserForInput()
        {
            Console.WriteLine("You have not provided a valid input");
            Console.WriteLine("Please try again:");
        }

        public static void PromptInvalidChoice()
        {
            Console.WriteLine("Invalid choice. Please try again.");
            Thread.Sleep(2000); // Wait for 2 seconds before clearing the console
            Console.Clear();
        }

    }
}
