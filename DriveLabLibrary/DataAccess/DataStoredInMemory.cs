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
                Model = model.ToUpper() ?? "UNKNOWN MODEL",
                SerialNumber = serialNumber.ToUpper() ?? "UNKNOWN SERIAL NUMBER",
                Type = type.ToUpper() ?? "UNKNOWN TYPE",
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
