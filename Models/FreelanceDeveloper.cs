namespace DevTracker.Models;

public class FreelanceDeveloper : Developer
{
    public override string Status => "Freelance";

    public override double HitungSkor() =>
        FiturSelesai == 0 ? 0 : Math.Max(0, 100 * (1 - 2.0 * JumlahBug / (3.0 * FiturSelesai)));

    public override long HitungGaji()
    {
        long tarif = HitungSkor() >= 80 ? 500_000 : HitungSkor() >= 50 ? 400_000 : 250_000;
        return tarif * FiturSelesai;
    }
}
