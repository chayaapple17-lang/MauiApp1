namespace MauiApp1; 

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        
        // הסתרת סרגל הניווט העליון כדי שהדף ייראה כמו אפליקציה אמיתית
        Shell.SetNavBarIsVisible(this, false);

        // טעינת דף הנחיתה על כל המסך
        Content = new WebView
        {
            Source = "landing.html",
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
    }
}
