# YMH219 Key Event Logger

YMH219 Nesne Tabanlı Programlama dersi için hazırlanmış, eğitim amaçlı bir Windows Forms uygulamasıdır. Uygulama, yalnızca kendi penceresi açıkken basılan tuşları ve zamanlarını listeler.

**Ad Soyad:** ...........................
**Öğrenci No:** ...........................

## Teknolojiler

* C#
* Windows Forms (.NET Framework 4.7.2)
* Visual Studio

## Kurulum ve Çalıştırma

1. Repoyu klonlayın:
   `git clone https://github.com/merenyprkc/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. `F5` ile projeyi derleyip çalıştırın.

## Özellikler

* Başlat ve Durdur butonları ile kaydı açma/kapama
* KeyDown ve KeyUp olaylarında tuş adı ve zaman (`HH:mm:ss.fff`) kaydı
* Kayıt durumunu gösteren etiket (yeşil: AÇIK, kırmızı: KAPALI)
* Temizle butonu ile ekrandaki kayıtları silme
* Kayıtları `.txt` dosyasına kaydetme
* Dosya yazma hatalarında kullanıcıya uyarı mesajı
* İstatistik: toplam tuş sayısı ve en sık kullanılan 5 tuş

## Sınıflar

* `KeyLogEntry`: tek bir tuş olayı (tuş adı, olay türü, zaman)
* `KeyLogger`: kayıt listesi, kayıt durumu ve istatistik hesapları
* `Form1`: arayüz ve form olayları

## Güvenlik Sınırı

Bu uygulama gerçek bir keylogger değildir. Yalnızca kendi formu odaktayken `KeyDown` ve `KeyUp` olaylarını kullanır.

* Global klavye hook'u kullanılmaz.
* Gizli veya arka planda çalışmaz, başlangıçta otomatik açılmaz.
* Başka uygulamalardaki tuşları kaydetmez.
* Kayıtlar ağdan gönderilmez, yalnızca kullanıcı "Kaydet" ile dosyaya yazar.

## Bilinen Sınırlamalar

* Pencere odakta değilken tuşlar kaydedilmez.
* Kayıtlar bellekte tutulur, program kapanınca kaydedilmemişse kaybolur.
* Tarih/saat aralığına göre filtreleme yoktur.
* Bazı özel tuşlar (ör. yön tuşları, Tab) odaktaki kontrol tarafından işlenebilir.

## Ekran Görüntüleri

![Ekran görüntüsü 1](docs/ekran1.png)

![Ekran görüntüsü 2](docs/ekran2.png)
