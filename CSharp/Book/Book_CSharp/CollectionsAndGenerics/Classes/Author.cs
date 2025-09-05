using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    // Immutable Author (for flyweight use -- HashMap)
    public class Author
    {
        public string Name { get; }

        public Author(string name)
        {
            Name = name.ToUpper(); 
        }

        public override bool Equals(object obj) => obj is Author a && a.Name == Name;
        public override int GetHashCode() => Name.GetHashCode();
        public override string ToString() => Name;
    }
}
