namespace DevTracker.Models;

public class Proyek
{
    public int Id { get; set; }
    public string Nama { get; set; } = "";
    public long Budget { get; set; }

    public long TotalGaji(IEnumerable<Developer> semua, Developer dev) =>
        semua.Where(d => d.IdProyek == Id && d.Id != dev.Id).Sum(d => d.HitungGaji()) + dev.HitungGaji();

    public override string ToString() => Nama;
}
