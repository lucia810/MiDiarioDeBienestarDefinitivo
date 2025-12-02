namespace MiDiarioDeBienestar;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
        saludoLabel.Text = $"¡Bienvenido, {Environment.UserName}!";
    }
}