using ObjectOrientedProgramming;
using ObjectOrientedProgramming.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class EBook : Book, IReadable, IDownloadable, ITradable
    {
        public double FileSizeMB { get; set; }
        public Device ReaderDevice { get; set; } // Has-a relationship

        public EBook(string title, string author, int pages, Price price, DateTime? publishDate, Genre genre, bool isAvailable, double fileSizeMB, Device device)
            : base(title, author, pages, price, publishDate, genre, isAvailable)
        {
            FileSizeMB = fileSizeMB;
            ReaderDevice = device;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"File Size: {FileSizeMB} MB");
            ReaderDevice.ShowDeviceInfo(); // show device info if not null
        }

        public override void Download()
        {
            Console.WriteLine($"Downloading '{Title}' on {ReaderDevice.DeviceName}...");
        }

        public void ReadPreview()
        {
            Console.WriteLine($"Preview of eBook: {Title}");
        }
    }

}
