using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    // Improve caching for BookService using LRU (Least Recently used)
    public class CachedBookService
    {
        private readonly BookService _service;
        private readonly LRUCache<string, Book> _cache;

        public CachedBookService(BookService service, int cacheSize)
        {
            _service = service;
            _cache = new LRUCache<string, Book>(cacheSize, service.GetBookByTitle);
        }

        public Book GetBookByTitle(string title)
        {
            return _cache.Get(title.ToUpper()); // normalize for cache
        }
    }
}
