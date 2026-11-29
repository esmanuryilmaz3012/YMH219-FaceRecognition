using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture? _kamera;
        private readonly Mat _kare = new Mat();
        private readonly System.Windows.Forms.Timer _zamanlayici;
        private CascadeClassifier? _yuzDedektoru;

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

            if (_yuzDedektoru != null)
            {
                Rect[] yuzler = _yuzDedektoru.DetectMultiScale(_kare, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));

                foreach (Rect yuz in yuzler)
                {
                    _kare.Rectangle(yuz, Scalar.Lime, 2);
                }
            }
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

            if (_yuzDedektoru != null)
            {
                OpenCvSharp.Rect[] yuzler = _yuzDedektoru.DetectMultiScale(
                    resim, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));

                foreach (OpenCvSharp.Rect yuz in yuzler)
                    resim.Rectangle(yuz, Scalar.Lime, 2);
            }

            var eskiResim = pictureBox1.Image;
            pictureBox1.Image = BitmapConverter.ToBitmap(resim);
            eskiResim?.Dispose();
        }
    }
}