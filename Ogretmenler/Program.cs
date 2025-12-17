using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
namespace Ogretmenler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connStr = "Server=localhost;Database=ogretmenler;Uid=root;Pwd=";
            string kartUID = "";

            int kisiId = -1;


            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT id FROM kayit WHERE kart_uid=@uid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", kartUID);

                var result = cmd.ExecuteScalar();
                if (result != null)
                    kisiId = Convert.ToInt32(result);
            }

            if (kisiId == -1)
            {
                Console.WriteLine("Tanımsız kart!");
                return;
            }


            string sonIslem = "CIKIS";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT islem FROM giris_cikis 
                     WHERE kisi_id=@id 
                     ORDER BY tarih DESC LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", kisiId);

                var result = cmd.ExecuteScalar();
                if (result != null)
                    sonIslem = result.ToString();
            }
            string yeniIslem = (sonIslem == "GIRIS") ? "CIKIS" : "GIRIS";



            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"INSERT INTO giris_cikis 
                     (kisi_id, islem, tarih) 
                     VALUES (@id, @islem, NOW())";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", kisiId);
                cmd.Parameters.AddWithValue("@islem", yeniIslem);

                cmd.ExecuteNonQuery();
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    Console.WriteLine("MySQL bağlantısı başarılı");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("MySQL bağlantı hatası: " + ex.Message);
            }

             
            Console.WriteLine(yeniIslem == "GIRIS"
                ? "Giriş yapıldı"
                : "Çıkış yapıldı");

        }
    }
}
