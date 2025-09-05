using DependencyInjection.Interfaces;
using System;

namespace DependencyInjection.Classes
{
    public class WhitespaceTitleTransformer : ITitleTransformer
    {
        private readonly IBookTransformationContext _context;

        public WhitespaceTitleTransformer(IBookTransformationContext context)
        {
            _context = context;
        }

        public void Transform()
        {
            if (!string.IsNullOrWhiteSpace(_context.Book.Title))
            {
                string trimmed = _context.Book.Title.Trim();
                if (trimmed != _context.Book.Title)
                {
                    _context.Book.Title = trimmed;
                    Console.WriteLine($"Trimmed title: {_context.Book.Title}");
                    _context.MarkTransformed();
                }
            }
        }
    }
}
