using DriveLab.UILogic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.UILogic
{
    public static class UserPrompts
    {
        public static bool ComfirmRemovalChoice()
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
