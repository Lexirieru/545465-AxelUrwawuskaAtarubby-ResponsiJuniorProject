namespace DevTracker.Models;

public class FulltimeDeveloper : Developer
{
    public override string Status => "Fulltime";

    public override double HitungSkor() => Math.Max(0, 10 * FiturSelesai - 5 * JumlahBug);

    public override long HitungGaji() => 5_000_000 + (long)HitungSkor() * 20_000;
}
