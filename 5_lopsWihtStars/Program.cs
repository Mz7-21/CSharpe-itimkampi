using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_lopsWihtStars
{
    class Program
    {
        static void Main(string[] args)
        {
            #region alt alta 10 yıldız yapma

            //for(int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine("*");


            //}



            #endregion

            #region yan yana 10 tane yıldız yapma

            //for(int i=1;i<=10;i++)
            //{
            //    Console.Write("*");

            //}

            #endregion

            #region alt alta 10 tane yıldız her satırda 10 tane yıldız olsun

            //for(int i=1;i<=10; i++)
            //{
            // for(int k = 1; k <= 10; k++)
            //    {
            //        Console.Write("*");

            //    }
            //    Console.WriteLine();
            //}



            #endregion

            #region dik üçgen
            //for(int i = 1; i <= 5; i++)
            //{
            //    for(int p=1; p <= i; p++)
            //    {

            //        Console.Write("*");

            //    }
            //    Console.WriteLine();


            //}

            #endregion

            #region ters dikle beraber


            //for(int i = 1; i <= 5; i++)
            //{
            //    for(int k = 1; k <= i; k++)
            //    {
            //        Console.Write("*");

            //    }
            //    Console.WriteLine();
            //}
            //for(int y = 1; y <= 4; y++)
            //{
            //    for(int x=4; x >= y; x--)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region piramit
            //int n = 5;
            //for(int i=1;i<=n; i++)
            //{
            //    for(int j=n-i; j>0; j--)
            //    {
            //        Console.Write(" ");

            //    }
            //    for(int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");

            //    }
            //    Console.WriteLine();
            //}


            #endregion

            #region baklava dilimi
            //int n = 5;

            //for (int i = 1; i <= n; i++)
            //{
            //    for (int y = n - i; y > 0; y--)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int x = 1; x <= 2 * i - 1; x++)
            //    {

            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //for (int z = n-1; z >= 1; z--)
            //{
            //    for (int k = n - z; k > 0; k--)
            //    {
            //        Console.Write(" ");

            //    }
            //    for (int j = 1; j <= 2 * z - 1; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}

        }

        #endregion
        #region kendin pişir baklava

        int n = 5;

        for(int i=1 ; i<=n; i++)
                    {
                    for(int j= n-1; j>0;j--)
                    {
                    Console.Write(" ");
                    for(int x=1; x<2*i-1;x++)
                    {
                    Console.Write("*");
                    }
                    }
                    }


        #endregion

    }
}
}
