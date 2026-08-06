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

        public void SaveNewDevice(string? model, string? serialNumber, string? type, int? capacity)
        {
            DeviceModel newDevice = new DeviceModel
            {
                Model = model.ToUpper(),
                SerialNumber = serialNumber.ToUpper(),
                Type = type.ToUpper(),
                CapacityGB = capacity ?? 0
            };

            devices.Add(newDevice);
        }

        public List<DeviceModel> ExposeCurrentMemory()
        {
            return devices;
        }
    }
}
