using Microsoft.Maui.Storage;
using System.Text.Json;

namespace MiDiarioDeBienestar;

public partial class ListaRegistrosPage : ContentPage
{
    private List<RegistroDiario> registros;

    public ListaRegistrosPage()
    {
        InitializeComponent();
        registros = new List<RegistroDiario>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarRegistros();
        registrosView.ItemsSource = registros;
    }

    private void CargarRegistros()
    {
        if (Preferences.ContainsKey("registrosDiarios"))
        {
            var json = Preferences.Get("registrosDiarios", string.Empty);
            registros = JsonSerializer.Deserialize<List<RegistroDiario>>(json) ?? new List<RegistroDiario>();
        }
        else
        {
            registros = new List<RegistroDiario>();
        }
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        var registro = (sender as Button)?.BindingContext as RegistroDiario;
        if (registro != null)
        {
            bool confirmar = await DisplayAlert("Confirmar", "¿Eliminar este registro?", "Sí", "No");
            if (confirmar)
            {
                registros.Remove(registro);
                var json = JsonSerializer.Serialize(registros);
                Preferences.Set("registrosDiarios", json);

                registrosView.ItemsSource = null;
                registrosView.ItemsSource = registros;
            }
        }
    }
}
