namespace MinuEsimeneApp;

public partial class TextPage : ContentPage
{
	Label lbl;
	Editor editor;
	HorizontalStackLayout hst; // horisontaalne on nuppude jaoks
	VerticalStackLayout vst;  // verikaalne on lehe sisu jaoks
	List<string> nupud = new List<string>() { "Tagasi", "Avalehele", "Edasi", "R��gi" };
	public TextPage()
	{
		lbl = new Label
		{
			Text = "see on tekstileht",
			FontSize = 30,
			TextColor = Colors.Black,
			HorizontalOptions = LayoutOptions.Center
		};
		editor = new Editor
		{
			Placeholder = "Sisesta siia tekst",
			AutoSize = EditorAutoSizeOption.TextChanges,
			BackgroundColor = Colors.LightCoral,
			TextColor = Colors.Black,
			FontSize = 20,
			Keyboard = Keyboard.Chat
		};
		editor.TextChanged += (sender, e) =>
		{
			lbl.Text = editor.Text;
		};
		hst = new HorizontalStackLayout { Spacing = 10 };

		for (int i = 0; i < nupud.Count; i++)
		{
			Button nupp = new Button
			{
				Text = nupud[i],
				FontSize = 40,
				BackgroundColor = Colors.LightCoral,
				TextColor = Colors.Black,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 30,
				HeightRequest = 100,
				ZIndex = i
			};
			hst.Children.Add(nupp);
            nupp.Clicked += Nupp_Clicked;
		}
		vst = new VerticalStackLayout
		{
			Padding = 20,
			Spacing = 10,
			Children = {lbl, editor, hst}
		};
		Content = vst;
	}

    private void Nupp_Clicked(object? sender, EventArgs e)
    {
        Button nupp = sender as Button;
		if (nupp.ZIndex==0)
		{
			Navigation.PopAsync(); //Tagasi eelmisele lehele
		}
		else if (nupp.ZIndex==1)
		{
			Navigation.PopToRootAsync();//Tagasi avalehele
		}
		else if (nupp.ZIndex==2)
		{
			Navigation.PushAsync(new FigurePage());
		}
		else if (nupp.ZIndex==3)
		{
			Raagi(sender, e);
		}
    }
	private async void Raagi(object? sender, EventArgs e)
	{
		IEnumerable<Locale> locales = await TextToSpeech.Default.GetLocalesAsync();
		SpeechOptions options = new SpeechOptions()
		{
			Volume = 1.0f,
			Pitch = 1.0f,
			Locale = locales.FirstOrDefault(l => l.Language.StartsWith("et")) //v�tab esimese saaadaoleva keele
		};
		var tekst = editor.Text;
		if(string.IsNullOrWhiteSpace(tekst))
		{
			await DisplayAlertAsync("Hoiatus", "Tekst on t�hi", "ok");
			return;
		}
		try
		{
			await TextToSpeech.Default.SpeakAsync(tekst, options);
		
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Viga", $"Teksti k�neks muutmine eba�nnestus: {ex.Message}", "OK");
		}
	}
}