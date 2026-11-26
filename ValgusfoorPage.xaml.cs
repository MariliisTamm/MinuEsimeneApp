using Microsoft.Maui.Controls.Shapes;

namespace MinuEsimeneApp;

public partial class ValgusfoorPage : ContentPage
{
    Label statusLabel;
    BoxView redLight, yellowLight, greenLight;
    bool isFoorOn = false;

    public ValgusfoorPage()
    {
        // 1. Pealkiri
        statusLabel = new Label
        {
            Text = "Vali valgus",
            FontSize = 24,
            HorizontalOptions = LayoutOptions.Center
        };

        // 2. Kolm halli ringikujulist tuld
        redLight = new BoxView
        {
            Color = Colors.Gray,
            WidthRequest = 100,
            HeightRequest = 100,
            CornerRadius = 50,
            HorizontalOptions = LayoutOptions.Center
        };

        yellowLight = new BoxView
        {
            Color = Colors.Gray,
            WidthRequest = 100,
            HeightRequest = 100,
            CornerRadius = 50,
            HorizontalOptions = LayoutOptions.Center
        };

        greenLight = new BoxView
        {
            Color = Colors.Gray,
            WidthRequest = 100,
            HeightRequest = 100,
            CornerRadius = 50,
            HorizontalOptions = LayoutOptions.Center
        };

        // 3. Tuledele klõpsamise loogika
        var redTap = new TapGestureRecognizer();
        redTap.Tapped += (s, e) =>
        {
            if (isFoorOn) statusLabel.Text = "Seisa";
            else statusLabel.Text = "Lülita esmalt foor sisse";
        };
        redLight.GestureRecognizers.Add(redTap);

        var yellowTap = new TapGestureRecognizer();
        yellowTap.Tapped += (s, e) =>
        {
            if (isFoorOn) statusLabel.Text = "Valmista";
            else statusLabel.Text = "Lülita esmalt foor sisse";
        };
        yellowLight.GestureRecognizers.Add(yellowTap);

        var greenTap = new TapGestureRecognizer();
        greenTap.Tapped += (s, e) =>
        {
            if (isFoorOn) statusLabel.Text = "Sõida";
            else statusLabel.Text = "Lülita esmalt foor sisse";
        };
        greenLight.GestureRecognizers.Add(greenTap);

        // 4. Nupud "Sisse" ja "Välja"
        Button sisseBtn = new Button { Text = "Sisse" };
        sisseBtn.Clicked += (s, e) =>
        {
            isFoorOn = true;
            redLight.Color = Colors.Red;
            yellowLight.Color = Colors.Yellow;
            greenLight.Color = Colors.Green;
            statusLabel.Text = "Vali valgus";
        };

        Button valjaBtn = new Button { Text = "Välja" };
        valjaBtn.Clicked += (s, e) =>
        {
            isFoorOn = false;
            redLight.Color = Colors.Gray;
            yellowLight.Color = Colors.Gray;
            greenLight.Color = Colors.Gray;
            statusLabel.Text = "Lülita esmalt foor sisse";
        };

        // 5. Kõik elemendid üksteise alla ekraanile
        Content = new VerticalStackLayout
        {
            Spacing = 15,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                statusLabel,
                redLight,
                yellowLight,
                greenLight,
                sisseBtn,
                valjaBtn
            }
        };
    }
}