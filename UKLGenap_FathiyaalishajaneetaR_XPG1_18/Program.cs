using System;
using System.Collections.Generic;


List<Stand> data_stand = new List<Stand>()
{
    new StandOutdoor("Outdoor-1", 400000),
    new StandOutdoor("Outdoor-2", 500000),
    new StandIndoor("Indoor-1", 700000),
    new StandIndoor("Indoor-2", 800000),
    new StandPremium("Premium-1", 1800000),
    new StandPremium("Premium-2", 2000000)
};

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Moklet Expo Management Center ===");
    Console.WriteLine("\nDaftar Stand");

    foreach (var ds in data_stand)
    {
        ds.DisplayInfo();
    }

    Console.WriteLine("\n\n1. Sewa Stand");
    Console.WriteLine("2. Akhiri Sewa Stand");
    Console.WriteLine("3. Keluar");

    Console.Write("\nPilih Menu: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("\nMasukkan nama stand: ");
        string namaStand = Console.ReadLine();

        var cariStand = data_stand.FirstOrDefault(
            s => string.Equals(
                s.NamaStand,
                namaStand,
                StringComparison.OrdinalIgnoreCase));

        if (cariStand == null)
        {
            Console.WriteLine("\nStand tidak ditemukan.");
        }
        else if (cariStand.IsAvailable)
        {
            Console.Write("Masukkan jumlah hari: ");

            if (int.TryParse(Console.ReadLine(), out int hari))
            {
                double totalSewa = cariStand.HitungTotal(hari);

                Console.WriteLine($"\nTotal biaya : Rp {totalSewa:N0}");
                Console.WriteLine(
                    $"Stand {cariStand.NamaStand} berhasil disewakan selama {hari} hari.");

                cariStand.UbahStatus();
            }
            else
            {
                Console.WriteLine("\nJumlah hari tidak valid.");
            }
        }
        else
        {
            Console.WriteLine("\nStand sedang tidak tersedia.");
        }
    }
    else if (pilihan == "2")
    {
        Console.WriteLine("\nDaftar Stand yang Sedang Disewakan");

        bool adaStandDisewa = false;

        foreach (var ds in data_stand)
        {
            if (!ds.IsAvailable)
            {
                ds.DisplayInfo();
                adaStandDisewa = true;
            }
        }

        if (!adaStandDisewa)
        {
            Console.WriteLine("\nBelum ada stand yang disewa.");
        }
        else
        {
            Console.Write("\n\nMasukkan nama stand: ");
            string namaStand = Console.ReadLine();

            var cariStand = data_stand.FirstOrDefault(
                s => string.Equals(
                    s.NamaStand,
                    namaStand,
                    StringComparison.OrdinalIgnoreCase));

            if (cariStand == null)
            {
                Console.WriteLine("\nStand tidak ditemukan.");
            }
            else if (!cariStand.IsAvailable)
            {
                Console.WriteLine(
                    $"\nStand ditemukan: {cariStand.NamaStand} | Rp {cariStand.HargaSewaPerHari:N0} / hari");

                cariStand.UbahStatus();

                Console.WriteLine(
                    $"\nSewa stand {cariStand.NamaStand} berhasil diakhiri.");
            }
            else
            {
                Console.WriteLine("\nStand belum disewa.");
            }
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTerima kasih...");
        Console.WriteLine("Tekan ENTER untuk keluar.");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan tidak valid.");
    }

    Console.WriteLine("\nTekan ENTER untuk melanjutkan...");
    Console.ReadLine();
}

class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _isAvailable;

    public Stand(string namaStand, double hargaSewaPerHari)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _isAvailable = true;
    }

    public string NamaStand
    {
        get { return _namaStand; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _namaStand = value;
            }
        }
    }

    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value > 0)
            {
                _hargaSewaPerHari = value;
            }
        }
    }

    public bool IsAvailable
    {
        get { return _isAvailable; }
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine(
            $"{_namaStand} | Rp {_hargaSewaPerHari:N0} / hari | {(_isAvailable ? "Tersedia" : "Tidak tersedia")}");
    }

    public void UbahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
    }
}

class StandOutdoor : Stand
{
    private double _biayaTenda;

    public StandOutdoor(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari)
    {
        _biayaTenda = 50000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari)
               + (_biayaTenda * jumlahHari);
    }
}

class StandIndoor : Stand
{
    private double _biayaListrik;

    public StandIndoor(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari)
    {
        _biayaListrik = 100000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari)
               + (_biayaListrik * jumlahHari);
    }
}

class StandPremium : Stand
{
    private double _biayaKeamanan;

    public StandPremium(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari)
    {
        _biayaKeamanan = 300000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari)
               + (_biayaKeamanan * jumlahHari);
    }
}