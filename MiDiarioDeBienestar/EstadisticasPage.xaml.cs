using Microsoft.Maui.Storage;
using System.Text.Json;

namespace MiDiarioDeBienestar;

public partial class EstadisticasPage : ContentPage
{
    private List<RegistroDiario> registros;

    public EstadisticasPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarRegistros();
        CalcularEstadisticas();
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

    private void CalcularEstadisticas()
    {
        if (registros.Count == 0)
        {
            promedioActividadLabel.Text = "No hay datos";
            promedioEnergiaLabel.Text = "No hay datos";
            progresoSemanal.Progress = 0;
            return;
        }

        var semana = registros.Where(r => (DateTime.Now - r.Fecha).Days <= 7).ToList();

        if (semana.Count > 0)
        {
            var promedioActividad = semana.Average(r => r.NivelActividad);
            var promedioEnergia = semana.Average(r => r.NivelEnergia);

            promedioActividadLabel.Text = $"Promedio actividad física: {promedioActividad:F1}";
            promedioEnergiaLabel.Text = $"Promedio energía: {promedioEnergia:F1}";
            progresoSemanal.Progress = promedioActividad / 10;
        }
        else
        {
            promedioActividadLabel.Text = "No hay datos";
            promedioEnergiaLabel.Text = "No hay datos";
            progresoSemanal.Progress = 0;
        }
    }
}
