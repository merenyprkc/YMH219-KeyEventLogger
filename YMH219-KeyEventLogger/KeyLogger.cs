using System.Collections.Generic;

namespace YMH219_KeyEventLogger
{
    // Kayıt listesini yöneten sınıf
    public class KeyLogger
    {
        private readonly List<KeyLogEntry> kayitlar = new List<KeyLogEntry>();

        public IReadOnlyList<KeyLogEntry> Kayitlar
        {
            get { return kayitlar; }
        }

        // Yeni kaydı listeye ekler ve döndürür
        public KeyLogEntry Ekle(string tusAdi, string olay)
        {
            KeyLogEntry kayit = new KeyLogEntry(tusAdi, olay);
            kayitlar.Add(kayit);
            return kayit;
        }
    }
}
