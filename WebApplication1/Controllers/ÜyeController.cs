using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Cryptography;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ÜyeController : Controller
    {
        private readonly string connectionString;
        public ÜyeController(IConfiguration Configuration)
        {
            connectionString = Configuration.GetConnectionString("OracleDb");
        }
        public IActionResult Index()
        {
            List<Üyeler> ÜyeListesi = new List<Üyeler>();
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT UYE_NO, CINSIYET, AD, SOYAD,TC, DOGUM_TARIHI, DOGUM_YERI, MESLEK, MAIL, TELEFON, ADRES, KAYIT_TARIHI FROM KUTUPHANE.KRT_UYE";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Üyeler u = new Üyeler();

                            u.UYE_NO = Convert.ToInt32(reader["UYE_NO"]);
                            u.CINSIYET = reader.GetString(1);        
                            u.AD = reader.GetString(2);
                            u.SOYAD = reader.GetString(3);
                            u.TC = reader.GetString(4);
                            u.DOGUM_TARIHI = Convert.ToDateTime(reader["DOGUM_TARIHI"]);
                            u.DOGUM_YERI = reader.GetString(6);
                            u.MESLEK = reader.GetString(7);
                            u.MAIL = reader.GetString(8);
                            u.TELEFON = reader.GetString(9);
                            u.ADRES = reader.GetString(10);
                            u.KAYIT_TARIHI = Convert.ToDateTime(reader["KAYIT_TARIHI"]);

                            ÜyeListesi.Add(u);
                        }
                    }
                }
            }
            return View(ÜyeListesi);
        }
        public IActionResult Ekle()
        {
            return View();
        }
       
    }


}
