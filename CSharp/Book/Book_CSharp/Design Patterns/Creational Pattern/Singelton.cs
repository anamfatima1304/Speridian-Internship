using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class Singleton
    {
        private static Singleton _instance;

        // Private constructor to prevent instantiation
        private Singleton()
        {
            Console.WriteLine("Singleton Instance Created");
        }

        // Public method to get the instance
        public static Singleton GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Singleton();
            }
            return _instance;
        }

        public void ShowMessage()
        {
            Console.WriteLine("Hello from Singleton!");
        }
    }

}
