using Microsoft.Maui.Storage;

namespace MiDiarioDeBienestar;

public partial class RegistroPage : ContentPage
{
    private RegistroRepository repo;

    public RegistroPage()
    {
        InitializeComponent();
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "bienestar.db");
        repo = new RegistroRepository(dbPath);
    }

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        progressActividad.Progress = e.NewValue / 10;
    }

    private void OnEnergyStepperValueChanged(object sender, ValueChangedEventArgs e)
    {
        energyValueLabel.Text = $"Energía: {e.NewValue}";
    }

    private void OnGuardarClicked(object sender, EventArgs e)
    {
        var nuevoRegistro = new RegistroDiario
        {
            Fecha = datePicker.Date,
            Nota = editorNota.Text,
            NivelActividad = (int)activitySlider.Value,
            NivelEnergia = (int)energyStepper.Value
        };

        repo.Add(nuevoRegistro);
        DisplayAlert("Éxito", "Registro guardado con éxito", "OK");

        editorNota.Text = string.Empty;
        activitySlider.Value = 0;
        energyStepper.Value = 1;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Aquí podrías cargar registros si quieres mostrarlos en la página
        var registros = repo.GetAll();
        // Ejemplo: listaRegistros.ItemsSource = registros;
    }
}

