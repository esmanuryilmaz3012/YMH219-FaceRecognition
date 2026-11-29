using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture? _kamera;
        private readonly Mat _kare = new Mat();
        private readonly System.Windows.Forms.Timer _zamanlayici;

        public Form1()
        {
            InitializeComponent();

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
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            if (_kamera == null || !_kamera.IsOpened())
                return;

            _kamera.Read(_kare);
            if (_kare.Empty())
                return;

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
    }
}