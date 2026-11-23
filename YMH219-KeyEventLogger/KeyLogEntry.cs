using System;

namespace YMH219_KeyEventLogger
{
    // Tek bir tuş olayını (tuş adı, olay türü ve zaman) tutan sınıf
    public class KeyLogEntry
    {
        public string TusAdi { get; }
        public string Olay { get; }      // "KeyDown" veya "KeyUp"
        public DateTime Zaman { get; }

        public KeyLogEntry(string tusAdi, string olay)
        {
            TusAdi = tusAdi;
            Olay = olay;
            Zaman = DateTime.Now;
        }

        // Listede gösterilecek metin: 14:05:32.123 | KeyDown | A
        public override string ToString()
        {
            return Zaman.ToString("HH:mm:ss.fff") + " | " + Olay + " | " + TusAdi;
        }
    }
}
