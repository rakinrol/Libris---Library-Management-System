namespace WebApplication1.Models
{
    public class Şikayet
    {
        public int SIKAYET_NUMARASI { get; set; }
        public string SIKAYET_BILDIRIM_SEKLI{ get; set; } = string.Empty;
        public int MUSTERI_ID { get; set; }
        public string SIKAYET_TANIMI { get; set; } = string.Empty;
        public string URUN_ADI { get; set; } = string.Empty;
        public string INCELEME_SONUC_KOKNEDEN { get; set; } = string.Empty;
        public string SIKAYET_SONUC { get; set; } = string.Empty;
       
    }
}

