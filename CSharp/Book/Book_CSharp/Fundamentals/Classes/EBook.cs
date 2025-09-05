using Fundamentals.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBookWorld
{
    public class EBook : Book , IBook
    {
        public double FileSizeMB { get; set; }
        public Device ReaderDevice { get; set; } // Has-a relationship

        public EBook(string title, string author, int pages, double price, DateTime? publishDate, Genre genre, bool isAvailable, double fileSizeMB, Device device)
            : base(title, author, pages, price, publishDate, genre, isAvailable)
        {
            FileSizeMB = fileSizeMB;
            ReaderDevice = device;
        }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"File Size: {FileSizeMB} MB");
            ReaderDevice.ShowDeviceInfo(); // show device info if not null
        }

        public override void Download()
        {
            Console.WriteLine($"Downloading '{Title}' on {ReaderDevice.DeviceName}...");
        }
    }

}
