using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicVersion
{
        public static class ClassicIntExtensions
        {
            public static bool IsEven(this int n)
            {
                return n % 2 == 0;
            }

            public static int Square(this int n)
            {
                return n * n;
            }
        }
}
