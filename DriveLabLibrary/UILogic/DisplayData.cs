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
    }
}
