using System;

namespace ErrorHandling.Classes
{
    public class ExceptionHandler
    {
        public int Calculate(int a, int b, string operation)
        {
            if(operation is null)
            {
                throw new ArgumentNullException(nameof(operation));
            }
            if (operation == "/")
            {
                try
                {
                    return Divide(a, b);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("logging.....");
                    // throw;
                    //throw new ArithmeticException("An error occured during calculation",
                    //    ex);
                    throw new CalculationException(ex);
                }
            }
            else
            {
                //var ex = new ArgumentOutOfRangeException(nameof(operation), "The operation is not supported.");
                //ex.Data.Add("supplied_operation", operation);  // Add extra info
                //throw ex;
                throw new CalculationOperationNotSupportedException(operation);
            }
        }
        private int Divide(int a, int b) => a / b;

        public static void HandleException(object sender, UnhandledExceptionEventArgs e)
        {
            Console.WriteLine("Sorry, there was a problem and we need to close.");
            Console.WriteLine($"Exception Details: {e.ExceptionObject}");
        }

        public static void DisplayResult(int result)
        {
            Console.WriteLine($"Result is: {result}");
        }
    }

}
