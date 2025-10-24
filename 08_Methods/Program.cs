using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region void_Metotdalar
            //()
            //geriye döndürmeyen metotlar
            //customer--listele,ekle,sil,güncelle

            //           void customerList()
            //           {
            //               Console.WriteLine("Ali Yıldız");
            //               Console.WriteLine("ayşe yıldırım");
            //               Console.WriteLine("hakan tunç");
            //               Console.WriteLine("feyzi filit");
            //}
            //           customerList();
            //           customerList();
            //           customerList();
            //           customerList();

            //void Sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = 3;
            //    Console.WriteLine(z);
            //}

            //Sum();



            #endregion

            #region geriye değer döndürmeyen parametreli metotlar


            //void writeMethod(string customerName)
            //{
            //    Console.WriteLine(customerName);
            //}
            //writeMethod("Mazlum Yılmaz");



            //void customerCard(string name,string surName)
            //{
            //    Console.WriteLine("Müşteri: " + name + " " + surName);
            //}

            //customerCard("mazlum","yılmaz");
            //customerCard("şevval", "yılmaz");

            #endregion

            #region geriye değer döndürmeyen int parametreli metotlar
            //void Sum(int num1,int num2,int num3)
            // {
            //     int result=num1 + num2 + num3;
            //     Console.WriteLine(result);

            // }

            //Sum(4, 5, 6);
            #endregion

            #region geriye değer döndüren metotlar

            //string CustomerName()
            //{
            //    return "Şevval Yılmaz";
            //        }
            //CustomerName();

            //string StudentCard()
            //{
            //    string name = "ali";
            //    string surName = "bal";
            //    return name + " " + surName;    

            //}
            //Console.WriteLine(StudentCard());

            #endregion

            #region geriye değer döndüren string  parametreli metotlar

            //string CountryCard(string countryName, string capital, string flagColor)
            //{
            //    string cardInfo = "Ülke: " + countryName + "-Başklent: " + capital + "-Bayrak Rengi: " + flagColor;
            //    return cardInfo;
            //}

            //string x, y, z;
            //Console.Write("Ülke adını giriniz: ");
            //x = Console.ReadLine();
            //Console.Write("başkenti giriniz: ");
            //y = Console.ReadLine();
            //Console.Write("bayrak rengini giriniz: ");
            //z = Console.ReadLine();

            //Console.WriteLine(CountryCard(x, y, z));

            //Console.WriteLine(CountryCard("mısır", "kahire", "kırmızı"));
            #endregion

            #region geriye değer döndüren int  parametreli metotlar

            //int Sum(int num1, int num2)
            //{ 
            //int result= num1 + num2;
            //    return result;
            //}

            //Console.WriteLine(Sum(45, 98));
            //Console.WriteLine(Sum(95, 74));
            //Console.WriteLine(Sum(65, 25));
            //Console.WriteLine(Sum(35, 10));
            //Console.WriteLine(Sum(75, 78));

            #endregion

            #region örnek uygulama

            //string ExamResult(string student,int exam1, int exam2,int exam3)
            //{ 
            //int result =(exam1 + exam2+exam3)/3;
            //    if (result > 50)
            //    {
            //        return student + "  isimli öğrenci sınavı geçti " + "ortalama: " + result;

            //    }
            //    else
            //    {
            //        return student + "  isimli öğrenci sınavı geçemedi " + "ortalama: " + result;
            //    }
            //}

            //Console.WriteLine(ExamResult("mazlum", 75, 85, 90));
            //Console.WriteLine(ExamResult("şevval", 15, 35, 90));


            #endregion
            Console.Read();
        }
    }
}
