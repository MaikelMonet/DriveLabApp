using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLabLibrary.Models
{
    public class DeviceModel
    {
        public required string Model { get; set; }
        public required string SerialNumber { get; set; }
        public required string Type { get; set; } // HDD / SSD
        public int CapacityGB { get; set; }
    }
}
