namespace MinuEsimeneApp;

public partial class StartPage : ContentPage
{
	VerticalStackLayout vst;
	public List<ContentPage> Lehed = new List<ContentPage>() { new MainPage(), new TextPage(), new FigurePage(), new ValgusfoorPage(), new AbsoluutPage(), new ValikudPage(), new LiuguridPage(), new LumememmPage(), new TreePage(), new KuuskPage() };
	public List<string> LeheNimed = new List<string>() { "MainPage", "TextPage", "FigurePage", "ValgusfoorPage", "AbsoluutPage", "ValikudPage", "LiuguridPage", "LumememmPage", "TreePage", "KuuskPage" };
	public StartPage()
	{
		//InitializeComponent();
		vst = new VerticalStackLayout { Padding = 20, Spacing = 10 };
        for (int i = 0; i < Lehed.Count; i++)
        {
			Button nupp = new Button
			{
				Text = LeheNimed[i],
				FontSize = 40,
				BackgroundColor = Colors.LightCoral,
				TextColor = Colors.Black,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 30,
				HeightRequest = 100,
				ZIndex = i
			};
			nupp.Clicked += (sender, e) =>
			{
				Navigation.PushAsync(Lehed[nupp.ZIndex]);
			};
			vst.Add(nupp);
        }
        Content = vst;
	}
}