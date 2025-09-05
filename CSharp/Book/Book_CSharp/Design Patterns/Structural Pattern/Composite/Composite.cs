using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Composite
    public class Group : IShape
    {
        private List<IShape> _children = new List<IShape>();

        public void Add(IShape shape)
        {
            _children.Add(shape);
        }

        public void Remove(IShape shape)
        {
            _children.Remove(shape);
        }

        public void Draw()
        {
            Console.WriteLine("Drawing a group of shapes:");
            foreach (var shape in _children)
            {
                shape.Draw();
            }
        }
    }
}
