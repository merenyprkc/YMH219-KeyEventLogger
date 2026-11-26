using System;
using System.Drawing;
using System.IO;
using System.Text;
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

            // Kayıt kapalıysa (Başlat'a basılmadıysa) hiçbir şey yapma
            if (kayit == null)
            {
                return;
            }

            lstKayitlar.Items.Add(kayit.ToString());

            // Son kayıt görünsün diye listeyi en alta kaydır
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        // Kayıt durumunu yeşil/kırmızı etiketle gösterir
        private void DurumGuncelle()
        {
            if (logger.Aktif)
            {
                lblDurum.Text = "Kayıt: AÇIK";
                lblDurum.ForeColor = Color.Green;
            }
            else
            {
                lblDurum.Text = "Kayıt: KAPALI";
                lblDurum.ForeColor = Color.Red;
            }
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            logger.Baslat();
            DurumGuncelle();

            // Odak butonda kalmasın, yoksa Boşluk/Enter butonu tetikler
            ActiveControl = lstKayitlar;
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            logger.Durdur();
            DurumGuncelle();
            ActiveControl = lstKayitlar;
        }

        // Ekrandaki ve listedeki kayıtları siler
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            logger.Temizle();
            lstKayitlar.Items.Clear();
            ActiveControl = lstKayitlar;
        }

        // Kayıtları seçilen .txt dosyasına yazar
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "tus_kayitlari.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter yazici = new StreamWriter(dialog.FileName, false, Encoding.UTF8))
                    {
                        foreach (KeyLogEntry kayit in logger.Kayitlar)
                        {
                            yazici.WriteLine(kayit.ToString());
                        }
                    }
                }
            }

            ActiveControl = lstKayitlar;
        }
    }
}
