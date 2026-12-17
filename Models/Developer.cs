using System.Globalization;

namespace DevTracker.Models;

public abstract class Developer
{
    private string _nama = "";
    private int _fiturSelesai;
    private int _jumlahBug;

    public int Id { get; set; }
    public int IdProyek { get; set; }
    public string NamaProyek { get; set; } = "";

    public string Nama
    {
        get => _nama;
        set => _nama = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Nama developer wajib diisi.")
            : value.Trim();
    }

    public int FiturSelesai
    {
        get => _fiturSelesai;
        set => _fiturSelesai = value < 0 ? throw new ArgumentException("Fitur selesai tidak boleh negatif.") : value;
    }

    public int JumlahBug
    {
        get => _jumlahBug;
        set => _jumlahBug = value < 0 ? throw new ArgumentException("Jumlah bug tidak boleh negatif.") : value;
    }

    public abstract string Status { get; }

    public abstract double HitungSkor();

    public abstract long HitungGaji();

    public string Skor => HitungSkor().ToString("0.##");

    public string Gaji => "Rp " + HitungGaji().ToString("N0", new CultureInfo("id-ID"));

    public static Developer Buat(string status) =>
        status == "Fulltime" ? new FulltimeDeveloper() : new FreelanceDeveloper();
}
