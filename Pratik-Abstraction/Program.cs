using System;

namespace CalisanlarApp
{
    // Abstract base class
    abstract class Calisan
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Departman { get; set; }

        // Ortak metot: Ad + Soyad bilgisi
        public void BilgiYazdir()
        {
            Console.WriteLine($"{Ad} {Soyad} - Departman: {Departman}");
        }

        // Abstract metot -> alt sınıflar bunu override etmek zorunda
        public abstract void Gorev();
    }

    // Yazılım Geliştirici sınıfı
    class YazilimGelisitirici : Calisan
    {
        public override void Gorev()
        {
            Console.WriteLine("Yazılım geliştirici olarak çalışıyorum.");
        }
    }

    // Proje Yöneticisi sınıfı
    class ProjeYoneticisi : Calisan
    {
        public override void Gorev()
        {
            Console.WriteLine("Proje yöneticisi olarak çalışıyorum.");
        }
    }

    // Satış Temsilcisi sınıfı
    class SatisTemsilcisi : Calisan
    {
        public override void Gorev()
        {
            Console.WriteLine("Satış temsilcisi olarak çalışıyorum.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Çalışan nesneleri oluşturma
            Calisan yazilimci = new YazilimGelisitirici { Ad = "Ahmet", Soyad = "Yılmaz", Departman = "Yazılım" };
            Calisan yonetici = new ProjeYoneticisi { Ad = "Hasan", Soyad = "Çıldırmış", Departman = "Proje Yönetimi" };
            Calisan satici = new SatisTemsilcisi { Ad = "Ayşe", Soyad = "Demir", Departman = "Satış" };

            // Bilgiler + Görev çağrısı
            yazilimci.BilgiYazdir();
            yazilimci.Gorev();

            Console.WriteLine();

            yonetici.BilgiYazdir();
            yonetici.Gorev();

            Console.WriteLine();

            satici.BilgiYazdir();
            satici.Gorev();

            Console.ReadLine();
        }
    }
}