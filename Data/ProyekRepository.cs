using DevTracker.Models;
using Npgsql;

namespace DevTracker.Data;

public static class ProyekRepository
{
    public const string ConnString =
        "Host=localhost;Port=5432;Database=responsi_developer;Username=postgres;Password=postgres";

    public static NpgsqlConnection Open()
    {
        var conn = new NpgsqlConnection(ConnString);
        conn.Open();
        return conn;
    }

    public static List<Proyek> GetAll()
    {
        var list = new List<Proyek>();
        using var conn = Open();
        using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek, budget FROM proyek ORDER BY id_proyek", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new Proyek { Id = reader.GetInt32(0), Nama = reader.GetString(1), Budget = reader.GetInt64(2) });
        return list;
    }
}
