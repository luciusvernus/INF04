using System.Windows;
using System.Windows.Media;

namespace aplikacjaDesktopowa
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object? sender, RoutedEventArgs e)
        {
            sliderR.ValueChanged += Slider_ValueChanged;
            sliderG.ValueChanged += Slider_ValueChanged;
            sliderB.ValueChanged += Slider_ValueChanged;
            UpdateBigRect();
        }

        private void Slider_ValueChanged(object? sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateBigRect();
        }

        private void UpdateBigRect()
        {
            if (sliderR == null || sliderG == null || sliderB == null || BigRect == null)
                return; 

            byte r = (byte)sliderR.Value;
            byte g = (byte)sliderG.Value;
            byte b = (byte)sliderB.Value;
            BigRect.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private void BtnPobierz_Click(object? sender, RoutedEventArgs e)
        {
            byte r = (byte)sliderR.Value;
            byte g = (byte)sliderG.Value;
            byte b = (byte)sliderB.Value;

            var color = Color.FromRgb(r, g, b);
            SmallRect.Background = new SolidColorBrush(color);
            SmallRectText.Text = $"{r}, {g}, {b}";
        }
    }
}
