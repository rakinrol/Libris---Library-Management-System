using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Cryptography;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class KitapController : Controller
    {
        private readonly string connectionString;
        public KitapController(IConfiguration Configuration)
        {
            connectionString = Configuration.GetConnectionString("OracleDb");
        }
        public IActionResult Index()
        {
            List<Kitaplar> KitapListesi = new List<Kitaplar>();
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT ISBN, BARKOD, KITAP_ADI, YAZARI, YAYINEVI, SAYFA_SAYISI, TUR, DIL FROM KUTUPHANE.KRT_KITAP";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Kitaplar k = new Kitaplar();

                            k.ISBN = reader["ISBN"] != DBNull.Value ? reader["ISBN"].ToString() : "";
                            k.BARKOD = reader["BARKOD"] != DBNull.Value ? reader["BARKOD"].ToString() : "";
                            k.KITAP_ADI = reader["KITAP_ADI"] != DBNull.Value ? reader["KITAP_ADI"].ToString() : "";
                            k.YAZARI = reader["YAZARI"] != DBNull.Value ? reader["YAZARI"].ToString() : "";
                            k.YAYINEVI = reader["YAYINEVI"] != DBNull.Value ? reader["YAYINEVI"].ToString() : "";
                            k.SAYFA_SAYISI = reader["SAYFA_SAYISI"] != DBNull.Value ? Convert.ToInt32(reader["SAYFA_SAYISI"]) : 0;
                            k.TUR = reader["TUR"] != DBNull.Value ? reader["TUR"].ToString() : "";
                            k.DIL = reader["DIL"] != DBNull.Value ? reader["DIL"].ToString() : "";
                            KitapListesi.Add(k);                           
                        }
                    }
                }
            }
            return View(KitapListesi);
        }
        public IActionResult Ekle()
        {
            return View();
        }
    }
    
} 