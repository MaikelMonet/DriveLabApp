using DriveLabLibrary.DataAccess;
using DriveLabLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace DriveLabLibrary.UILogic
{
    public class DisplayData
    {
        public static void DisplayRegisteredDevices(DataStoredInMemory dataStorage)
        {
            foreach (DeviceModel device in dataStorage.ExposeCurrentMemory())
            {
                Console.WriteLine($"Model: {device.Model} | Serial Number: {device.SerialNumber} | Type: {device.Type} | Capacity: {device.CapacityGB} GB");
            }
        }

        // TODO - test this!
        public static void DisplayDeviceInformation(DataStoredInMemory dataStorage, string serialNumber, int choice = 0, string? valueToDisplay = null)
        {
            DeviceModel device = dataStorage.ExposeCurrentMemory().First(x => x.SerialNumber == serialNumber);

            if (device != null)
            {
                Console.WriteLine("Here's the details of the current device");
                Console.WriteLine($"Model: {device.Model} | Serial Number: {device.SerialNumber} | Type: {device.Type} | Capacity: {device.CapacityGB} GB");
            }
            else
            {
                Console.WriteLine("There was an error!");
            }

            if (choice == 1)
            {
                Console.WriteLine("Here's the details with the updated model");
                Console.WriteLine($"Model: {valueToDisplay} | Serial Number: {device?.SerialNumber} | Type: {device?.Type} | Capacity: {device?.CapacityGB} GB");
            }

            if (choice == 2)
            {
                Console.WriteLine("Here's the details with the updated type");
                Console.WriteLine($"Model: {device?.Model} | Serial Number: {device?.SerialNumber} | Type: {valueToDisplay} | Capacity: {device?.CapacityGB} GB");
            }

            if (choice == 3)
            {
                Console.WriteLine("Here's the details with the updated capacity");
                Console.WriteLine($"Model: {device?.Model} | Serial Number: {device?.SerialNumber} | Type: {device?.Type} | Capacity: {valueToDisplay} GB");
            }
        }

    }
}
