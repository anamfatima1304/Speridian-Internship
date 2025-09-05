using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    public class BookTransformationContext : IBookTransformationContext
    {
        public Book Book { get; set; }
        private bool _isTransformed = false;
        public bool IsTransformed => _isTransformed;
        public void MarkTransformed() => _isTransformed = true;
    }

}
