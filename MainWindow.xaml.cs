using NAudio.Wave;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


///Радиостанции для проверки
///https://cms.stream.publicradio.org/cms.aac
///https://choco.hostingradio.ru:10010/fm



namespace Radio
{
    public partial class MainWindow : Window
    {
        private WaveOutEvent? _waveOut;
        private MediaFoundationReader? _audioReader;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_start(object sender, RoutedEventArgs e)
        {
            string text = URLRadio.Text;
            if (text != "")
            {
                _audioReader = new MediaFoundationReader(URLRadio.Text);
                _waveOut = new WaveOutEvent();
                _waveOut.Init(_audioReader);
                _waveOut.Play();

            }
        }
        private void Button_Click_stop(object sender, RoutedEventArgs e)
        {
            string text = URLRadio.Text;
            if (text != "")
            {
                _waveOut?.Stop();

            }
        }
    }
}