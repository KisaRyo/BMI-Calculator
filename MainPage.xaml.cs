namespace BMI_Calculator;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        
        // Update labels dynamically when switching units
        MetricRad.CheckedChanged += (s, e) => {
            if (e.Value) { WeightLabel.Text = "WEIGHT (KG)"; HeightLabel.Text = "HEIGHT (M)"; }
        };
        ImperialRad.CheckedChanged += (s, e) => {
            if (e.Value) { WeightLabel.Text = "WEIGHT (LB)"; HeightLabel.Text = "HEIGHT (IN)"; }
        };
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(WeightEntry.Text, out double weight) && 
            double.TryParse(HeightEntry.Text, out double height) && height > 0)
        {
            double bmi;

            if (MetricRad.IsChecked)
            {
                bmi = weight / Math.Pow(height, 2);
            }
            else // Imperial
            {
                bmi = (weight / Math.Pow(height, 2)) * 703;
            }

            ResultLabel.Text = bmi.ToString("F1");

            var (status, color) = bmi switch
            {
                < 18.5 => ("UNDERWEIGHT", Color.FromArgb("#CF6679")),
                < 25.0 => ("HEALTHY", Color.FromArgb("#03DAC6")),
                < 30.0 => ("OVERWEIGHT", Color.FromArgb("#FFB74D")),
                _      => ("OBESE", Color.FromArgb("#CF6679"))
            };

            CategoryLabel.Text = status;
            CategoryLabel.TextColor = color;

            ResultArea.Opacity = 0;
            await ResultArea.FadeTo(1, 400, Easing.CubicIn);
        }
    }
}