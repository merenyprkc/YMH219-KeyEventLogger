using System.Collections.Generic;
using System.Linq;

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

        // Toplam tuş sayısı (sadece KeyDown olayları sayılır)
        public int ToplamTusSayisi()
        {
            return kayitlar.Count(k => k.Olay == "KeyDown");
        }

        // En sık basılan tuşlar ve basılma sayıları
        public List<KeyValuePair<string, int>> EnSikTuslar(int adet)
        {
            return kayitlar
                .Where(k => k.Olay == "KeyDown")
                .GroupBy(k => k.TusAdi)
                .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                .OrderByDescending(p => p.Value)
                .Take(adet)
                .ToList();
        }
    }
}
