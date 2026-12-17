using Avalonia.Controls;
using DevTracker.Data;
using DevTracker.Models;

namespace DevTracker;

public partial class MainWindow : Window
{
    private readonly DeveloperRepository _repo = new();
    private List<Proyek> _proyek = new();
    private Developer? _dipilih;

    public MainWindow()
    {
        InitializeComponent();
        CmbStatus.ItemsSource = new[] { "Fulltime", "Freelance" };
        BtnInsert.Click += (_, _) => Proses(() => _repo.Insert(BacaForm()), "ditambahkan");
        BtnUpdate.Click += (_, _) => Proses(() => _repo.Update(BacaForm(Terpilih().Id)), "diupdate");
        BtnDelete.Click += (_, _) => Proses(() => _repo.Delete(Terpilih().Id), "dihapus");
        BtnClear.Click += (_, _) => Kosongkan();
        DgDeveloper.SelectionChanged += (_, _) => IsiForm();
        Proses(() => CmbProyek.ItemsSource = _proyek = ProyekRepository.GetAll(), "dimuat");
    }

    private void Proses(Action aksi, string pesan)
    {
        try
        {
            aksi();
            DgDeveloper.ItemsSource = _repo.GetAll();
            Kosongkan();
            TxtStatus.Text = $"Data berhasil {pesan}.";
        }
        catch (Exception ex)
        {
            TxtStatus.Text = "Gagal: " + ex.Message;
        }
    }

    private Developer Terpilih() =>
        _dipilih ?? throw new InvalidOperationException("Pilih data di tabel terlebih dahulu.");

    private Developer BacaForm(int id = 0)
    {
        if (CmbProyek.SelectedItem is not Proyek proyek) throw new ArgumentException("Pilih proyek.");
        if (CmbStatus.SelectedItem is not string status) throw new ArgumentException("Pilih status kontrak.");
        if (!int.TryParse(TxtFitur.Text, out int fitur) || !int.TryParse(TxtBug.Text, out int bug))
            throw new ArgumentException("Fitur selesai dan jumlah bug harus angka.");

        var dev = Developer.Buat(status);
        dev.Id = id;
        dev.Nama = TxtNama.Text ?? "";
        dev.IdProyek = proyek.Id;
        dev.FiturSelesai = fitur;
        dev.JumlahBug = bug;
        if (proyek.TotalGaji(DgDeveloper.ItemsSource!.Cast<Developer>(), dev) > proyek.Budget)
            throw new InvalidOperationException($"Proyek {proyek.Nama} akan underbudget.");
        return dev;
    }

    private void IsiForm()
    {
        _dipilih = DgDeveloper.SelectedItem as Developer;
        if (_dipilih is null) return;
        TxtNama.Text = _dipilih.Nama;
        CmbProyek.SelectedItem = _proyek.Find(p => p.Id == _dipilih.IdProyek);
        CmbStatus.SelectedItem = _dipilih.Status;
        TxtFitur.Text = _dipilih.FiturSelesai.ToString();
        TxtBug.Text = _dipilih.JumlahBug.ToString();
    }

    private void Kosongkan()
    {
        DgDeveloper.SelectedItem = null;
        _dipilih = null;
        TxtNama.Text = TxtFitur.Text = TxtBug.Text = "";
        CmbProyek.SelectedItem = CmbStatus.SelectedItem = null;
    }
}
