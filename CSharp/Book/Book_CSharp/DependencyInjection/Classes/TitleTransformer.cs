using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    public class TitleTransformer : ITitleTransformer
    {
        private readonly IBookTransformationContext _context;
        public TitleTransformer(IBookTransformationContext context)
        {
            _context = context;
        }

        public void Transform()
        {
            if (!string.IsNullOrEmpty(_context.Book.Title) && char.IsLower(_context.Book.Title[0]))
            {
                _context.Book.Title = char.ToUpper(_context.Book.Title[0]) + _context.Book.Title[1..];
                Console.WriteLine("Capitalized title: " + _context.Book.Title);
                _context.MarkTransformed();
        }
    }
    }

}
