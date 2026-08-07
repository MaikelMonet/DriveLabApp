using DriveLabLibrary.DataAccess;
using DriveLabLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.BusinessLogic
{
    public static class InputDataValidation
    {
        public static bool ValidateString(string dataToValidate, string question)
        {
            bool output = false;

            if (dataToValidate.IsWhiteSpace() || string.IsNullOrEmpty(dataToValidate))
            {
                PromptUserForInput();
                output = false;
            }
            else if (question.Contains("type".ToLower()))
            {
                output = ValidateType(dataToValidate);

            }
            else if(question.Contains("capacity".ToLower()))
            {
                output = ValidateCapacity(dataToValidate);
            }
            else
            {
                output = true;
            }

            return output;
        }

        public static bool ValidateType(string type)
        {
            bool stringIsType = false;

            if (type.ToLower() == "hdd" || type.ToLower() == "ssd")
            {
                stringIsType = true;
            }
            else
            {
                PromptUserForInput();
            }

            return stringIsType;
        }

        private static void PromptUserForInput()
        {
            Console.WriteLine("You have not provided a valid input");
            Console.WriteLine("Please try again:");
        }

        private static bool ValidateCapacity(string capacity)
        {
            //TODO - Need to confirm this works as intended
            bool capacityIsValid = false;

            if (int.TryParse(capacity, out int result) && result > 0)
            {
                    capacityIsValid = true;
            }
            else
            {
                PromptUserForInput();
            }
            
            return capacityIsValid;
        }
    }
}
