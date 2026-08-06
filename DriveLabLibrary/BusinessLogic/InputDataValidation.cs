using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.BusinessLogic
{
    public class InputDataValidation
    {
        public static string ValidateString(string dataToValidate)
        {
            bool stringIsValid = false;
            while (stringIsValid == false)
            {
                if (dataToValidate.IsWhiteSpace() || string.IsNullOrEmpty(dataToValidate))
                {
                    PromptUserForInput();
                    dataToValidate = Console.ReadLine();
                }
                else
                {
                    stringIsValid = true;
                }
            }
            return dataToValidate;
        }

        public static string ValidateType(string type)
        {
            bool stringIsType = false;
            string validString = ValidateString(type);

            while (stringIsType == false)
            {
                //TODO - need to fix validation here
                if (validString.ToLower() == "hdd" || validString.ToLower() == "ssd")
                {
                    stringIsType = true;
                }
                else
                {
                    PromptUserForInput();
                    type = Console.ReadLine();
                }
            }

            return type.ToUpper();
        }

        private static void PromptUserForInput()
        {
            Console.WriteLine("You have not provided a valid input");
            Console.WriteLine("Please try again:");
        }

        public static int ValidateCapacity(string capacity)
        {
            //TODO - Need to confirm this works as intended
            bool capacityIsValid = false;
            int validcapacity = 0;
            string validString = ValidateString(capacity);

            while (capacityIsValid == false)
            {
                if (int.TryParse(validString, out validcapacity))
                {
                    if(validcapacity > 0)
                    {
                        capacityIsValid = true;
                    }
                }
                else
                {
                    PromptUserForInput();
                    capacity = Console.ReadLine();
                }
            }

            return validcapacity;
        }
    }
}
