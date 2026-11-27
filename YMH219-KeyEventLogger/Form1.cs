using System;
using System.Collections.Generic;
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
            DurumGuncelle();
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
            DurumGuncelle();

            // Son kayıt görünsün diye listeyi en alta kaydır
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        // Kayıt durumu etiketini ve butonların etkin/pasif durumunu günceller
        private void DurumGuncelle()
        {
            // Kayıt açıkken Başlat, kapalıyken Durdur pasif olur
            btnBaslat.Enabled = !logger.Aktif;
            btnDurdur.Enabled = logger.Aktif;

            // Kayıt yokken Temizle, Kaydet ve İstatistik pasif olur
            bool kayitVar = logger.Kayitlar.Count > 0;
            btnTemizle.Enabled = kayitVar;
            btnKaydet.Enabled = kayitVar;
            btnIstatistik.Enabled = kayitVar;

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
            DurumGuncelle();
            ActiveControl = lstKayitlar;
        }

        // Toplam tuş sayısını ve en sık kullanılan tuşları gösterir
        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            StringBuilder mesaj = new StringBuilder();
            mesaj.AppendLine("Toplam tuş sayısı: " + logger.ToplamTusSayisi());
            mesaj.AppendLine();
            mesaj.AppendLine("En sık kullanılan tuşlar:");

            foreach (KeyValuePair<string, int> tus in logger.EnSikTuslar(5))
            {
                mesaj.AppendLine(tus.Key + ": " + tus.Value);
            }

            MessageBox.Show(mesaj.ToString(), "İstatistik",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    try
                    {
                        using (StreamWriter yazici = new StreamWriter(dialog.FileName, false, Encoding.UTF8))
                        {
                            foreach (KeyLogEntry kayit in logger.Kayitlar)
                            {
                                yazici.WriteLine(kayit.ToString());
                            }
                        }

                        MessageBox.Show("Kayıtlar dosyaya yazıldı.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        MessageBox.Show("Bu konuma yazma izniniz yok.", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show("Dosya yazılırken hata oluştu: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            ActiveControl = lstKayitlar;
        }
    }
}
