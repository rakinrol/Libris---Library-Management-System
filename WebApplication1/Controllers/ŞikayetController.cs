using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Cryptography;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ŞikayetController : Controller
    {
        private readonly string connectionString;
        public ŞikayetController(IConfiguration Configuration)
        {
            connectionString = Configuration.GetConnectionString("OracleDb");
        }
        public IActionResult Index()
        {
            List<Şikayet> ŞikayetListesi = new List<Şikayet>();
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT SIKAYET_NUMARASI, SIKAYET_BILDIRIM_SEKLI, MUSTERI_ID, SIKAYET_TANIMI, URUN_ADI, INCELEME_SONUC_KOKNEDEN, SIKAYET_SONUC  FROM KUTUPHANE.CRM_SIKAYET_FORM";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Şikayet s = new Şikayet();

                            s.SIKAYET_NUMARASI = reader["SIKAYET_NUMARASI"] != DBNull.Value ? Convert.ToInt32(reader["SIKAYET_NUMARASI"]) : 0;
                            s.SIKAYET_BILDIRIM_SEKLI = reader["SIKAYET_BILDIRIM_SEKLI"] != DBNull.Value ? reader["SIKAYET_BILDIRIM_SEKLI"].ToString() : "";
                            s.MUSTERI_ID = reader["MUSTERI_ID"] != DBNull.Value ? Convert.ToInt32(reader["MUSTERI_ID"]) : 0;
                            s.SIKAYET_TANIMI = reader["SIKAYET_TANIMI"] != DBNull.Value ? reader["SIKAYET_TANIMI"].ToString() : "";
                            s.URUN_ADI = reader["URUN_ADI"] != DBNull.Value ? reader["URUN_ADI"].ToString() : "";
                            s.INCELEME_SONUC_KOKNEDEN = reader["INCELEME_SONUC_KOKNEDEN"] != DBNull.Value ? reader["INCELEME_SONUC_KOKNEDEN"].ToString() : "";
                            s.SIKAYET_SONUC = reader["SIKAYET_SONUC"] != DBNull.Value ? reader["SIKAYET_SONUC"].ToString() : "";
                            ŞikayetListesi.Add(s);
                        }
                    }
                }
            }
            return View(ŞikayetListesi);
        }
        public IActionResult Ekle()
        {
            return View();
        }
    }

}