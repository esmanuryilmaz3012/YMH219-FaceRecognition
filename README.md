# YMH219 – OpenCV ile Yüz Algılama ve Tanıma

Bu proje, Nesne Tabanlı Programlama (YMH219) dersi ek uygulama ödevlerinin beşincisidir. Windows Forms üzerinde kamera ya da seçilen bir resim dosyası üzerinde yüz algılama (Haar Cascade) ve LBPH yöntemiyle temel yüz tanıma yapar.

## Kullanılan Teknolojiler

- C# / .NET 10 (Windows Forms)
- Visual Studio 2026
- OpenCvSharp4
- OpenCvSharp4.runtime.win
- OpenCvSharp4.Extensions
- Haar Cascade (`haarcascade_frontalface_default.xml`)
- LBPH Face Recognizer

## Temel Özellikler

- Kamera görüntüsünü canlı olarak gösterme
- Başlat / Durdur ile kamerayı açma ve kapatma (Durdur ekranı siyaha çevirir)
- Görüntü Seç ile bilgisayardan resim açma
- Algılanan yüzleri yeşil dikdörtgen ile işaretleme
- Eğitim verisindeki etiketlere göre yüz tanıma, etiket ve güven skorunu ekranda gösterme
- Kamera, model, eğitim verisi ve görüntü hatalarında kullanıcıya bilgi mesajı gösterme

## Kurulum ve Çalıştırma

1. Depoyu klonla:
   ```
   git clone https://github.com/esmanuryilmaz3012/YMH219-FaceRecognition.git
   ```
2. `FaceRecognition/FaceRecognition.sln` dosyasını Visual Studio ile aç.
3. NuGet paketlerinin otomatik yüklendiğini kontrol et. Yüklenmezse **Derle → Çözümü Yeniden Oluştur** yap.
4. Proje klasöründe (`FaceRecognition/FaceRecognition/`) `TrainingData` adında bir klasör oluştur.
5. `TrainingData` içine her etiket için bir alt klasör aç (örneğin `ben_gozluksuz`, `ben_gozluklu`). Klasör adları etiket olarak kullanılır, Türkçe karakter ve boşluk kullanma.
6. Her alt klasöre 3 ila 5 adet yüz içeren `.jpg`, `.jpeg`, `.png` ya da `.bmp` fotoğraf koy. Yalnızca kendi fotoğraflarını ya da izin verilen kişilerin fotoğraflarını kullan.
7. Projeyi yeniden derle. Derleme sırasında `TrainingData` klasörü `bin/Debug/net10.0-windows/` içine kopyalanır.
8. Programı çalıştır. Eğitim uygulama açılırken yapılır. Yeni fotoğraf eklediğinde uygulamayı yeniden başlat.

Eğitim verisi `.gitignore` ile repo dışında tutulur, fotoğraflar GitHub'a yüklenmez.

## Ekran Görüntüleri

### Kamera ile tanıma
![Kamera ile tanıma](screenshots/1-kamera-tanima.png)

### Durdur sonrası ekran
![Durdur sonrası](screenshots/2-durdur.png)

### Görüntü Seç ile yüz algılama
![Görüntü Seç](screenshots/3-goruntu-sec.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Eğitim veri seti küçük olduğu için tanıma doğruluğu sınırlıdır. Sistem bazen yanlış etiket ya da "Bilinmiyor" sonucu verebilir.
- Haar Cascade algılama ışık ve yüz açısına duyarlıdır. Yüz tam önden ve iyi ışıkta olduğunda daha iyi çalışır.
- Eğitim yalnızca uygulama açılırken yapılır. Yeni eğitim fotoğrafı eklendiğinde uygulamanın yeniden başlatılması gerekir.
- Etiket adları ekranda Hershey yazı tipiyle gösterildiği için Türkçe karakterler düzgün görünmeyebilir.
- Güven skoru LBPH'de bir uzaklık değeridir, düşük değer daha iyi eşleşme anlamına gelir. Eşik değeri `TanimaEsigi` sabitinde tanımlıdır.

---------

- Öğrenci: Esmanur Yılmaz - 250541033
