using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture? _kamera;
        private readonly Mat _kare = new Mat();
        private readonly System.Windows.Forms.Timer _zamanlayici;
        private CascadeClassifier? _yuzDedektoru;
        private LBPHFaceRecognizer? _tanimayici;
        private readonly List<string> _etiketAdlari = new();
        private const double TanimaEsigi = 80;

        public Form1()
        {
            InitializeComponent();

            string modelYolu = Path.Combine(AppContext.BaseDirectory, "haarcascade_frontalface_default.xml");

            if (!File.Exists(modelYolu))
            {
                MessageBox.Show("Yüz modeli dosyası bulunamadı: " + modelYolu);
            }
            else
            {
                _yuzDedektoru = new CascadeClassifier(modelYolu);
            }
            _zamanlayici = new System.Windows.Forms.Timer();
            _zamanlayici.Interval = 30;
            _zamanlayici.Tick += Zamanlayici_Tick;

            EgitimiYukle();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            if (_kamera == null)
                _kamera = new VideoCapture(0);

            if (!_kamera.IsOpened())
            {
                MessageBox.Show("Kamera açılamadı.");
                _kamera.Dispose();
                _kamera = null;
                return;
            }

            _zamanlayici.Start();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            _zamanlayici.Stop();
            _kamera?.Dispose();
            _kamera = null;

            var eskiResim = pictureBox1.Image;
            pictureBox1.Image = null;
            eskiResim?.Dispose();

            pictureBox1.BackColor = Color.Black;
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            if (_kamera == null || !_kamera.IsOpened())
                return;

            _kamera.Read(_kare);
            if (_kare.Empty())
                return;

            YuzleriIsaretle(_kare);
            var eskiResim = pictureBox1.Image;
            pictureBox1.Image = BitmapConverter.ToBitmap(_kare);
            eskiResim?.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _zamanlayici.Stop();
            _kamera?.Dispose();
            _kare.Dispose();
            base.OnFormClosed(e);
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            _zamanlayici.Stop();
            _kamera?.Dispose();
            _kamera = null;

            using Mat resim = Cv2.ImRead(dialog.FileName);
            if (resim.Empty())
            {
                MessageBox.Show("Görüntü okunamadı.");
                return;
            }

            YuzleriIsaretle(resim);

            var eskiResim = pictureBox1.Image;
            pictureBox1.Image = BitmapConverter.ToBitmap(resim);
            eskiResim?.Dispose();
        }
        private void EgitimiYukle()
        {
            if (_yuzDedektoru == null) return;

            if (_yuzDedektoru.Empty())
            {
                MessageBox.Show("Yüz modeli boş yüklendi. XML dosyasını kontrol edin.");
                return;
            }

            string kok = Path.Combine(AppContext.BaseDirectory, "TrainingData");
            if (!Directory.Exists(kok))
            {
                MessageBox.Show("Eğitim verisi klasörü bulunamadı: " + kok);
                return;
            }

            string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };
            var ornekler = new List<Mat>();
            var etiketler = new List<int>();
            int okunanDosya = 0;
            int toplamYuz = 0;

            foreach (string klasor in Directory.GetDirectories(kok).OrderBy(k => k))
            {
                int etiket = _etiketAdlari.Count;
                _etiketAdlari.Add(Path.GetFileName(klasor));

                foreach (string dosya in Directory.GetFiles(klasor))
                {
                    if (!uzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant()))
                        continue;

                    using Mat resim = Cv2.ImRead(dosya, ImreadModes.Color);
                    if (resim.Empty()) continue;

                    okunanDosya++;
                    OpenCvSharp.Rect[] yuzler = EgitimYuzleriniBul(resim);
                    toplamYuz += yuzler.Length;

                    System.Diagnostics.Debug.WriteLine(
                        $"{Path.GetFileName(dosya)}: {resim.Width}x{resim.Height}, {yuzler.Length} yüz");

                    foreach (OpenCvSharp.Rect yuz in yuzler)
                    {
                        ornekler.Add(GriYuzHazirla(resim, yuz));
                        etiketler.Add(etiket);
                    }
                }
            }

            if (ornekler.Count == 0)
            {
                MessageBox.Show(
                    $"Okunan fotoğraf: {okunanDosya}\nBulunan yüz: {toplamYuz}\n\n" +
                    "Eğitim için yüz içeren fotoğraf bulunamadı.");
                return;
            }

            _tanimayici = LBPHFaceRecognizer.Create();
            _tanimayici.Train(ornekler, etiketler);

            foreach (Mat m in ornekler) m.Dispose();
        }

        private static Mat GriYuzHazirla(Mat goruntu, OpenCvSharp.Rect yuz)
        {
            using Mat gri = new Mat();
            Cv2.CvtColor(goruntu, gri, ColorConversionCodes.BGR2GRAY);

            using Mat kirpilmis = new Mat(gri, yuz);
            Mat boyutlu = new Mat();
            Cv2.Resize(kirpilmis, boyutlu, new OpenCvSharp.Size(200, 200));
            return boyutlu;
        }

        private void YuzleriIsaretle(Mat goruntu)
        {
            if (_yuzDedektoru == null) return;

            OpenCvSharp.Rect[] yuzler = _yuzDedektoru.DetectMultiScale(
                goruntu, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));

            foreach (OpenCvSharp.Rect yuz in yuzler)
            {
                goruntu.Rectangle(yuz, Scalar.Lime, 2);

                if (_tanimayici == null || _etiketAdlari.Count == 0) continue;

                using Mat yuzGri = GriYuzHazirla(goruntu, yuz);
                _tanimayici.Predict(yuzGri, out int etiket, out double skor);

                string yazi = skor <= TanimaEsigi
                    ? $"{_etiketAdlari[etiket]} ({skor:F0})"
                    : $"Bilinmiyor ({skor:F0})";

                Cv2.PutText(goruntu, yazi, new OpenCvSharp.Point(yuz.X, yuz.Y - 8),
                    HersheyFonts.HersheySimplex, 0.7, Scalar.Lime, 2);
            }
        }
        private OpenCvSharp.Rect[] EgitimYuzleriniBul(Mat resim)
        {
            if (_yuzDedektoru == null) return Array.Empty<OpenCvSharp.Rect>();

            // Büyük fotoğrafları küçült, algılamayı hızlandırır ve Haar için daha iyi çalışır
            double olcek = Math.Min(1.0, 800.0 / resim.Width);

            using Mat kucuk = new Mat();
            Cv2.Resize(resim, kucuk, new OpenCvSharp.Size(), olcek, olcek);

            using Mat gri = new Mat();
            Cv2.CvtColor(kucuk, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);

            OpenCvSharp.Rect[] bulunan = _yuzDedektoru.DetectMultiScale(
                gri, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(30, 30));

            // Koordinatları orijinal boyuta geri çevir
            return bulunan.Select(r => new OpenCvSharp.Rect(
                (int)(r.X / olcek), (int)(r.Y / olcek),
                (int)(r.Width / olcek), (int)(r.Height / olcek))).ToArray();
        }
    }
}