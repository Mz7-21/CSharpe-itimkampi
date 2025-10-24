using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ders3
{
    class Program
    {
        static void Main(string[] args)
        {
            #region IF_Else
            // string password;
            // Console.Write("lütfen paraloyı giriniz: ");

            //password = Console.ReadLine();

            // if (password=="abcd")
            // {

            //     Console.WriteLine("Parola Doğru");
            //         }
            // else
            // {
            //     Console.WriteLine("bilemedin Şafak");

            // }
            //string country, city;
            //Console.Write("lütfen başkent giriniz: ");
            //city = Console.ReadLine();

            //Console.Write("lütfen ülke giriniz: ");
            //country= Console.ReadLine();

            //if (country=="türkiye" & city=="ankara") // '==' eşittir anlamı if te , '&' ve anlamı,'|'veya anlamı, '!=' eğer eşitse anlamı
            //{ 
            //    Console.WriteLine("doğru bilgi");

            //}
            //else
            //{
            //    Console.WriteLine("hatalı!");

            //}

            //int number;
            //Console.Write("lütfen sayı giriniz; ");
            //number = int.Parse(Console.ReadLine());
            //if (number==5)
            //{
            //    Console.WriteLine("doğru");

            //}
            //else
            //{
            //    Console.WriteLine("yanlış");
            //}


            //string city;

            //Console.Write("lütfen şehir giriniz: ");
            //city = Console.ReadLine();
            //if (city=="diyarbakır" | city=="batman" | city=="mardin")
            //{

            //    Console.WriteLine("şehirler doğru");

            //}
            //else
            //{
            //    Console.WriteLine("şehirler hatalı");
            //}

            //string userName;
            //Console.Write("kullanıcı adı gir: ");
            //userName = Console.ReadLine();
            //if(userName!="admin")
            //{
            //    Console.WriteLine("hatalı");
            //}
            //else
            //{
            //    Console.WriteLine("doğru");
            //}

            //    int exam1, exam2, exam3, avarage;
            //    string result=" ";

            //    Console.Write("Sınav1: ");
            //    exam1 = int.Parse(Console.ReadLine());

            //    Console.Write("Sınav2: ");
            //    exam2 = int.Parse(Console.ReadLine());
            //    Console.Write("Sınav3: ");
            //    exam3 = int.Parse(Console.ReadLine());

            //    avarage = (exam1 + exam2 + exam3) / 3;

            //    Console.WriteLine("Ortalamanız: " + avarage);


            //if (avarage>0 & avarage<=50)
            //    {
            //        result = "Vasat Altı";
            //        Console.WriteLine(result);
            //    }
            //    if (avarage > 50 & avarage <= 70)
            //    {
            //        result = "Vasat ";
            //        Console.WriteLine(result);

            //    }
            //    if (avarage >70 & avarage <= 84)
            //    {
            //        result = "Vasat üstü";
            //        Console.WriteLine(result);
            //    }
            //    if (avarage > 84 & avarage <= 100)
            //    {
            //        result = "İYİ";
            //        Console.WriteLine(result);
            //    }



            #endregion

            #region Mod alma

            //int number, result;

            //number = 26;

            //result = number % 5;//mod işlemi kalanı verir

            //Console.WriteLine(result);



            //int number1, number2 ,result;

            //Console.Write("sayı1 giriniz: ");
            //number1 = int.Parse(Console.ReadLine());
            //Console.Write("sayı2 giriniz: ");
            //number2 = int.Parse(Console.ReadLine());

            //result = number1 % number2;

            //Console.WriteLine("sayıların bölümünden kalan : "+result);

            Console.Write("sayı giriniz: ");
            //int number = int.Parse(Console.ReadLine());

            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("sayı çifttir");
            //}
            //else
            //{
            //    Console.WriteLine("sayı tektir");
            //}

            //char team;

            //Console.Write("lütfen takım sembolünü giriniz: ");
            //team = char.Parse(Console.ReadLine());
            //if(team=='f' |team=='F')

            //{
            //    Console.WriteLine("Takımınız FENERBAHÇE");

            //}
            //if (team == 'B' | team == 'b')

            //{
            //    Console.WriteLine("Takımınız Beşiktaş");

            //}
            //if (team == 'g' | team == 'G')

            //{
            //    Console.WriteLine("Takımınız galatasaray");

            //}

            #endregion

            #region Örnek proje



            //Console.WriteLine("****** Yemek Menüleri ******");
            //Console.WriteLine();
            //Console.WriteLine("1- Çorbalar");
            //Console.WriteLine("2- Ana Yemekler");
            //Console.WriteLine("3- Salatalar");
            //Console.WriteLine("4- Tatlılar");
            //Console.WriteLine("5- İçecekler");
            //Console.WriteLine();
            //Console.WriteLine("****** Yemek Menüleri ******");
            //Console.WriteLine();



            //Console.Write("detaylar için kategori seçiniz: ");
            //string main=Console.ReadLine();
            //string main2;
            //if (main == "1")
            //{

            //    Console.WriteLine("****** Çorbalar ******");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Mercimek Çorbası");
            //    Console.WriteLine("2-Ezogeli Çorbası");
            //    Console.WriteLine("3-Paça Çorbası");
            //    Console.WriteLine();
            //    Console.WriteLine("****** Çorbalar ******");
            //    Console.WriteLine();
            //    Console.Write("Ana menüye dönmek için 0 tuşlayınız");
            //    main2 = Console.ReadLine();
            //    if (main2 == "0")
            //    {
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();
            //        Console.WriteLine("1- Çorbalar");
            //        Console.WriteLine("2- Ana Yemekler");
            //        Console.WriteLine("3- Salatalar");
            //        Console.WriteLine("4- Tatlılar");
            //        Console.WriteLine("5- İçecekler");
            //        Console.WriteLine();
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();




            //    }
            //    else
            //    {
            //        Console.WriteLine("hata");
            //    }
            //}
            //if (main == "2")
            //{

            //    Console.WriteLine("****** Ana Yemekler ******");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Adana Kebab");
            //    Console.WriteLine("2-Lahmacun");
            //    Console.WriteLine("3-Kuşbaşı");
            //    Console.WriteLine();
            //    Console.WriteLine("****** Ana Yemekler ******");
            //    Console.WriteLine();
            //    Console.Write("Ana menüye dönmek için 0 tuşlayınız");
            //    main2 = Console.ReadLine();
            //    if (main2 == "0")
            //    {
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();
            //        Console.WriteLine("1- Çorbalar");
            //        Console.WriteLine("2- Ana Yemekler");
            //        Console.WriteLine("3- Salatalar");
            //        Console.WriteLine("4- Tatlılar");
            //        Console.WriteLine("5- İçecekler");
            //        Console.WriteLine();
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();




            //    }
            //    else
            //    {
            //        Console.WriteLine("hata");
            //    }
            //}
            //if (main == "3")
            //{

            //    Console.WriteLine("****** Salatalar ******");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Mevsim salatası");
            //    Console.WriteLine("2-Çoban salata");

            //    Console.WriteLine();
            //    Console.WriteLine("****** Salatalar ******");
            //    Console.WriteLine();
            //    Console.Write("Ana menüye dönmek için 0 tuşlayınız");
            //    main2 = Console.ReadLine();
            //    if (main2 == "0")
            //    {
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();
            //        Console.WriteLine("1- Çorbalar");
            //        Console.WriteLine("2- Ana Yemekler");
            //        Console.WriteLine("3- Salatalar");
            //        Console.WriteLine("4- Tatlılar");
            //        Console.WriteLine("5- İçecekler");
            //        Console.WriteLine();
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();




            //    }
            //    else
            //    {
            //        Console.WriteLine("hata");
            //    }
            //}
            //if (main == "4")
            //{

            //    Console.WriteLine("****** Tatlılar ******");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Sütlaç");
            //    Console.WriteLine("2-kazandibi");
            //    Console.WriteLine("3-Magnolia");
            //    Console.WriteLine();
            //    Console.WriteLine("****** tatlılar ******");
            //    Console.WriteLine();
            //    Console.Write("Ana menüye dönmek için 0 tuşlayınız");
            //    main2 = Console.ReadLine();
            //    if (main2 == "0")
            //    {
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();
            //        Console.WriteLine("1- Çorbalar");
            //        Console.WriteLine("2- Ana Yemekler");
            //        Console.WriteLine("3- Salatalar");
            //        Console.WriteLine("4- Tatlılar");
            //        Console.WriteLine("5- İçecekler");
            //        Console.WriteLine();
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();




            //    }
            //    else
            //    {
            //        Console.WriteLine("hata");
            //    }
            //}
            //if (main == "5")
            //{

            //    Console.WriteLine("****** İçecekler ******");
            //    Console.WriteLine();
            //    Console.WriteLine("1-kola");
            //    Console.WriteLine("2-Ayran");
            //    Console.WriteLine("3-Su");
            //    Console.WriteLine();
            //    Console.WriteLine("****** İçecekler ******");
            //    Console.WriteLine();
            //    Console.Write("Ana menüye dönmek için 0 tuşlayınız");
            //    main2 = Console.ReadLine();
            //    if (main2 == "0")
            //    {
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();
            //        Console.WriteLine("1- Çorbalar");
            //        Console.WriteLine("2- Ana Yemekler");
            //        Console.WriteLine("3- Salatalar");
            //        Console.WriteLine("4- Tatlılar");
            //        Console.WriteLine("5- İçecekler");
            //        Console.WriteLine();
            //        Console.WriteLine("****** Yemek Menüleri ******");
            //        Console.WriteLine();




            //    }
            //    else
            //    {
            //        Console.WriteLine("hata");
            //    }
            //}







            #endregion

            #region swict case

            //Console.Write("ayı giriniz: ");
            //int mountNumber = int.Parse(Console.ReadLine());

            //switch (mountNumber)
            //{
            //    case 1: Console.WriteLine("Ocak Ayı"); break;
            //    case 2: Console.WriteLine("şubat Ayı"); break;
            //    case 3: Console.WriteLine("mart Ayı"); break;
            //    case 4: Console.WriteLine("nisan Ayı"); break;
            //    case 5: Console.WriteLine("mayıs Ayı"); break;
            //    case 6: Console.WriteLine("haziran Ayı"); break;
            //    case 7: Console.WriteLine("temmuz Ayı"); break;
            //    case 8: Console.WriteLine("ağustos Ayı"); break;
            //    case 9: Console.WriteLine("eylül Ayı"); break;
            //    case 10: Console.WriteLine("ekim Ayı"); break;
            //    case 11: Console.WriteLine("kasım Ayı"); break;
            //    case 12: Console.WriteLine("aralık Ayı"); break;
            //    default: Console.WriteLine("hatalı giriş yaptınız");
            //        break;
            //}

            #endregion


            #region örnek proje swict case hesap makinası

            //int number1, number2, result;

            //char smybol;

            //Console.Write("1.sayıyı giriniz: ");
            //number1 = int.Parse(Console.ReadLine());
            //Console.Write("2.sayıyı giriniz: ");
            //number2= int.Parse(Console.ReadLine());
            //Console.Write("işlemi giriniz giriniz: ");
            //smybol = char.Parse(Console.ReadLine());

            //switch (smybol)
            //{
            //    case '+':result = number1 + number2;
            //        Console.WriteLine("toplam: " + result);  break;
            //    case '-':result = number1 - number2;
            //        Console.WriteLine("fark: " + result); break;
            //    case '*':result = number1* number2;
            //        Console.WriteLine("çarpım: " + result); break;
            //    case '/':result = number1 / number2;
            //        Console.WriteLine("bölüm: " + result); break;

            //    default:
            //        break;
            //}

            #endregion
            Console.Read();
        }
    }
}
