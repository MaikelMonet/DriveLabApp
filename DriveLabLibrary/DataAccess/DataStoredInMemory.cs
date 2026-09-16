using DriveLabLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.DataAccess
{
    public class DataStoredInMemory
    {
        //Storing devices in memory for the moment
        private readonly List<DeviceModel> devices = new List<DeviceModel>();

        public void SaveNewDevice(string? model, string? serialNumber, string? type, string? capacity)
        {
            DeviceModel newDevice = new DeviceModel
            {
                Model = model!.ToUpper() ?? "UNKNOWN DEVICE",
                SerialNumber = serialNumber!.ToUpper() ?? "UNKNOWN SERIAL",
                Type = type!.ToUpper() ?? "UNKNOWN TYPE",
                CapacityGB = int.Parse(capacity!)
            };

            devices.Add(newDevice);
        }

        public List<DeviceModel> ExposeCurrentMemory()
        {
            // Exposes a new List<DeviceModel>, not "devices"
            List<DeviceModel> ListToBeExposed = new List<DeviceModel>();

            ListToBeExposed.AddRange(devices);

            return ListToBeExposed;
        }

        public bool IsSerialNumberAlreadyInStorage(string serialNumber)
        {
            bool output = false;

            foreach (DeviceModel device in devices)
            {
                if (device.SerialNumber == serialNumber.ToUpper())
                {
                    output = true;
                    break;
                }
            }

            return output;
        }

        public bool RemoveDeviceFromStorage(string serialNumber)
        {
            bool removed = false;

            // Find the device first without mutating the collection during enumeration
            DeviceModel? target = null;

            foreach (DeviceModel device in devices)
            {
                if (device.SerialNumber == serialNumber)
                {
                    target = device;
                    break;
                }
            }

            if (target != null)
            {
                removed = devices.Remove(target);
            }

            return removed;
        }
    }
}
