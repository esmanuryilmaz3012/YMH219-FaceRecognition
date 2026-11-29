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

            string kok = Path.Combine(AppContext.BaseDirectory, "TrainingData");
            if (!Directory.Exists(kok))
            {
                MessageBox.Show("Eğitim verisi klasörü bulunamadı: " + kok);
                return;
            }

            var ornekler = new List<Mat>();
            var etiketler = new List<int>();

            foreach (string klasor in Directory.GetDirectories(kok).OrderBy(k => k))
            {
                int etiket = _etiketAdlari.Count;
                _etiketAdlari.Add(Path.GetFileName(klasor));

                foreach (string dosya in Directory.GetFiles(klasor, "*.jpg"))
                {
                    using Mat resim = Cv2.ImRead(dosya, ImreadModes.Color);
                    if (resim.Empty()) continue;

                    OpenCvSharp.Rect[] yuzler = _yuzDedektoru.DetectMultiScale(
                        resim, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));

                    foreach (OpenCvSharp.Rect yuz in yuzler)
                    {
                        ornekler.Add(GriYuzHazirla(resim, yuz));
                        etiketler.Add(etiket);
                    }
                }
            }

            if (ornekler.Count == 0)
            {
                MessageBox.Show("Eğitim için yüz içeren fotoğraf bulunamadı.");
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
    }
}