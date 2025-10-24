using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6_arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            #region temel dizi örnekleri

            // değişken türü [] diziadı=new değişken türü [eleman sayısı ]
            //diziler sıfırdan başlar..

            //string[] colors = new string[5];
            //colors[0] = "kırmızı";
            //colors[1] = "beyaz";
            //colors[2] = "siyah";
            //colors[3] = "sarı";
            //colors[4] = "mavi";
            //Console.WriteLine(colors[3]);

            //string[] cities = new string[3];
            //cities[0] = "milono";
            //cities[1] = "venedik";
            //cities[2] = "roma";

            //Console.WriteLine(cities[0]);


            //int[] number = new int[10];

            //number[0] = 78;
            //number[5] = 44;
            //number[3] = 32;
            //number[9] = 91;
            //number[7] = 7;
            //number[4] = 3;

            //Console.WriteLine(number[1]);

            //string[] cities = { "roma", "paris", "olisi", "prag", "bukreş" };

            //Console.WriteLine(cities[3]);


            #endregion

            #region dizideki tüm elemanları listeleme

            //string[] colors = { "sarı", "mavi", "yeşil", "kırmızı", "beyaz", "pembe" };

            //for(int i=0;i<colors.Length;i++)
            //{
            //    Console.WriteLine(colors[i]);

            //}

            //int[] number = { 21, 15, 156, 54, 79, 256, 458, 579, 642, 765, 1549, 2254 };

            //for(int i=0; i < number.Length; i++)
            //{
            //    if (number[i]%3==0)
            //    {
            //        Console.WriteLine(number[i]);
            //    }
            //}
            //char[] smybol = { '4', '*', '₺', '#', '$', '½' };

            //for(int i=0; i < smybol.Length; i++)
            //{
            //    Console.WriteLine(smybol[i]);
            //}


            //int[] myArray = { 54, 47, 94, 877, 544, 1458, 21, 34, 105 };

            //int maxNumber = myArray[0];

            //for(int i=0;i< myArray.Length; i++)
            //{
            //    if (myArray[i] > maxNumber)
            //    {
            //        maxNumber = myArray[i];
            //    }

            //}
            //Console.WriteLine(maxNumber);


            //string[] names = { "ali", "veli", "ayşe", "ahme", "meheme" };
            //Console.WriteLine(names.Length);

            //int[] numbers = { 5, 12, 13, 28, 35, 484, 310, 14, 74, 52, 69 };
            //Array.Sort(numbers);
            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            //int[] numbers = { 5, 12, 13, 28, 35, 484, 310, 14, 74, 52, 69 };
            //Array.Reverse(numbers);tersten sıralama yapar..

            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    Console.WriteLine(numbers[i]);

            //}







            #endregion

            #region dizi metotları

            //int[] numbers = { 5, 12, 13, 28, 35, 484, 310, 14, 74, 52, 69 };

            //Console.WriteLine("en büyük eleman:" + numbers.Max() + 
            //    " en küçük eleman: " + numbers.Min());

            //string[] names = { "maze", "rotoooo", "gulooo", "apee", "hikoo" };
            //int index = Array.IndexOf(names, "maze");
            //Console.WriteLine(index);

            #endregion


            #region kullanıcıdan veri girme
            //string[] cities = new string[5];
            //for(int i = 0; i < cities.Length; i++)
            //{
            //    Console.Write($"lütfen {i + 1}.şehri giriniz: ");
            //    cities[i] = Console.ReadLine();

            //}

            //Console.WriteLine();
            //Console.WriteLine("------------------");

            //for(int j=0; j < cities.Length; j++)
            //{
            //    Console.WriteLine(cities[i]);

            //}



            //int[] numbers = { 5, 12, 13, 28, 35, 484, 310, 14, 74, 52, 69 };

            //int totalValue = 0;

            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    totalValue+=numbers[i];
            //}
            //Console.WriteLine(totalValue);

            //int[] numbers = { 5, 12, 13, 27, 35, 484, 311, 14, 74, 52, 69,16,3,7,4 };
            //Console.WriteLine("çift sayılar: ");
            //for(int i=0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine("tek sayılar: ");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 1)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}







            #endregion



            Console.Read();

        }
    }
}
