using System;
using System.Collections.Generic;

class Ekipman  // 1.sınıf ekipman sınıfı.
{
    private string kod, ad;
    private bool bakimda;
    private Uye mevcutKullanici;
    private List<Uye> oncekiKullanicilar = new();

    public Ekipman(string kod, string ad)
    {
        this.kod = kod;
        this.ad = ad;
        this.bakimda = false;
    }

    public string Kod { get { return kod; } }
    public string Ad { get { return ad; } }

    public bool MusaitMi() => !bakimda && mevcutKullanici == null;

    public void BakimaAl() => bakimda = true;
    public void BakimdanCikar() => bakimda = false;

    public virtual bool OduncVer(Uye u)
    {
        if (!MusaitMi()) return false;
        mevcutKullanici = u;
        return true;
    }

    public bool IadeEt()
    {
        if (mevcutKullanici == null) return false;

        // iade eden kullanıcıyı önceki kullanıcılara ekle
        if (!oncekiKullanicilar.Contains(mevcutKullanici))
            oncekiKullanicilar.Add(mevcutKullanici);

        mevcutKullanici = null;
        return true;
    }

    public string MevcutKullanici() => mevcutKullanici?.Ad ?? "-";

    public string OncekiKullanicilar()
    {
        if (oncekiKullanicilar.Count == 0) return "Yok";

        // iade sırasını koruyarak benzersiz liste
        var liste = new List<string>();
        foreach (var u in oncekiKullanicilar)
        {
            if (!liste.Contains(u.Ad))
                liste.Add(u.Ad);
        }
        return string.Join(", ", liste);
    }
}

class ElektrikliEkipman : Ekipman  // 2.sınıfı özgünlük için kullandım testere gibi tehlikeli elektrikli ekipmanlar için ustalıkbelgesini zorunlu tuttum.
{
    private bool ustalikBelgesiGerekli;

    public ElektrikliEkipman(string kod, string ad, bool belgeGerekli)
        : base(kod, ad)
    {
        ustalikBelgesiGerekli = belgeGerekli;
    }

    public override bool OduncVer(Uye u)
    {
        if (ustalikBelgesiGerekli && !u.UstalikBelgesiVar)
        {
            Console.WriteLine($"{u.Ad} için ustalık belgesi yok, ekipman verilemez.");
            return false;
        }
        return base.OduncVer(u);
    }
}


class Uye // 3.sınıfı atölye üyeleri için oluşturdum.
{
    private string id, ad;
    private bool ustalikBelgesiVar;

    public Uye(string id, string ad, bool ustalikBelgesiVar = false)
    {
        this.id = id;
        this.ad = ad;
        this.ustalikBelgesiVar = ustalikBelgesiVar;
    }

    public string Id { get { return id; } }
    public string Ad { get { return ad; } }
    public bool UstalikBelgesiVar { get { return ustalikBelgesiVar; } }
}


class Rezervasyon // 4.sınıfı rezervasyon için oluşturdum hangi ekipmanı hangi üye ne zaman almış görmek için.
{
    private Ekipman ekipman;
    private Uye uye;
    private DateTime tarih;

    public Rezervasyon(Ekipman e, Uye u)
    {
        ekipman = e;
        uye = u;
        tarih = DateTime.Now;
    }

    public bool Gercekles() => ekipman.OduncVer(uye);

    public void IadeEt() => ekipman.IadeEt();

    public override string ToString() => $"{ekipman.Ad} -> {uye.Ad} ({tarih})";
}

class RezervasyonYonetici // Bu sınıfı sisteme yeni üye eklemek veya ekipman eklemek , verilen ekipmanın iadesi vb. işlemler için oluşturdum.
{
    private List<Ekipman> ekipmanlar = new();
    private List<Uye> uyeler = new();
    private List<Rezervasyon> rezervasyonlar = new();

    public void EkipmanEkle(Ekipman e) => ekipmanlar.Add(e);
    public void UyeEkle(Uye u) => uyeler.Add(u);

    public bool RezervasyonYap(string ekipmanKod, string uyeId)
    {
        var e = ekipmanlar.Find(x => x.Kod == ekipmanKod);
        var u = uyeler.Find(x => x.Id == uyeId);
        if (e == null || u == null) return false;

        Rezervasyon r = new Rezervasyon(e, u);
        bool basarili = r.Gercekles();
        if (basarili) rezervasyonlar.Add(r);
        return basarili;
    }

    public bool IadeAl(string ekipmanKod)
    {
        var r = rezervasyonlar.FindLast(x => x.ToString().Contains(ekipmanKod));
        if (r == null) return false;
        r.IadeEt();
        return true;
    }

    public void Listele()
    {
        Console.WriteLine("\n=== Ekipman Listesi ===");
        foreach (var e in ekipmanlar)
            Console.WriteLine($"{e.Kod} - {e.Ad} | Musait: {e.MusaitMi()} | Mevcut: {e.MevcutKullanici()} | Önceki: {e.OncekiKullanicilar()}");
    }
}
class Program
{
    static void Main()
    {
        var yonetici = new RezervasyonYonetici();

        // Mevcut Üyeler
        yonetici.UyeEkle(new Uye("U1", "Umut", true));
        yonetici.UyeEkle(new Uye("U2", "Büşra", false));
        yonetici.UyeEkle(new Uye("U3", "Ahmet", true));
        yonetici.UyeEkle(new Uye("U4", "Mehmet", true));

        // Ekipmanlar
        yonetici.EkipmanEkle(new Ekipman("E1", "Tornavida"));
        yonetici.EkipmanEkle(new ElektrikliEkipman("E2", "Testere", true));

        //  Yapılan rezervasyonlar
        yonetici.RezervasyonYap("E1", "U2"); // Büşra Tornavida aldı
        yonetici.RezervasyonYap("E1", "U1"); // Umut Tornavida aldı
        yonetici.RezervasyonYap("E2", "U3"); // Ahmet Testere aldı
        yonetici.RezervasyonYap("E2", "U4"); // Mehmet Testere aldı

        yonetici.Listele();

        // İadeler
        yonetici.IadeAl("E1"); // Büşra iade etti
        yonetici.IadeAl("E1"); // Umut iade etti
        yonetici.IadeAl("E2"); // Ahmet iade etti
        yonetici.IadeAl("E2"); // Mehmet iade etti

        yonetici.Listele();
    }
}
