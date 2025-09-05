using System;

namespace ClassLibrary
{
    public class Calculator
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public static double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero.");
            return (double)a / b;
        }

        public static string AsHex(int a)
        {
            var hex = a.ToString("X");

#if NET8_0
            return $"{hex} from .NET 8";
#elif NET6_0
            return $"{hex} from .NET 6";
#elif NET461
            return $"{hex} from .NET Framework 4.6.1";
#elif NETSTANDARD2_0
            return $"{hex} from .NET Standard 2.0";
#else
#error No TFM specific code has been implemented.
// throw new System.PlatformNotSupportedException()
#endif
        }

        public static bool IsWriteAsHexSupported
        {
            get
            {
#if NET6_0 || NET461 || NETSTANDARD2_0 || NET8_0
                return true;
#else
                return false;
#endif
            }
        }
    }
}

//    < ItemGroup >

//        < Using Remove = "System.Collections.Generic" />

//        < Using Include = "System.Security.Cryptography" />

//    </ ItemGroup >

//< GenerateAssemblyInfo >
//          false
//      </ GenerateAssemblyInfo > // Won't have versions etc..