using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookPublishingFacade
    {
        private CoverDesigner _coverDesigner = new();
        private Editor _editor = new();
        private Printer _printer = new();

        public void PublishBook()
        {
            _coverDesigner.DesignCover();
            _editor.EditContent();
            _printer.PrintBook();
        }
    }

}
