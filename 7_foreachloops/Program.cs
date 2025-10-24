using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7_foreachloops
{
    class Program
    {
        static void Main(string[] args)
        {
            #region foraech örnekleri

            //foreach (1,2,3,4)
            //1 değişken türü
            //2 değişken adı
            //3 in
            //4 dizi ,liste koleksiyon

            //string[] names = { "baran", "cihan", "zeki", "ganime", "mazlum", "güney" };

            //foreach(string x in names)
            //{
            //    Console.WriteLine(x);

            //}
            //int[] number = { 14, 12, 25, 46, 54, 62, 75, 38, 44, 49, 94, 152, 153 };

            //foreach  (int num in number)
            //{
            //    Console.WriteLine(num);
            //}
            //int[] number = { 14, 12, 25, 46, 54, 62, 75, 38, 44, 49, 94, 152, 153 };

            //foreach (int num in number)
            //{
            //    if (num % 2 == 0)
            //    {
            //        Console.WriteLine(num);
            //    }
            //}

            //List<int> numbers = new List<int> { 1, 2, 3, 4, 8, 10, 11 };


            //foreach (int i in numbers)

            //{
            //    Console.WriteLine(i);
            //}
            //int[] number = { 14, 12, 25, 46, 54, 62, 75, 38, 44, 49, 94, 152, 153 };
            //int total = 0;
            //   foreach (int i in number)
            //{
            //    total += i;
            //}
            //Console.WriteLine(total);

            //string word = "merhaba";
            //foreach (char i in word)
            //{
            //    Console.WriteLine(i);
            //}










            #endregion


            #region örnek proje tasarım
            //Console.WriteLine("****** C# Dersleri Sınav Notları  Hesaplama ******");
            //Console.WriteLine();    
            //Console.WriteLine();    
            //Console.WriteLine();    
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------");
            //Console.Write("Lütfen Sınıfınızdaki Öğrenci Sayısını Giriniz: ");
            //int studentCount = int.Parse(Console.ReadLine());
            //Console.WriteLine("-----------------------------------------------");
            //Console.Write("Lütfen Sınav Sayısını Giriniz: ");
            //int examCount = int.Parse(Console.ReadLine());
            //Console.WriteLine("-----------------------------------------------");
            //Console.Write("Lütfen Dersi Geçme Notunu Giriniz: ");
            //int passPonit = int.Parse(Console.ReadLine());
            //Console.WriteLine("-----------------------------------------------");







            //string[] studentName = new string[studentCount];
            //double[] studentExamValue = new double[studentCount];
            
            //for(int i=0;i<studentCount;i++)
            //{
            //    Console.Write($"{i + 1}. öğrencinin adını giriniz: ");
            //    studentName[i] = Console.ReadLine();

            //    double examAvg = 0;
            //    for (int j = 0; j < examCount; j++) 
            //    {
            //        Console.WriteLine("----------------------------");
            //        Console.Write($"{studentName[i]} isimli öğrencinin {j+1}.sınav notu: ");
            //        double value = double.Parse(Console.ReadLine());

            //        examAvg += value;
            //    }
            //    studentExamValue[i] = examAvg / examCount;
            //}
        
            
            //for(int k = 0; k < studentCount; k++)
            //{
            //    Console.WriteLine("----------------------------");
            //    Console.WriteLine($"{studentName[k]} adlı öğrencinin sınav ortalaması:{studentExamValue[k]}");

            //    if (studentExamValue[k] >= passPonit)
            //    {
            //        Console.WriteLine($"{studentName[k]} adlı öğrenci dersi geçti.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{studentName[k]} adlı öğrenci dersten kaldı.");
            //    }

            //}
            











            #endregion




            Console.Read();
        }
    }
}
