namespace WebApplication1.Models
{
    public class Üyeler
    {
        public int UYE_NO { get; set; }
        public string CINSIYET { get; set; } = string.Empty;    
        public string AD { get; set; } = string.Empty;
        public string SOYAD { get; set; } = string.Empty;
        public string TC { get; set; } = string.Empty;
        public DateTime DOGUM_TARIHI { get; set; }
        public string DOGUM_YERI { get; set; } = string.Empty;
        public string MESLEK {  get; set; } = string.Empty;
        public string MAIL { get; set;} = string.Empty;
        public string TELEFON { get; set; } = string.Empty;
        public string ADRES { get; set; } = string.Empty;
        public DateTime KAYIT_TARIHI { get; set; }
    }
}
