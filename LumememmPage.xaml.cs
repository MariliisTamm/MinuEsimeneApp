using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace MinuEsimeneApp;

public partial class LumememmPage : ContentPage
{
    BoxView amber;
    Ellipse pea, keha;
    Picker tegevusPicker;
    Label staatusLabel, kiirusLabel;
    Slider labipaistvusSlider;
    Stepper kiirusStepper;

    public LumememmPage()
    {
        BackgroundColor = Colors.LightBlue; // Hele taust, et valge lumememm oleks näha

        // 1. Lumememme osad
        amber = new BoxView { Color = Colors.DarkGray, WidthRequest = 60, HeightRequest = 50 };
        pea = new Ellipse { Fill = Colors.White, WidthRequest = 80, HeightRequest = 80 };
        keha = new Ellipse { Fill = Colors.White, WidthRequest = 130, HeightRequest = 130 };

        // Paigutame lumememme AbsoluteLayouti sisse (X=0.5 on täpselt keskel)
        AbsoluteLayout absLayout = new AbsoluteLayout { HeightRequest = 270 };

        AbsoluteLayout.SetLayoutBounds(amber, new Rect(0.5, 10, 60, 50));
        AbsoluteLayout.SetLayoutFlags(amber, AbsoluteLayoutFlags.XProportional);

        AbsoluteLayout.SetLayoutBounds(pea, new Rect(0.5, 55, 80, 80));
        AbsoluteLayout.SetLayoutFlags(pea, AbsoluteLayoutFlags.XProportional);

        AbsoluteLayout.SetLayoutBounds(keha, new Rect(0.5, 130, 130, 130));
        AbsoluteLayout.SetLayoutFlags(keha, AbsoluteLayoutFlags.XProportional);

        absLayout.Children.Add(keha);
        absLayout.Children.Add(pea);
        absLayout.Children.Add(amber);

        // 2. Juhtelemendid (Label, Picker, Button, Slider, Stepper)
        staatusLabel = new Label
        {
            Text = "Vali tegevus!",
            FontSize = 20,
            HorizontalOptions = LayoutOptions.Center
        };

        tegevusPicker = new Picker { Title = "Vali tegevus" };
        tegevusPicker.Items.Add("Peida lumememm");
        tegevusPicker.Items.Add("Näita lumememm");
        tegevusPicker.Items.Add("Muuda värvi");
        tegevusPicker.Items.Add("Sulata");
        tegevusPicker.Items.Add("Tantsi");

        Button kaivitaBtn = new Button { Text = "Käivita tegevus" };
        kaivitaBtn.Clicked += KaivitaTegevus;

        // Slider (läbipaistvus 0.0 kuni 1.0)
        labipaistvusSlider = new Slider { Minimum = 0, Maximum = 1, Value = 1 };
        labipaistvusSlider.ValueChanged += (s, e) =>
        {
            amber.Opacity = e.NewValue;
            pea.Opacity = e.NewValue;
            keha.Opacity = e.NewValue;
        };

        // Stepper (kiirus millisekundites: 200ms kuni 2000ms)
        kiirusStepper = new Stepper { Minimum = 200, Maximum = 2000, Increment = 200, Value = 600 };
        kiirusLabel = new Label { Text = "Kiirus: 600 ms" };
        kiirusStepper.ValueChanged += (s, e) =>
        {
            kiirusLabel.Text = $"Kiirus: {e.NewValue} ms";
        };

        // 3. Kõik elemendid ekraanile üksteise alla
        Content = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 12,
            Children =
            {
                absLayout,
                staatusLabel,
                tegevusPicker,
                kaivitaBtn,
                new Label { Text = "Läbipaistvus:" },
                labipaistvusSlider,
                kiirusLabel,
                kiirusStepper
            }
        };
    }

    // Tegevuste loogika
    private async void KaivitaTegevus(object sender, EventArgs e)
    {
        if (tegevusPicker.SelectedItem == null)
        {
            staatusLabel.Text = "Vali esmalt tegevus!";
            return;
        }

        string valik = tegevusPicker.SelectedItem.ToString();
        staatusLabel.Text = "Tegevus: " + valik;
        uint kiirus = (uint)kiirusStepper.Value; // Võtame kiiruse Stepperist

        switch (valik)
        {
            case "Peida lumememm":
                amber.IsVisible = false;
                pea.IsVisible = false;
                keha.IsVisible = false;
                break;

            case "Näita lumememm":
                amber.IsVisible = true;
                pea.IsVisible = true;
                keha.IsVisible = true;
                // Taastame suuruse ja läbipaistvuse (juhul kui oli sulanud)
                amber.Opacity = pea.Opacity = keha.Opacity = 1;
                amber.Scale = pea.Scale = keha.Scale = 1;
                break;

            case "Muuda värvi":
                bool vastus = await DisplayAlert("Kinnitus", "Kas muudame värvi?", "Jah", "Ei");
                if (vastus)
                {
                    Random rnd = new Random();
                    Color uusVarv = Color.FromRgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                    pea.Fill = uusVarv;
                    keha.Fill = uusVarv;
                }
                break;

            case "Sulata":
                // Hajub ja kahaneb korraga Stepperi kiirusega
                await Task.WhenAll(
                    amber.FadeTo(0, kiirus), pea.FadeTo(0, kiirus), keha.FadeTo(0, kiirus),
                    amber.ScaleTo(0.2, kiirus), pea.ScaleTo(0.2, kiirus), keha.ScaleTo(0.2, kiirus)
                );
                break;

            case "Tantsi":
                // Liigub vasakule, paremale ja tagasi keskele
                await Task.WhenAll(amber.TranslateTo(-40, 0, kiirus), pea.TranslateTo(-40, 0, kiirus), keha.TranslateTo(-40, 0, kiirus));
                await Task.WhenAll(amber.TranslateTo(40, 0, kiirus), pea.TranslateTo(40, 0, kiirus), keha.TranslateTo(40, 0, kiirus));
                await Task.WhenAll(amber.TranslateTo(0, 0, kiirus), pea.TranslateTo(0, 0, kiirus), keha.TranslateTo(0, 0, kiirus));
                break;
        }
    }
}