namespace OrbanGabrielaLab7;
public partial class MainPage : ContentPage
{
    int count;
    public MainPage() => InitializeComponent();
    void OnCounterClicked(object? sender, EventArgs e) { count++; CounterButton.Text = count == 1 ? "Clicked 1 time" : $"Clicked {count} times"; }
}
