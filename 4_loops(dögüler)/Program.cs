using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_loops_dögüler_
{
    class Program
    {
        static void Main(string[] args)
        {
            #region for döngüsü

            //for(x;y;x)
            //x başlangıç
            //y bitiş
            //z artış miktarı


            //for(int i=1; i<=10; i++)
            //{
            //    Console.WriteLine("dayııı");
            //}

            //int count = 0;
            //for(int i=3;i<=50;i+=3)
            //{
            //    Console.WriteLine(i);

            //}
            //Console.Write("yazdırma tekrarını giriniz: ");
            //int finishValues=int.Parse (Console.ReadLine());

            //for(int i=1; i<=finishValues; i++)
            //{
            //    Console.WriteLine("mazlum");

            //}


            #endregion


            #region for döngüsü karar yapılarıyla kullanma

            //for(int i=1;i<=100;i++)
            //{

            //    if(i%5==0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //int totalValues = 0;
            //for(int i=1;i<=10;i++)
            //{
            //    totalValues += i;



            //}
            //Console.WriteLine(totalValues);
            ///int total = 0;

            //for (int i=1; i<=50; i++)

            //{
            //    if(i%7==0)
            //    {
            //        Console.WriteLine(i);

            //            total += i;


            //    }



            //}
            //Console.WriteLine("--------");
            //Console.WriteLine(total);



            //int döngü = 0;

            //for(int i=1;i<=1000;i++)
            //{
            //    if(i%11==0)
            //    {
            //        Console.WriteLine(i);
            //        döngü++;
            //    }

            //}
            //Console.WriteLine("----------");
            //Console.WriteLine("1 ile 1000 arasında 11 tam bölününen sayılarının adedi : " + döngü);



            //int baccount = 1;


            //for(int i=1; i<=24; i++)
            //{
            //    baccount *= 2;
            //    Console.WriteLine(i+".saatin sonunda : "+baccount);


            //}


            #endregion


            #region while döngüsü
            //while(şart)
            //{işlemler}

            //int i = 1;

            //while(i<=10)
            //{
            //    Console.WriteLine(i);
            //    i++;
            //}

            //int i = 1,total=0;

            //while(i<=10)
            //{
            //    total += i;
            //    i++;

            //}
            //Console.WriteLine(total);

            //while(i<=10)
            //{
            //    if(i%3==0)
            //    {
            //        Console.WriteLine(i);
            //    }

            //    i++;
            //}

            #endregion


            #region örnek soru
            // klavyeden girilen 3 basamaklı sayınınn basamakları toplamını veren program 

            //int one, ten, hunder, number;


            //Console.WriteLine("bir sayı giriniz 3 basamaklı: ");
            //number = int.Parse(Console.ReadLine());


            //one = number % 10;
            //ten = (number % 100) / 10;
            //hunder = number / 100;
            //int total = one + ten + hunder;
            //Console.WriteLine("birler basamağı: " + one + " onlar basamağı: " + ten + " yüzler basamağı: " + hunder);
            //Console.WriteLine("Basamakları toplama: " + total);


            #endregion




            Console.Read();
        }
    }
}
