using System.Collections.Generic;

namespace YMH219_KeyEventLogger
{
    // Kayıt listesini ve kaydın açık/kapalı durumunu yöneten sınıf
    public class KeyLogger
    {
        private readonly List<KeyLogEntry> kayitlar = new List<KeyLogEntry>();

        // Kayıt sadece Başlat'tan sonra alınır
        public bool Aktif { get; private set; }

        public IReadOnlyList<KeyLogEntry> Kayitlar
        {
            get { return kayitlar; }
        }

        public void Baslat()
        {
            Aktif = true;
        }

        public void Durdur()
        {
            Aktif = false;
        }

        // Tüm kayıtları siler
        public void Temizle()
        {
            kayitlar.Clear();
        }

        // Yeni kaydı listeye ekler; kayıt kapalıysa null döndürür
        public KeyLogEntry Ekle(string tusAdi, string olay)
        {
            if (!Aktif)
            {
                return null;
            }

            KeyLogEntry kayit = new KeyLogEntry(tusAdi, olay);
            kayitlar.Add(kayit);
            return kayit;
        }
    }
}
