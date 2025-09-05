using DependencyInjection.Interfaces;

namespace DependencyInjection.Classes
{
    public class NullTitleTransformer : ITitleTransformer
    {
        private readonly IBookTransformationContext _context;

        public NullTitleTransformer(IBookTransformationContext context)
        {
            _context = context;
        }

        public void Transform()
        {
            // Do nothing, but keep the pipeline intact
            Console.WriteLine("NullTitleTransformer: no transformation applied.");
        }
    }
}
