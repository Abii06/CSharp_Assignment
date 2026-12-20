using System;
using System.Collections.Generic;
using System.Text;

    public static class IntExtensions
    {
        extension(int n)
        {
            public bool IsPositivenum => n > 0;

            public bool IsEven()
            {
                return n % 2 == 0;
            }

            public int Square()
            {
                return n * n;
            }
        }

        extension(int)
        {
            public static int Random10()
            {
                return Random.Shared.Next(1, 11);
            }
        }
    }

