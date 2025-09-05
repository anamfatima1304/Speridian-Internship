using ObjectOrientedProgramming.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class Textbook : Book, IReadable, IEducational, ITradable
    {
        public string Subject { get; private set; }
        public string EducationalLevel { get; private set; }

        public Textbook(string title, string author, int pages, Price price, DateTime? publishDate, Genre genre, bool isAvailable, string subject, string educationalLevel)
            : base(title, author, pages, price, publishDate, genre, isAvailable)
        {
            Subject = subject;
            EducationalLevel = educationalLevel;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($" Textbook Info:\nTitle: {Title}, Subject: {Subject}, Level: {EducationalLevel}");
        }

        public void ShowSyllabus()
        {
            Console.WriteLine($"Syllabus for {Subject} at {EducationalLevel} level.");
        }

        public void ReadPreview()
        {
            Console.WriteLine($"Reading intro to textbook: {Title}");
        }

        public new void ApplyDiscount(double percentage)
        {
            base.ApplyDiscount(percentage);
        }
    }
}