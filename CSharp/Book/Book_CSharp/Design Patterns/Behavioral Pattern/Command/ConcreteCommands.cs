using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Concrete Commands
    public class OpenCommand : ICommand
    {
        private BookCommand _book;
        public OpenCommand(BookCommand book) => _book = book;
        public void Execute() => _book.Open();
    }

    public class CloseCommand : ICommand
    {
        private BookCommand _book;
        public CloseCommand(BookCommand book) => _book = book;
        public void Execute() => _book.Close();
    }

    public class ReadCommand : ICommand
    {
        private BookCommand _book;
        public ReadCommand(BookCommand book) => _book = book;
        public void Execute() => _book.Read();
    }
}
