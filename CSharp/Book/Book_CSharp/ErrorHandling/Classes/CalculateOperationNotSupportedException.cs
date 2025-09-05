using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHandling.Classes
{
    public class CalculationOperationNotSupportedException : CalculationException
    {
        public const string DefaultMessage = "Specified operation was out of the range of valid values.";

        public string? Operation { get; }

        // Default constructor with default message
        public CalculationOperationNotSupportedException()
            : base(DefaultMessage)
        {
        }

        // Constructor with default message and inner exception
        public CalculationOperationNotSupportedException(Exception innerException)
            : base(DefaultMessage, innerException)
        {
        }

        // Constructor with custom message and inner exception
        public CalculationOperationNotSupportedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        // Constructor that sets the Operation property
        public CalculationOperationNotSupportedException(string operation)
            : base(DefaultMessage)
        {
            Operation = operation;
        }

        // Constructor with operation and custom message
        public CalculationOperationNotSupportedException(string operation, string message)
            : base(message)
        {
            Operation = operation;
        }

        // Override Message property to include the unsupported operation if available
        public override string Message
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Operation))
                    return base.Message;

                return $"{base.Message}{Environment.NewLine}Unsupported operation: {Operation}";
            }
        }
    }
}