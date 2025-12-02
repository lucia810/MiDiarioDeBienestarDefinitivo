using SQLite;
public class RegistroDiario
{
    [PrimaryKey, AutoIncrement]   // Clave primaria autoincremental
    public int Id { get; set; }

    public DateTime Fecha { get; set; }     // Fecha del registro
    public string Nota { get; set; }        // Texto libre del día
    public int NivelActividad { get; set; } // 0-10 (slider)
    public int NivelEnergia { get; set; }   // 1-5 (stepper)
}