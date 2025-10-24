using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ders2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;//karakter tanımlamak için kullanılan kod.
            #region Double değişkeni

            //double number = 9.25; // nokta ile ayrılanlar çıktı ekranında virgülle ayrılır
            //Console.WriteLine(number);

            // basic barkot program tasarım

            //Console.WriteLine("***** İkizler Manavı Fiyat Listesi *****");
            //Console.WriteLine();

            //double applePrice=9.75,orangePrice=12.45,bananaPrice=56.4,tomatoPrice=25,strawberryPrice=98.74,onionPrice=13.25,patatoPrice=9.98;

            //Console.WriteLine("---Elma: " + applePrice + " ₺");
            //Console.WriteLine("---Portakal: " +orangePrice + " ₺");
            //Console.WriteLine("---Muz: " + bananaPrice + " ₺");
            //Console.WriteLine("---Domates: " + tomatoPrice + " ₺");
            //Console.WriteLine("---Çilek: " + strawberryPrice + " ₺");
            //Console.WriteLine("---Soğan: " + onionPrice + " ₺");
            //Console.WriteLine("---Patates: " + patatoPrice + " ₺");

            //double appleGram = 1.450;
            //double orangeGram = 3.240;
            //double bananaGram = 2.360;
            //double tomatoGram = 4.748;
            //double strawberryGram = 0.864;
            //double onionGram = 2.890;
            //double patatoGram = 3.128;
            //Console.WriteLine();

            //Console.WriteLine("------------------------------");
            //Console.WriteLine();
            //double appleTotalPrice = applePrice * appleGram;
            //double orangeTotalPrice = orangePrice * orangeGram;
            //double bananaTotalPrice = bananaPrice * bananaGram;
            //double tomatoTotalPrice = tomatoPrice * tomatoGram;
            //double strawberryTotalPrice = strawberryPrice * strawberryGram;
            //double onionTotalPrice = onionPrice * onionGram;
            //double patatoTotalPrice = patatoPrice * patatoGram;
            //Console.WriteLine("Elma: "+ applePrice +" ₺ " + "Kilogram: "+appleGram+ " Kg "+ "Tutar: " +appleTotalPrice +" ₺" );
            //Console.WriteLine("Portakal: "+ orangePrice +" ₺ " + "Kilogram: "+orangeGram+ " Kg "+ "Tutar: " +orangeTotalPrice +" ₺" );
            //Console.WriteLine("Muz: "+ bananaPrice +" ₺ " + "Kilogram: "+bananaGram+ " Kg "+ "Tutar: " +bananaTotalPrice +" ₺" );
            //Console.WriteLine("Domates: "+ tomatoPrice +" ₺ " + "Kilogram: "+tomatoGram+ " Kg "+ "Tutar: " +tomatoTotalPrice +" ₺" );
            //Console.WriteLine("Çilek: "+ strawberryPrice +" ₺ " + "Kilogram: "+strawberryGram+ " Kg "+ "Tutar: " +strawberryTotalPrice +" ₺" );
            //Console.WriteLine("Soğan: "+ onionPrice+" ₺ " + "Kilogram: "+onionGram+ " Kg "+ "Tutar: " +onionTotalPrice +" ₺" );
            //Console.WriteLine("Patates: "+ patatoPrice +" ₺ " + "Kilogram: "+patatoGram+ " Kg "+ "Tutar: " +patatoTotalPrice +" ₺" );
            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + bananaTotalPrice + tomatoTotalPrice + strawberryTotalPrice + onionTotalPrice + patatoTotalPrice;
            //Console.WriteLine("------------------------------");
            //Console.WriteLine("Toplam Ödenecek Tutar: " + shoppingTotalPrice + " ₺");






            #endregion

            #region Char Değişkebi
            // katakterleri şifrelemek için veya tek tek ele almak için kullanılır "" değil '' tek tırnakla giriş yapılır.

            // char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden Veri Atama string değişkeni

            //Console.WriteLine("**** Fly Hava Yolları ****");
            //Console.WriteLine();
            //Console.WriteLine("Lütfen Uçuş kartınızı oluşturmak için bilgileri girip enter tuşuna basınız...! ");
            //Console.WriteLine();
            //string passengerName, passengerSurname, passengerİdentityKey, passengerAge, passengerDistrict, passengerCity;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("Yolcu Yaşı: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Yolcu T.C No: ");
            //passengerİdentityKey = Console.ReadLine();

            //Console.Write("İlçesi:");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("İli: ");
            //passengerCity = Console.ReadLine();

            //Console.WriteLine("------------------");
            //Console.WriteLine("Yolcu Tc No: " + passengerİdentityKey);

            //Console.WriteLine("Yolcu Adı Soyadı: " + passengerName + " " + passengerSurname + " Yaşı: " + passengerAge);
            //Console.WriteLine("Yolcu İl/İlçe: " + passengerDistrict + "/" + passengerCity);




            #endregion

            #region Klavyeden veri atama tam sayılar dönüşüm

            //int shoesPrice, computerPrice, chairPrice, tvPrice;
            //shoesPrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 17500;

            //Console.WriteLine("E ticater Sayfamıza hoşgeldiniz");
            //Console.WriteLine();

            //int shoesCount, computerCount, chairCount, tvCount;
            //Console.Write("Lütfen aldığınız ayakkabı adetini giriniz: ");
            //shoesCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen aldığınız bilgisayar adetini giriniz: ");
            //computerCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen aldığınız sandalye adetini giriniz: ");
            //chairCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen aldığınız televizyon adetini giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shoesCount * shoesPrice + computerCount * computerPrice + chairCount * chairPrice +
            //    tvCount * tvPrice;
            //Console.WriteLine();
            //Console.WriteLine("-------------------------");
            //Console.WriteLine("toplam ödeme tutarı: " + totalPrice + "₺");



            #endregion

            #region Klavyeden ondalıklı veri girme ve dönüşüm

            //double exam1, exam2, exam3, result;

            //Console.Write("lütfen 1. sınav sonucunu giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());
            //Console.Write("lütfen 2. sınav sonucunu giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());
            //Console.Write("lütfen 3. sınav sonucunu giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine();
            //Console.WriteLine("sonucunuz: " + result);

            #endregion

            #region klavyeden karakter girme

            //char gender;

            //Console.Write("lütfen cinsiyet seçiniz: ");
            //gender = char.Parse(Console.ReadLine());

            //Console.WriteLine();
            //Console.WriteLine("girdiğiniz cinsiyet: " + gender);



            #endregion

            Console.Read();

        }
    }
}
