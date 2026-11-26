namespace MinuEsimeneApp;

public partial class TreePage : ContentPage
{
    public TreePage()
    {
        InitializeComponent();
    }

    // Slider muudab lehestiku läbipaistvust
    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        lehed.Opacity = e.NewValue;
    }

    // Stepper muudab kiiruse silti
    private void OnStepperChanged(object sender, ValueChangedEventArgs e)
    {
        kiirusLabel.Text = $"Kiirus: {e.NewValue} ms";
    }

    // LISAPUNKT 1: Dünaamiline taevas vastavalt kuule
    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        int kuu = e.NewDate.Month;

        if (kuu == 12 || kuu == 1 || kuu == 2)
            leht.BackgroundColor = Colors.LightGray;       // Talv
        else if (kuu >= 3 && kuu <= 5)
            leht.BackgroundColor = Colors.LightGreen;      // Kevad
        else if (kuu >= 6 && kuu <= 8)
            leht.BackgroundColor = Colors.LightSkyBlue;    // Suvi
        else
            leht.BackgroundColor = Colors.SandyBrown;      // Sügis
    }

    // Nupu "Käivita" loogika
    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (tegevusPicker.SelectedItem == null)
        {
            infoLabel.Text = "Vali esmalt tegevus!";
            return;
        }

        string valik = tegevusPicker.SelectedItem.ToString();
        uint kiirus = (uint)kiirusStepper.Value;

        switch (valik)
        {
            case "Kasva":
                // LISAPUNKT 2: Juhuslik suurus 1.2 kuni 2.0
                double suurus = new Random().NextDouble() * (2.0 - 1.2) + 1.2;
                infoLabel.Text = "Puu kasvab!";
                await Task.WhenAll(
                    tuvi.ScaleToAsync(suurus, kiirus),
                    lehed.ScaleToAsync(suurus, kiirus)
                );
                break;

            case "Õitse":
                lehed.Fill = Colors.HotPink;
                infoLabel.Text = "Puu õitseb!";
                break;

            case "Värise":
                infoLabel.Text = "Puu väriseb tuules!";
                await Task.WhenAll(tuvi.TranslateToAsync(-25, 0, kiirus), lehed.TranslateToAsync(-25, 0, kiirus));
                await Task.WhenAll(tuvi.TranslateToAsync(25, 0, kiirus), lehed.TranslateToAsync(25, 0, kiirus));
                await Task.WhenAll(tuvi.TranslateToAsync(0, 0, kiirus), lehed.TranslateToAsync(0, 0, kiirus));
                break;

            case "Langeta":
                int kuu = kuupaevPicker.Date.Month;
                int tund = kellaaegPicker.Time.Hours;

                bool onTalv = (kuu == 12 || kuu == 1 || kuu == 2);
                bool onValge = (tund >= 8 && tund <= 17);

                // Kontrollime tingimusi
                if (!onTalv || !onValge)
                {
                    infoLabel.Text = "Pimedas ja suvel puid ei langetata!";
                    return;
                }

                infoLabel.Text = "Puu langetatakse!";
                // Keerame tüve ja lehed külili
                await Task.WhenAll(
                    tuvi.RotateToAsync(90, kiirus),
                    lehed.RotateToAsync(90, kiirus),
                    lehed.TranslateToAsync(60, 60, kiirus)
                );
                break;
        }
    }
}