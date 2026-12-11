namespace WebApplication1.Models
{
    public class Kitaplar
    {
        public string ISBN { get; set; } = string.Empty;
        public string BARKOD { get; set; } = string.Empty;
        public string KITAP_ADI { get; set; } = string.Empty;
        public string YAZARI { get; set; } = string.Empty;
        public string YAYINEVI { get; set; } = string.Empty;
        public int SAYFA_SAYISI {  get; set; }
        public string TUR { get; set; } = string.Empty;
        public string DIL {get; set; } = string.Empty;
    }
}
