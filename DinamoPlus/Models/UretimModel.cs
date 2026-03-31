namespace DinamoPlus.Models
{
    public class Kayit
    {
        public int KayitNo { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        public string Statu { get; set; }
        public string DurusNedeni { get; set; }

        public string ToplamSure => (Bitis - Baslangic).ToString(@"hh\:mm");
    }

    public class StandartDurus
    {
        public TimeSpan Baslangic { get; set; }
        public TimeSpan Bitis { get; set; }
        public string Neden { get; set; }
    }
}
