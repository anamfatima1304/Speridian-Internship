using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHandling.Classes
{
    public class CalculationException : Exception
    {
        public const string DefaultMessage =
            "An error occurred during  calculation. Ensure that the operator is supported " +
            "and that the values are within the valid range of values for the requested operation.";

        // Default constructor: uses the default message
        public CalculationException()
            : base(DefaultMessage)
        {
        }

        // Constructor with custom message
        public CalculationException(string message)
            : base(message)
        {
        }

        // Constructor with inner exception and default message
        public CalculationException(Exception innerException)
            : base(DefaultMessage, innerException)
        {
        }

        // Constructor with custom message and inner exception
        public CalculationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
