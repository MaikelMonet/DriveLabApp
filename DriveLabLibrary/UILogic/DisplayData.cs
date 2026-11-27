using DriveLabLibrary.DataAccess;
using DriveLabLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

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
        public static void DisplayDeviceInformation(DataStoredInMemory dataStorage, string serialNumber)
        {
            DeviceModel device = dataStorage.ExposeCurrentMemory().First(x => x.SerialNumber == serialNumber);

            if (device != null)
            {
                Console.WriteLine($"Model: {device.Model} | Serial Number: {device.SerialNumber} | Type: {device.Type} | Capacity: {device.CapacityGB} GB");
            }
            else
            {
                Console.WriteLine("There was an error!");
            }
        }
    }
}
