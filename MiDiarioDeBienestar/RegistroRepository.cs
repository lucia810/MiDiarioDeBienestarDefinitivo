using SQLite;

namespace MiDiarioDeBienestar;

public class RegistroRepository
{
    private SQLiteConnection _connection;

    public RegistroRepository(string dbPath)
    {
        _connection = new SQLiteConnection(dbPath);
        _connection.CreateTable<RegistroDiario>();
    }

    public void Add(RegistroDiario registro) =>
        _connection.Insert(registro);

    public List<RegistroDiario> GetAll() =>
        _connection.Table<RegistroDiario>().OrderByDescending(r => r.Fecha).ToList();

    public void Delete(int id)
    {
        var registro = _connection.Find<RegistroDiario>(id);
        if (registro != null)
            _connection.Delete(registro);
    }
}

