using Castle.DynamicProxy;
using System;

namespace DependencyInjection.Interceptors
{
    public class LoggingInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            Console.WriteLine($"[Before] Calling method {invocation.Method.Name}");
            invocation.Proceed(); // Call the actual method
            Console.WriteLine($"[After] Finished method {invocation.Method.Name}");
        }
    }
}
