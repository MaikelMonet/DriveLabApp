using DriveLabLibrary.Models;
using DriveLabLibrary.UILogic;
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


        public bool UpdateSerialNumber(string serialNumber, int choice, string newValue)
        {
            bool updated = false;

            switch (choice)
            {
                case 1:
                    updated = UpdateDeviceModel(serialNumber, newValue);
                    break;
                case 2:
                    updated = UpdateDeviceType(serialNumber, newValue);
                    break;
                case 3:
                    updated = UpdateDeviceCapacity(serialNumber, newValue);
                    break;
                
            }

            return updated;
        }
        private bool UpdateDeviceModel(string serialNumber, string newValue)
        {
            foreach (DeviceModel device in devices)
            {
                if (device.SerialNumber == serialNumber)
                {
                    device.Model = newValue;
                    return true;
                }
            }
            return false;
        }

        private bool UpdateDeviceType(string serialNumber, string newValue)
        {
            foreach (DeviceModel device in devices)
            {
                if (device.SerialNumber == serialNumber)
                {
                    device.Type = newValue;
                    return true;
                }
            }
            return false;
        }

        private bool UpdateDeviceCapacity(string serialNumber, string newValue)
        {
            foreach (DeviceModel device in devices)
            {
                if (device.SerialNumber == serialNumber)
                {
                    device.CapacityGB = int.Parse(newValue);
                    return true;
                }
            }
            return false;
        }
    }
}
