using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundamentals.Interfaces
{
    public interface IBook
    {
            void DisplayInfo();
            string ConvertToJson();
            void Download();
            public string GetSummary()
            {
                return "This is a generic book summary from the IBook interface.";
            }
    }
}
