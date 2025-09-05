using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events__Delegates_and_Lambdas.Classes
{
    public class Events
    {
        // Event when a page is published
        //public event BookPublishingHandler? PagePublished;
        public event EventHandler<PagePublishedEventArgs>? PagePublished; // Using Event Args

        // Event when the entire book is published -- Custom Delegates
        public event EventHandler? PublishingCompleted;

        public void PublishBook(int totalPages, BookGenre genre)
        {
            for (int i = 0; i < totalPages; i++)
            {
                Thread.Sleep(200); // Simulate delay in publishing a page
                OnPagePublished(i + 1, genre);
            }

            OnPublishingCompleted();
        }

        public virtual void OnPagePublished(int pageNumber, BookGenre genre)
        {
            Console.WriteLine("OnPagepublished Invoked.");
            //PagePublished?.Invoke(pageNumber, genre);
            PagePublished?.Invoke(this, new PagePublishedEventArgs(pageNumber, genre));
        }

        protected virtual void OnPublishingCompleted()
        {
            Console.WriteLine("Invoked after completed publishing.");
            PublishingCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
