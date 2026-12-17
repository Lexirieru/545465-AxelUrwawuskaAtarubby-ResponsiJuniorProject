using DevTracker.Models;
using Npgsql;

namespace DevTracker.Data;

public class DeveloperRepository : IRepository<Developer>
{
    public List<Developer> GetAll()
    {
        var list = new List<Developer>();
        using var conn = ProyekRepository.Open();
        using var cmd = new NpgsqlCommand("SELECT * FROM developer_select()", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var dev = Developer.Buat(reader.GetString(2));
            dev.Id = reader.GetInt32(0);
            dev.Nama = reader.GetString(1);
            dev.FiturSelesai = reader.GetInt32(3);
            dev.JumlahBug = reader.GetInt32(4);
            dev.IdProyek = reader.GetInt32(5);
            dev.NamaProyek = reader.GetString(6);
            list.Add(dev);
        }
        return list;
    }

    public void Insert(Developer dev) =>
        Jalankan("SELECT developer_insert(@nama, @status, @fitur, @bug, @proyek)", dev);

    public void Update(Developer dev) =>
        Jalankan("SELECT developer_update(@id, @nama, @status, @fitur, @bug, @proyek)", dev);

    public void Delete(int id)
    {
        using var conn = ProyekRepository.Open();
        using var cmd = new NpgsqlCommand("SELECT developer_delete(@id)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Jalankan(string sql, Developer dev)
    {
        using var conn = ProyekRepository.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", dev.Id);
        cmd.Parameters.AddWithValue("nama", dev.Nama);
        cmd.Parameters.AddWithValue("status", dev.Status);
        cmd.Parameters.AddWithValue("fitur", dev.FiturSelesai);
        cmd.Parameters.AddWithValue("bug", dev.JumlahBug);
        cmd.Parameters.AddWithValue("proyek", dev.IdProyek);
        cmd.ExecuteNonQuery();
    }
}
