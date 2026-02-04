using System.IO;

namespace KoloryMAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void ValueChanged(object sender, ValueChangedEventArgs e)
        {
            Color color = Color.FromRgb(
                sliderR.Value / 255,
                sliderG.Value / 255,
                sliderB.Value / 255);

            rectangle.Fill = new SolidColorBrush(color);

            if (sender is Slider currentSlider)
            {
                string newValueText = Math.Round(e.NewValue).ToString();

                if (currentSlider == sliderR)
                {
                    labelR.Text = newValueText;
                }
                else if (currentSlider == sliderG)
                {
                    labelG.Text = newValueText;
                }
                else if (currentSlider == sliderB)
                {
                    labelB.Text = newValueText;
                }
            }
            if (sliderR.Value > 0 || sliderG.Value > 0 || sliderB.Value > 0)
            {
                buttonReset.IsEnabled = true;
            }
            else
            {
                buttonReset.IsEnabled = false;
            }
        }
        private void ResetPressed(object sender, EventArgs e)
        {
            sliderR.Value = sliderG.Value = sliderB.Value = 0;
        }
        private void RandomizePressed(object sender, EventArgs e)
        {
            Random rnd = new Random();
            sliderR.Value = rnd.Next(1, 256);
            sliderG.Value = rnd.Next(1, 256);
            sliderB.Value = rnd.Next(1, 256);
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            string path = Path.Combine(FileSystem.AppDataDirectory, "Ustawienia.txt");
            int i = 0;

            if (File.Exists(path))
            {
                foreach (string line in File.ReadLines(path))
                {
                    if (i == 0)
                    {
                        sliderR.Value = Convert.ToDouble(line);
                    }
                    if (i == 1)
                    {
                        sliderG.Value = Convert.ToDouble(line);
                    }
                    if (i == 2)
                    {
                        sliderB.Value = Convert.ToDouble(line);
                    }
                    i++;
                }
            }
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            string values = $"{sliderR.Value}\n{sliderG.Value}\n{sliderB.Value}";

            string path = Path.Combine(FileSystem.AppDataDirectory, "Ustawienia.txt");
            File.WriteAllText(path, values);
        }
    }

}
