using Microsoft.Maui.Controls.Shapes;

namespace MinuEsimeneApp;

public partial class KuuskPage : ContentPage
{
    bool kuuskPysti = false;
    bool kuuskEhitud = false;
    Ellipse[] pallid;
    Ellipse[] tuled;

    public KuuskPage()
    {
        InitializeComponent();

        // Paneme pallid ja tuled massiividesse, et nendega oleks lihtne töötada
        pallid = new Ellipse[] { pall1, pall2, pall3, pall4, pall5 };
        tuled = new Ellipse[] { tuli1, tuli2, tuli3, tuli4, tuli5, tuli6 };
    }

    // Slider muudab kõigi tulede heledust
    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        foreach (var tuli in tuled)
            tuli.Opacity = e.NewValue;
    }

    // Stepper muudab kiiruse silti
    private void OnStepperChanged(object sender, ValueChangedEventArgs e)
    {
        kiirusLabel.Text = $"Kiirus: {e.NewValue} ms";
    }

    // LISAPUNKT 1: Päev ja öö taustavärv vastavalt kellaajale
    private void OnTimeChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "Time")
        {
            int tund = kellaaegPicker.Time.Hours;
            if (tund >= 16 || tund < 7)
            {
                leht.BackgroundColor = Colors.MidnightBlue;
                infoLabel.TextColor = Colors.White;
            }
            else
            {
                leht.BackgroundColor = Colors.LightSkyBlue;
                infoLabel.TextColor = Colors.Black;
            }
        }
    }

    // Peamine nupp "Käivita"
    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (tegevusPicker.SelectedItem == null)
        {
            infoLabel.Text = "Vali esmalt tegevus!";
            return;
        }

        string valik = tegevusPicker.SelectedItem.ToString();
        uint kiirus = (uint)kiirusStepper.Value;
        int kuu = kuupaevPicker.Date.Month;
        int paev = kuupaevPicker.Date.Day;
        int tund = kellaaegPicker.Time.Hours;

        switch (valik)
        {
            case "Pane püsti":
                if (kuu != 12)
                {
                    infoLabel.Text = "Kuusk tuuakse tuppa alles detsembris!";
                    return;
                }

                infoLabel.Text = "Kuusk on püsti!";
                await kuuseKonteiner.TranslateToAsync(0, 0, kiirus);
                await kuuseKonteiner.RotateToAsync(0, kiirus);
                kuuskPysti = true;
                break;

            case "Ehi":
                if (!kuuskPysti)
                {
                    infoLabel.Text = "Enne ehtimist pane kuusk püsti!";
                    return;
                }

                infoLabel.Text = "Ehime kuuske...";
                Random rnd = new Random();

                // Pallid ilmuvad ükshaaval ja saavad juhusliku värvi (LISAPUNKT 2)
                foreach (var pall in pallid)
                {
                    pall.Fill = Color.FromRgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                    pall.IsVisible = true;
                    await pall.FadeToAsync(1, kiirus / 2);
                }

                // Lõpuks süttib täht
                taht.IsVisible = true;
                await taht.FadeToAsync(1, kiirus);

                kuuskEhitud = true;
                infoLabel.Text = "Kuusk on ehitud!";
                break;

            case "Süüta tuled":
                if (!kuuskEhitud)
                {
                    infoLabel.Text = "Ehi kuusk enne tulede süütamist!";
                    return;
                }
                if (tund < 16)
                {
                    infoLabel.Text = "Päeval tulesid ei süüdata!";
                    return;
                }

                infoLabel.Text = "Tuled põlevad!";
                foreach (var tuli in tuled)
                    tuli.IsVisible = true;

                // Vilguvad paar korda
                for (int i = 0; i < 2; i++)
                {
                    await Task.WhenAll(tuled.Select(t => t.FadeToAsync(1, kiirus / 2)));
                    await Task.WhenAll(tuled.Select(t => t.FadeToAsync(0.2, kiirus / 2)));
                }
                await Task.WhenAll(tuled.Select(t => t.FadeToAsync(1, kiirus / 2)));
                break;

            case "Vii ära":
                if (!kuuskPysti)
                {
                    infoLabel.Text = "Kuuske polegi veel toas!";
                    return;
                }

                // Kontrollime, kas on 6. jaanuar või hiljem (jaanuar >= 6 või veebruar)
                bool voibAraViia = (kuu == 1 && paev >= 6) || (kuu == 2);
                if (!voibAraViia)
                {
                    infoLabel.Text = "Kuusk jääb tuppa kolmekuningapäevani!";
                    return;
                }

                infoLabel.Text = "Viime kuuse välja...";

                // Kaotame ehted ja tuled
                await Task.WhenAll(
                    taht.FadeToAsync(0, kiirus / 2),
                    Task.WhenAll(pallid.Select(p => p.FadeToAsync(0, kiirus / 2))),
                    Task.WhenAll(tuled.Select(t => t.FadeToAsync(0, kiirus / 2)))
                );

                // Kuusk kukub külili ja liigub ekraanilt välja
                await kuuseKonteiner.RotateToAsync(90, kiirus);
                await kuuseKonteiner.TranslateToAsync(300, 0, kiirus);

                kuuskPysti = false;
                kuuskEhitud = false;
                infoLabel.Text = "Kuusk on ära viidud!";
                break;
        }
    }
}