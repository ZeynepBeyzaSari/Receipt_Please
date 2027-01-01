/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class IlacFiyatBilgisi
{
    public string ilacAdi;
    public Sprite ilacGorseli;      // Market ekraninda gorunecek kutu resmi
    public int satisFiyati = 25;
    public int alisFiyati = 15;
    public int acilacagiGun = 1;    // 1 = Ilk gunden acik | 2 = 2. gunde acilir vb.
    public bool acikMi = true;
}

public class ParaVeIlacManager : MonoBehaviour
{
    [Header("Para ve Ceza Ayarlari")]
    public int mevcutPara = 100;
    public int yanlisSatisCezasi = 30;

    [Header("Ekran Para Gostergeleri")]
    public TextMeshProUGUI txtMevcutPara;
    public TextMeshProUGUI txtParaDegisimBildirimi;

    [Header("Tum Ilaclarin Fiyat ve Kilit Listesi")]
    public List<IlacFiyatBilgisi> ilacFiyatListesi = new List<IlacFiyatBilgisi>();

    private List<RafIlaci> sahnedekiRaflar = new List<RafIlaci>();
    private Coroutine bildirimCoroutine;

    private void Awake()
    {
        // Sahnedeki tum raf slotlarini baslangicta hafizaya al
        RafIlaci[] bulunanlar = FindObjectsOfType<RafIlaci>(true);
        sahnedekiRaflar.AddRange(bulunanlar);
    }

    private void Start()
    {
        ParaArayuzunuGuncelle();
        if (txtParaDegisimBildirimi != null)
            txtParaDegisimBildirimi.gameObject.SetActive(false);

        GunBaslangicKilitleriniGuncelle(1);
    }

    public void GunBaslangicKilitleriniGuncelle(int mevcutGun)
    {
        foreach (IlacFiyatBilgisi bilgi in ilacFiyatListesi)
        {
            if (mevcutGun >= bilgi.acilacagiGun)
            {
                bilgi.acikMi = true;
            }

            RafIlaci raf = RafBul(bilgi.ilacAdi);
            if (raf != null)
            {
                raf.gameObject.SetActive(bilgi.acikMi);
                if (bilgi.acikMi) raf.GorseliGuncelle();
            }
        }
    }

    public void IlacKilidiniAcVeStokEkle(string ilacAdi, int hediyeStok)
    {
        IlacFiyatBilgisi bilgi = KayitBul(ilacAdi);
        if (bilgi != null)
        {
            bilgi.acikMi = true;
        }

        RafIlaci raf = RafBul(ilacAdi);
        if (raf != null)
        {
            raf.gameObject.SetActive(true);
            raf.stok += hediyeStok;
            raf.GorseliGuncelle();
        }
    }

    public List<IlacFiyatBilgisi> AcikIlaclariGetir()
    {
        return ilacFiyatListesi.FindAll(x => x.acikMi);
    }

    public int RafStoguGetir(string ilacAdi)
    {
        RafIlaci raf = RafBul(ilacAdi);
        return raf != null ? raf.stok : 0;
    }

    public bool StokSatinAl(string ilacAdi, int adet = 1)
    {
        IlacFiyatBilgisi bilgi = KayitBul(ilacAdi);
        if (bilgi == null || !bilgi.acikMi) return false;

        int toplamTutar = bilgi.alisFiyati * adet;
        if (mevcutPara < toplamTutar) return false;

        mevcutPara -= toplamTutar;
        ParaArayuzunuGuncelle();

        RafIlaci raf = RafBul(ilacAdi);
        if (raf != null)
        {
            raf.gameObject.SetActive(true);
            raf.stok += adet;
            raf.GorseliGuncelle();
        }

        return true;
    }

    private IlacFiyatBilgisi KayitBul(string ilacAdi)
    {
        if (string.IsNullOrEmpty(ilacAdi)) return null;
        return ilacFiyatListesi.Find(x =>
            x.ilacAdi.Trim().Equals(ilacAdi.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
    }

    private RafIlaci RafBul(string ilacAdi)
    {
        if (string.IsNullOrEmpty(ilacAdi)) return null;
        return sahnedekiRaflar.Find(r =>
            r != null && !string.IsNullOrEmpty(r.ilacAdi) &&
            r.ilacAdi.Trim().Equals(ilacAdi.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
    }

    public int IlacSatisFiyatiGetir(string ilacAdi)
    {
        IlacFiyatBilgisi kayit = KayitBul(ilacAdi);
        return kayit != null ? kayit.satisFiyati : 0;
    }

    public void ParaKazan(int miktar)
    {
        mevcutPara += miktar;
        ParaArayuzunuGuncelle();
        BildirimGoster("+" + miktar + " ", new Color(0.1f, 0.75f, 0.2f));
    }

    public void CezaUygula()
    {
        mevcutPara -= yanlisSatisCezasi;
        ParaArayuzunuGuncelle();
        BildirimGoster("-" + yanlisSatisCezasi + " (Ceza!)", Color.red);
    }

    private void ParaArayuzunuGuncelle()
    {
        if (txtMevcutPara != null)
            txtMevcutPara.text = mevcutPara + " ";
    }

    private void BildirimGoster(string mesaj, Color renk)
    {
        if (txtParaDegisimBildirimi == null) return;

        if (bildirimCoroutine != null) StopCoroutine(bildirimCoroutine);
        bildirimCoroutine = StartCoroutine(BildirimAnimasyonu(mesaj, renk));
    }

    private IEnumerator BildirimAnimasyonu(string mesaj, Color renk)
    {
        txtParaDegisimBildirimi.gameObject.SetActive(true);
        txtParaDegisimBildirimi.text = mesaj;
        txtParaDegisimBildirimi.color = renk;

        yield return new WaitForSeconds(2.5f);

        txtParaDegisimBildirimi.gameObject.SetActive(false);
    }

    public List<IlacStokKaydi> TumIlacStoklariniGetir()
    {
        List<IlacStokKaydi> liste = new List<IlacStokKaydi>();

        foreach (IlacFiyatBilgisi bilgi in ilacFiyatListesi)
        {
            RafIlaci raf = RafBul(bilgi.ilacAdi);
            int guncelStok = raf != null ? raf.stok : 0;

            liste.Add(new IlacStokKaydi
            {
                ilacAdi = bilgi.ilacAdi,
                stok = guncelStok,
                acikMi = bilgi.acikMi
            });
        }

        return liste;
    }

    public void KayitliVerileriYukle(int kayitliPara, int kayitliGun, List<IlacStokKaydi> kayitliStoklar)
    {
        mevcutPara = kayitliPara;
        ParaArayuzunuGuncelle();

        if (kayitliStoklar != null)
        {
            foreach (IlacStokKaydi kayit in kayitliStoklar)
            {
                IlacFiyatBilgisi bilgi = KayitBul(kayit.ilacAdi);
                if (bilgi != null)
                {
                    bilgi.acikMi = kayit.acikMi;
                }

                RafIlaci raf = RafBul(kayit.ilacAdi);
                if (raf != null)
                {
                    raf.stok = kayit.stok;
                    raf.gameObject.SetActive(kayit.acikMi);
                    if (kayit.acikMi) raf.GorseliGuncelle();
                }
            }
        }

        GunBaslangicKilitleriniGuncelle(kayitliGun);
    }
}*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class IlacFiyatBilgisi
{
    public string ilacAdi;
    public Sprite ilacGorseli;      // Market ekraninda gorunecek kutu resmi
    public int satisFiyati = 25;
    public int alisFiyati = 15;
    public int acilacagiGun = 1;    // 1 = Ilk gunden acik | 2 = 2. gunde acilir vb.
    public bool acikMi = true;
}

public class ParaVeIlacManager : MonoBehaviour
{
    [Header("Para ve Ceza Ayarlari")]
    public int mevcutPara = 100;
    public int yanlisSatisCezasi = 30;

    [Header("Ekran Para Gostergeleri")]
    public TextMeshProUGUI txtMevcutPara;
    public TextMeshProUGUI txtParaDegisimBildirimi;

    [Header("Tum Ilaclarin Fiyat ve Kilit Listesi")]
    public List<IlacFiyatBilgisi> ilacFiyatListesi = new List<IlacFiyatBilgisi>();

    private List<RafIlaci> sahnedekiRaflar = new List<RafIlaci>();
    private Coroutine bildirimCoroutine;

    // Tutorial oncesi para ve stok yedegi
    private int yedekPara;
    private List<IlacStokKaydi> yedekStoklar = new List<IlacStokKaydi>();
    private bool yedekVar = false;

    private void Awake()
    {
        RafIlaci[] bulunanlar = FindObjectsOfType<RafIlaci>(true);
        sahnedekiRaflar.AddRange(bulunanlar);
    }

    private void Start()
    {
        ParaArayuzunuGuncelle();
        if (txtParaDegisimBildirimi != null)
            txtParaDegisimBildirimi.gameObject.SetActive(false);

        GunBaslangicKilitleriniGuncelle(1);
    }

    public void TutorialBaslangicYedegiAl()
    {
        yedekPara = mevcutPara;
        yedekStoklar = TumIlacStoklariniGetir();
        yedekVar = true;
    }

    public void TutorialBaslangicYedeginiGeriYukle()
    {
        if (!yedekVar) return;

        mevcutPara = yedekPara;
        ParaArayuzunuGuncelle();

        foreach (IlacStokKaydi kayit in yedekStoklar)
        {
            RafIlaci raf = RafBul(kayit.ilacAdi);
            if (raf != null)
            {
                raf.stok = kayit.stok;
                raf.GorseliGuncelle();
            }
        }

        yedekVar = false;
    }

    public void GunBaslangicKilitleriniGuncelle(int mevcutGun)
    {
        foreach (IlacFiyatBilgisi bilgi in ilacFiyatListesi)
        {
            if (mevcutGun >= bilgi.acilacagiGun)
            {
                bilgi.acikMi = true;
            }

            RafIlaci raf = RafBul(bilgi.ilacAdi);
            if (raf != null)
            {
                raf.gameObject.SetActive(bilgi.acikMi);
                if (bilgi.acikMi) raf.GorseliGuncelle();
            }
        }
    }

    public void IlacKilidiniAcVeStokEkle(string ilacAdi, int hediyeStok)
    {
        IlacFiyatBilgisi bilgi = KayitBul(ilacAdi);
        if (bilgi != null)
        {
            bilgi.acikMi = true;
        }

        RafIlaci raf = RafBul(ilacAdi);
        if (raf != null)
        {
            raf.gameObject.SetActive(true);
            raf.stok += hediyeStok;
            raf.GorseliGuncelle();
        }
    }

    public List<IlacFiyatBilgisi> AcikIlaclariGetir()
    {
        return ilacFiyatListesi.FindAll(x => x.acikMi);
    }

    public int RafStoguGetir(string ilacAdi)
    {
        RafIlaci raf = RafBul(ilacAdi);
        return raf != null ? raf.stok : 0;
    }

    public bool StokSatinAl(string ilacAdi, int adet = 1)
    {
        IlacFiyatBilgisi bilgi = KayitBul(ilacAdi);
        if (bilgi == null || !bilgi.acikMi) return false;

        int toplamTutar = bilgi.alisFiyati * adet;
        if (mevcutPara < toplamTutar) return false;

        mevcutPara -= toplamTutar;
        ParaArayuzunuGuncelle();

        RafIlaci raf = RafBul(ilacAdi);
        if (raf != null)
        {
            raf.gameObject.SetActive(true);
            raf.stok += adet;
            raf.GorseliGuncelle();
        }

        return true;
    }

    private IlacFiyatBilgisi KayitBul(string ilacAdi)
    {
        if (string.IsNullOrEmpty(ilacAdi)) return null;
        return ilacFiyatListesi.Find(x =>
            x.ilacAdi.Trim().Equals(ilacAdi.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
    }

    private RafIlaci RafBul(string ilacAdi)
    {
        if (string.IsNullOrEmpty(ilacAdi)) return null;
        return sahnedekiRaflar.Find(r =>
            r != null && !string.IsNullOrEmpty(r.ilacAdi) &&
            r.ilacAdi.Trim().Equals(ilacAdi.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
    }

    public int IlacSatisFiyatiGetir(string ilacAdi)
    {
        IlacFiyatBilgisi kayit = KayitBul(ilacAdi);
        return kayit != null ? kayit.satisFiyati : 0;
    }

    public void ParaKazan(int miktar)
    {
        mevcutPara += miktar;
        ParaArayuzunuGuncelle();
        BildirimGoster("+" + miktar + " ", new Color(0.1f, 0.75f, 0.2f));
    }

    public void CezaUygula()
    {
        mevcutPara -= yanlisSatisCezasi;
        ParaArayuzunuGuncelle();
        BildirimGoster("-" + yanlisSatisCezasi + " (Penalty!)", Color.red);
    }

    private void ParaArayuzunuGuncelle()
    {
        if (txtMevcutPara != null)
            txtMevcutPara.text = mevcutPara + " ";
    }

    private void BildirimGoster(string mesaj, Color renk)
    {
        if (txtParaDegisimBildirimi == null) return;

        if (bildirimCoroutine != null) StopCoroutine(bildirimCoroutine);
        bildirimCoroutine = StartCoroutine(BildirimAnimasyonu(mesaj, renk));
    }

    private IEnumerator BildirimAnimasyonu(string mesaj, Color renk)
    {
        txtParaDegisimBildirimi.gameObject.SetActive(true);
        txtParaDegisimBildirimi.text = mesaj;
        txtParaDegisimBildirimi.color = renk;

        yield return new WaitForSeconds(2.5f);

        txtParaDegisimBildirimi.gameObject.SetActive(false);
    }

    public List<IlacStokKaydi> TumIlacStoklariniGetir()
    {
        List<IlacStokKaydi> liste = new List<IlacStokKaydi>();

        foreach (IlacFiyatBilgisi bilgi in ilacFiyatListesi)
        {
            RafIlaci raf = RafBul(bilgi.ilacAdi);
            int guncelStok = raf != null ? raf.stok : 0;

            liste.Add(new IlacStokKaydi
            {
                ilacAdi = bilgi.ilacAdi,
                stok = guncelStok,
                acikMi = bilgi.acikMi
            });
        }

        // Fiyat listesinin dışındaki rafların da stoklarını sakla.
        foreach (var raf in sahnedekiRaflar)
        {
            if (raf == null || string.IsNullOrWhiteSpace(raf.ilacAdi) || KayitBul(raf.ilacAdi) != null) continue;
            liste.Add(new IlacStokKaydi
            {
                ilacAdi = raf.ilacAdi,
                stok = raf.stok,
                acikMi = raf.gameObject.activeSelf
            });
        }
        return liste;
    }

    public void KayitliVerileriYukle(int kayitliPara, int kayitliGun, List<IlacStokKaydi> kayitliStoklar)
    {
        mevcutPara = kayitliPara;
        ParaArayuzunuGuncelle();

        if (kayitliStoklar != null)
        {
            foreach (IlacStokKaydi kayit in kayitliStoklar)
            {
                IlacFiyatBilgisi bilgi = KayitBul(kayit.ilacAdi);
                if (bilgi != null)
                {
                    bilgi.acikMi = kayit.acikMi;
                }

                RafIlaci raf = RafBul(kayit.ilacAdi);
                if (raf != null)
                {
                    raf.stok = kayit.stok;
                    raf.gameObject.SetActive(kayit.acikMi);
                    if (kayit.acikMi) raf.GorseliGuncelle();
                }
            }
        }

        GunBaslangicKilitleriniGuncelle(kayitliGun);
    }
}