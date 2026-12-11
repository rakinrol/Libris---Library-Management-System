using Microsoft.AspNetCore.Mvc;
using System;
using Oracle.ManagedDataAccess.Client; 

namespace WebApplication1.Controllers
{
 public class LoginController : Controller
    {
        private string connectionString = "User Id=KUTUPHANE;Password=****;Data Source=xxx.xxx.xxx.xxx;";
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string email, string sifre)
        {
            bool kullaniciVarMi = false;

            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM KUTUPHANE.KRT_GIRIS WHERE EMAIL = :p_email AND SIFRE = :p_sifre";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {            
                    cmd.Parameters.Add(new OracleParameter("p_email", email));
                    cmd.Parameters.Add(new OracleParameter("p_sifre", sifre));
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count > 0)
                    {
                        kullaniciVarMi = true;
                    }
                }
            }
            if (kullaniciVarMi)
            {              
                return RedirectToAction("Index", "Kitap");
            }
            else
            {  
                ViewBag.HataMesaji = "Geçersiz e-posta veya şifre!";
                return View();
            }
        }
    }
}







