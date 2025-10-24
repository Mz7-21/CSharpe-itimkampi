using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_Database_Crud
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //crud-Create-read-update-delete


            //Console.WriteLine("***** Menü sipariş işlem paneli *****");
            //Console.WriteLine();


            //Console.WriteLine("-------------------------------");

            #region kategori ekleme c# üzerinde sql'e 
            //   Console.Write("lütfen eklemek istediğiniz kategoriyi giriniz : ");
            //   string categoryName = Console.ReadLine();

            //   SqlConnection connection = new SqlConnection("data source=MAZLUM\\SQLEXPRESS;initial catalog=EğitimKampıDb;" +
            //       "integrated security=true");
            //   connection.Open();
            //   SqlCommand command = new SqlCommand("insert into TBLcategory(category) values (@p1)",connection);
            //command.Parameters.AddWithValue("@p1", categoryName);
            //   command.ExecuteNonQuery();
            //   connection.Close();
            #endregion

            #region ürün ekleme işlemi
            //string productName;
            //decimal productPrise;
            ////bool productStatus;

            //Console.Write("ürün adı: ");
            //productName = Console.ReadLine();
            //Console.Write("ürün fiyatı: ");
            //productPrise=decimal.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("data source=MAZLUM\\SQLEXPRESS;initial catalog=EğitimKampıDb;" +
            //    "integrated security=true");
            //connection.Open();
            //SqlCommand cmd = new SqlCommand("insert into TBLproduct(ProductName,ProductPrise,ProductStatus) values " +
            //    "(@productName,@productPrise,@productStatus)",connection);
            //cmd.Parameters.AddWithValue("@productName", productName);
            //cmd.Parameters.AddWithValue("@productPrise", productPrise);
            //cmd.Parameters.AddWithValue("@productStatus", true);
            //cmd.ExecuteNonQuery();
            //connection.Close();


            #endregion

            #region Ürün listeleme işlemi


            //            SqlConnection connection = new SqlConnection("data source=MAZLUM\\SQLEXPRESS;initial catalog=EğitimKampıDb;" +
            //                "integrated security=true");
            //            connection.Open();

            //            SqlCommand command = new SqlCommand("select * from TBLproduct",connection);
            //            SqlDataAdapter adapter = new SqlDataAdapter(command);
            //            DataTable dt = new DataTable();
            //            adapter.Fill(dt);

            //            foreach (DataRow row in dt.Rows)

            //            {
            //                foreach (var item in row.ItemArray)
            //                {
            //                    Console.Write(item.ToString()+" ");
            //                }
            //Console.WriteLine();
            //            }




            //            connection.Close();
















            #endregion

            #region Ürün silme işlemi
            //Console.Write("silmek istediğiniz satırın numarasını giriniz: ");   
            //int productId=int.Parse(Console.ReadLine());    
            //SqlConnection connection = new SqlConnection("data source=MAZLUM\\SQLEXPRESS;initial catalog=EğitimKampıDb;" +
            //    "integrated security=true");
            //connection.Open(); 
            //SqlCommand command = new SqlCommand("delete from TBLproduct where productId=@productId",connection);
            //command.Parameters.AddWithValue("@productId", productId);
            //command.ExecuteNonQuery();

            //Console.WriteLine("silme işlemi yapıldı!");


            //connection.Close();

            #endregion

            #region ürün güncelleme işlemi



            //Console.WriteLine("güncellenecek ürün ID: ");   
            //int productId=int.Parse(Console.ReadLine());
            //Console.WriteLine("güncellenecek ürün adı: ");
            //string productName =Console.ReadLine(); 
            //Console.WriteLine("güncellenecek ürün fiyatı: ");
            //decimal productPrise = decimal.Parse(Console.ReadLine());


            //SqlConnection connection = new SqlConnection("data source=MAZLUM\\SQLEXPRESS;initial catalog=EğitimKampıDb;" +
            //    "integrated security=true");
            //connection.Open(); 
            //SqlCommand command = new SqlCommand("update TBLproduct set ProductName=@p1,productPrise=@p2 where ProductId=@p3", connection);
            //command .Parameters.AddWithValue("@p1", productName);
            //command .Parameters.AddWithValue("@p2", productPrise);
            //command.Parameters.AddWithValue("@p3", productId);
            //command.ExecuteNonQuery();

            //Console.WriteLine("güncelleme başarılı.:)");

            //connection.Close(); 

            #endregion


        //    Console.WriteLine("işlem başarıyla kaydedildi:)");




        //    Console.Read();
        //}
    }
}
