using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    // Device Class is Sealed Here
    public sealed class Device
    {
        public string DeviceName { get; set; }
        public string OperatingSystem { get; set; }

        public Device(string deviceName, string operatingSystem)
        {
            DeviceName = deviceName;
            OperatingSystem = operatingSystem;
        }

        public void ShowDeviceInfo()
        {
            Console.WriteLine($"Device: {DeviceName}, OS: {OperatingSystem}");
        }
    }

    // Adding Extension Method to Device
    public static class DeviceExtensions
    {
        public static string GetDeviceInfo(this Device device)
        {
            if (device == null)
                return "No device information available.";

            return $"Device Name: {device.DeviceName}, Operating System: {device.OperatingSystem}";
        }
    }


}

