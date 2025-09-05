using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBookWorld
{
    public class Device
    {
            public string DeviceName { get; set; }
            public string OperatingSystem { get; set; }

            public Device(string DeviceName, string operatingSystem)
            {
                this.DeviceName = DeviceName;
                OperatingSystem = operatingSystem;
            }

            public void ShowDeviceInfo()
            {
                Console.WriteLine($"Device: {DeviceName}, OS: {OperatingSystem}");
            }
        }

    }

