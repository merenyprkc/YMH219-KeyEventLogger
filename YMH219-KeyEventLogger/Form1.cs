using System;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Kayıt listesini yöneten nesne
        private readonly KeyLogger logger = new KeyLogger();

        public Form1()
        {
            InitializeComponent();
        }

        // Tuşa basıldığında çalışır (sadece bu form odaktayken)
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            KayitEkle(e.KeyCode.ToString(), "KeyDown");
        }

        // Tuş bırakıldığında çalışır
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            KayitEkle(e.KeyCode.ToString(), "KeyUp");
        }

        // Kaydı listeye ekler ve ekranda gösterir
        private void KayitEkle(string tusAdi, string olay)
        {
            KeyLogEntry kayit = logger.Ekle(tusAdi, olay);
            lstKayitlar.Items.Add(kayit.ToString());

            // Son kayıt görünsün diye listeyi en alta kaydır
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }
    }
}
