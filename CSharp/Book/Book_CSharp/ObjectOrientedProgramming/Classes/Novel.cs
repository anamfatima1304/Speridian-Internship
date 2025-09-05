using ObjectOrientedProgramming.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    internal class Novel : Book, IReadable, ICharacterDriven, ITradable
    {
        public string Protagonist { get; private set; }
        public string NarrativeStyle { get; private set; } // e.g., First-person, Third-person

        public Novel(string title, string author, int pages, Price price, DateTime? publishDate, Genre genre, bool isAvailable, string protagonist, string narrativeStyle)
            : base(title, author, pages, price, publishDate, genre, isAvailable)
        {
            Protagonist = protagonist;
            NarrativeStyle = narrativeStyle;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Novel Info:\nProtagonist: {Protagonist}, Narrative Style: {NarrativeStyle}");
        }

        public override void Download()
        {
            Console.WriteLine($"'{Title}' is a physical novel. Download not available.");
        }

        public void DescribeProtagonist()
        {
            Console.WriteLine($"{Protagonist} is the central figure in {Title}");
        }

        public void ReadPreview()
        {
            Console.WriteLine($"Opening chapter of {Title}...");
        }
    }
}
