using ErrorHandling.Classes;
using System;
using System.Reflection.Metadata;

AppDomain currentAppDomain = AppDomain.CurrentDomain;
currentAppDomain.UnhandledException += ExceptionHandler.HandleException;

Console.Write("Enter first number: ");
int number1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter second number: ");
int number2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter operation: ");
string operation = Console.ReadLine() ?? "";

try
{
    var calculator = new ExceptionHandler();
    int result = calculator.Calculate(number1, number2, operation);
    ExceptionHandler.DisplayResult(result);
}
catch (ArgumentNullException ex) when (ex.ParamName == "operation")
{
    Console.WriteLine("No Operation! It's null!!");
    Console.WriteLine(ex.ToString());
}
catch (ArgumentNullException ex)
{
    Console.WriteLine("An argumment was null!!");
    Console.WriteLine(ex.ToString());
}
//catch (ArgumentOutOfRangeException ex)
//{
//    Console.WriteLine("Caught ArgumentOutOfRangeException:");
//    Console.WriteLine(ex.Message);

//    if (ex.Data.Contains("supplied_operation"))
//    {
//        Console.WriteLine($"Unsupported operation was: {ex.Data["supplied_operation"]}");
//    }
//}
catch (CalculationOperationNotSupportedException ex)
{
    Console.WriteLine("CalculationOperationNotSupportedException Caught" + ex.Operation);
    Console.WriteLine(ex.ToString());
}
catch(CalculationException ex)
{
    Console.WriteLine("CalculationException Caught");
    Console.WriteLine(ex.ToString());
}
catch (Exception ex)
{
    Console.WriteLine("The Generic Error !!!");
    Console.WriteLine(ex.ToString());
}
finally
{
    Console.WriteLine("Finally");
}

Console.WriteLine("Press Enter to exit.");
Console.ReadLine();


