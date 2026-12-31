using System.Collections.Generic;
using UnityEngine;

public enum TutorialBeklenenEylem
{
    SadeceDevamButonu,
    BilgisayariAc,
    KimlikSekmesiAc,
    ReceteSekmesiAc,
    MusteriyeTikla,
    SoruSor,
    RaftanIlacSec,
    YesilSatTusunaBas,
    TutorialBitir,
    KimlikDogrula,
    ReceteSorgula
}

[System.Serializable]
public class TutorialAdimi
{
    public string adimNotu;
    [TextArea(2, 5)]
    public string diyalogMetni;
    public bool devamButonuGoster = true;
    public string devamButonMetni = "Next";
    public TutorialBeklenenEylem beklenenEylem = TutorialBeklenenEylem.SadeceDevamButonu;

    [Header("Ilac Secimi Kontrolu (Bos birakilirsa her ilac kabul edilir)")]
    public string beklenenIlacAdi;

    [Header("Mudur Ozel Animasyonu")]
    public string animasyonTriggerAdi; // Orn: "IsaretEtPC", "IsaretEtRaf", "ElSalla"

    [Header("Sari Yanip Sonecek Objeler")]
    public List<GameObject> parlayacakObjeler = new List<GameObject>();
    public bool masadakiKimligiParlat = false;
    public bool masadakiReceteyiParlat = false;

    [Header("Bu Adima Gelince Evrak Ver")]
    public bool evraklariMasayaVer = false;

    [Header("Masa Tuslari Kilidi")]
    public bool yesilSatAcik = false;
    public bool kirmiziSatmaAcik = false;
}

// Run after SaveManager and the normal day setup.
[DefaultExecutionOrder(100)]
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("Yoneticiler")]
    public TimeManager timeManager;
    public CustomerManager customerManager;
    public DialogueManager dialogueManager;
    public ParaVeIlacManager paraVeIlacManager;
    public PCPowerController pcPowerController;

    [Header("Mudur Senaryosu ve Adimlar")]
    public MusteriSenaryosu mudurSenaryosu;
    public List<TutorialAdimi> adimlar = new List<TutorialAdimi>();

    [Header("Egitim Ayarlari")]
    public bool tutorialSonrasiStokVeParaSifirlansin = true;
    public Color sariParlamaRengi = new Color(1f, 0.9f, 0.1f, 1f);
    public float parlamaHizi = 3.5f;

    [Header("Anlik Durum")]
    public bool tutorialAktif = false;
    public bool tutorialTamamlandi = false;

    private int aktifAdimIndex = -1;
    private bool soruCevabiBekleniyor = false;
    private List<TutorialParlamaEfekti> aktifParlamalar = new List<TutorialParlamaEfekti>();

    public ReceteVerisi denemeRecetesi;
    public RafIlaci denemeRafi;
    public Sprite[] goz, konusma, sag, asagi;
    private bool ayriliyor;
    private Coroutine animasyon;
    private Camera oyunKamerasi;
    private float eskiBoyut;

    // PC tabs are world-space controls near the left edge of a 16:9 desk.
    private void LateUpdate()
    {
        if (tutorialAktif && oyunKamerasi != null)
            oyunKamerasi.orthographicSize = eskiBoyut * Mathf.Max(1f, (16f / 9f) / oyunKamerasi.aspect);
    }

    private System.Collections.IEnumerator TilkiyiOynat(Sprite[] kareler, float[] sureler)
    {
        var hedef = customerManager.customerSprite;
        var resim = hedef.GetComponent<UnityEngine.UI.Image>();
        var sprite = hedef.GetComponent<SpriteRenderer>();
        for (int i = 0; tutorialAktif && kareler.Length > 0; i = (i + 1) % kareler.Length)
        {
            if (resim) resim.sprite = kareler[i];
            if (sprite) sprite.sprite = kareler[i];
            yield return new WaitForSecondsRealtime(sureler[i % sureler.Length]);
        }
    }

    public void Konusma(bool aktif)
    {
        if (!tutorialAktif || ayriliyor || mudurSenaryosu.ozelAnimator != null) return;
        if (animasyon != null) StopCoroutine(animasyon);
        string hareket = aktifAdimIndex >= 0 ? adimlar[aktifAdimIndex].animasyonTriggerAdi : "";
        if (aktif)
            animasyon = StartCoroutine(TilkiyiOynat(konusma, new float[]{.13f,.085f,.125f,.08f,.12f,.08f,.11f,.09f}));
        else if (hareket == "Right" || hareket == "Down")
            animasyon = StartCoroutine(TilkiyiOynat(hareket == "Right" ? sag : asagi,
                new float[]{.55f,.055f,.06f,.065f,.08f,.2f,.115f,.165f,.55f,.07f,.065f,.06f}));
        else
            animasyon = StartCoroutine(TilkiyiOynat(goz, new float[]{2.55f,.055f,.105f,.065f}));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (timeManager == null) timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        if (customerManager == null) customerManager = FindFirstObjectByType<CustomerManager>(FindObjectsInactive.Include);
        if (dialogueManager == null) dialogueManager = FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        if (paraVeIlacManager == null) paraVeIlacManager = FindFirstObjectByType<ParaVeIlacManager>(FindObjectsInactive.Include);
        if (pcPowerController == null) pcPowerController = FindFirstObjectByType<PCPowerController>(FindObjectsInactive.Include);

        if (!tutorialTamamlandi && timeManager.mevcutGun == 1) TutorialiBaslat();
    }

    public void TutorialiBaslat()
    {
        if (tutorialAktif) return;

        if (tutorialTamamlandi || adimlar == null || adimlar.Count == 0) return;

        oyunKamerasi = Camera.main;
        if (oyunKamerasi != null) eskiBoyut = oyunKamerasi.orthographicSize;
        tutorialAktif = true;
        customerManager.kimlikKarsilastirmaManager.DenemeKaydi(mudurSenaryosu.kimlikVerisi, true);
        customerManager.receteSorguManager.receteListesi.Add(denemeRecetesi);
        aktifAdimIndex = -1;
        soruCevabiBekleniyor = false;

        if (tutorialSonrasiStokVeParaSifirlansin && paraVeIlacManager != null)
        {
            paraVeIlacManager.TutorialBaslangicYedegiAl();
        }

        denemeRafi.stok = Mathf.Max(1, denemeRafi.stok);
        denemeRafi.GorseliGuncelle();
        if (timeManager != null)
        {
            timeManager.TutorialModunuAyarla(true);
        }

        if (customerManager != null)
        {
            customerManager.TutorialMasaButonKilitAyarla(false, false);
            customerManager.BildirimGuncelle("");
            customerManager.TutorialMudurunuGetir(mudurSenaryosu, () =>
            {
                SonrakiAdimaGec();
            });
        }
    }

    // Test veya oyuncu icin "Egitimi Gec" butonuna baglanabilir
    public void TutorialiAtla()
    {
        if (!tutorialAktif) return;
        TutorialiBitir();
    }

    private void SonrakiAdimaGec()
    {
        AktifParlamalariDurdur();
        soruCevabiBekleniyor = false;
        aktifAdimIndex++;

        if (aktifAdimIndex >= adimlar.Count)
        {
            TutorialiBitir();
            return;
        }

        TutorialAdimi adim = adimlar[aktifAdimIndex];

        if (adim.evraklariMasayaVer && customerManager != null)
        {
            customerManager.TutorialEvraklariniKoy(mudurSenaryosu);
        }

        if (customerManager != null)
        {
            customerManager.TutorialMasaButonKilitAyarla(adim.yesilSatAcik, adim.kirmiziSatmaAcik);
            customerManager.TutorialAnimasyonTetikle(adim.animasyonTriggerAdi);
        }

        var tabs = timeManager.tabController;
        tabs.btnKimlik.interactable = BeklenenEylemMi(TutorialBeklenenEylem.KimlikSekmesiAc);
        tabs.btnRecete.interactable = BeklenenEylemMi(TutorialBeklenenEylem.ReceteSekmesiAc);
        customerManager.kimlikKarsilastirmaManager.btnIncele.interactable = BeklenenEylemMi(TutorialBeklenenEylem.KimlikDogrula);
        ParlamalariBaslat(adim);

        if (dialogueManager != null)
        {
            if (adim.devamButonuGoster)
            {
                string btnYazi = string.IsNullOrEmpty(adim.devamButonMetni) ? "Next" : adim.devamButonMetni;
                dialogueManager.TutorialMesajiGoster(adim.diyalogMetni, btnYazi, () =>
                {
                    if (adim.beklenenEylem == TutorialBeklenenEylem.TutorialBitir)
                        TutorialiBitir();
                    else
                        SonrakiAdimaGec();
                });
            }
            else
            {
                dialogueManager.TutorialMesajiGoster(adim.diyalogMetni, null, null);
            }
        }
    }

    public bool BeklenenEylemMi(TutorialBeklenenEylem eylem)
    {
        if (!tutorialAktif || ayriliyor || aktifAdimIndex < 0 || aktifAdimIndex >= adimlar.Count)
            return false;

        return adimlar[aktifAdimIndex].beklenenEylem == eylem;
    }

    public bool OlayBildir(TutorialBeklenenEylem eylem, string secilenIlacAdi = null)
    {
        if (!BeklenenEylemMi(eylem)) return false;

        if (eylem == TutorialBeklenenEylem.RaftanIlacSec)
        {
            string hedefIlac = adimlar[aktifAdimIndex].beklenenIlacAdi;
            if (!string.IsNullOrEmpty(hedefIlac))
            {
                if (string.IsNullOrEmpty(secilenIlacAdi) ||
                    !secilenIlacAdi.Trim().Equals(hedefIlac.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
        }

        AktifParlamalariDurdur();

        if (eylem == TutorialBeklenenEylem.TutorialBitir)
            TutorialiBitir();
        else
            SonrakiAdimaGec();

        return true;
    }

    public void SoruSecildiBildir()
    {
        if (!BeklenenEylemMi(TutorialBeklenenEylem.SoruSor)) return;

        AktifParlamalariDurdur();
        soruCevabiBekleniyor = true;
    }

    public void CevapDiyaloguKapandi()
    {
        if (tutorialAktif && soruCevabiBekleniyor)
        {
            soruCevabiBekleniyor = false;
            SonrakiAdimaGec();
        }
    }

    private void TutorialiBitir()
    {
        AktifParlamalariDurdur();
        soruCevabiBekleniyor = false;
        if (ayriliyor) return;
        ayriliyor = true;
        if (animasyon != null) StopCoroutine(animasyon);
        customerManager.kimlikKarsilastirmaManager.DenemeKaydi(mudurSenaryosu.kimlikVerisi, false);
        customerManager.receteSorguManager.DenemeyiTemizle(denemeRecetesi);

        if (dialogueManager != null)
            dialogueManager.TutorialMesajiniKapat();

        if (customerManager != null)
        {
            customerManager.TutorialMudurunuGonder(() =>
            {
                GercekGunuBaslat();
            });
        }
        else
        {
            GercekGunuBaslat();
        }
    }

    private void GercekGunuBaslat()
    {
        if (tutorialSonrasiStokVeParaSifirlansin && paraVeIlacManager != null)
        {
            paraVeIlacManager.TutorialBaslangicYedeginiGeriYukle();
        }

        if (timeManager != null)
        {
            timeManager.TutorialModunuAyarla(false);
        }

        if (ayriliyor)
        {
            if (oyunKamerasi != null) oyunKamerasi.orthographicSize = eskiBoyut;
            tutorialAktif = false;
            ayriliyor = false;
            tutorialTamamlandi = true;
            FindFirstObjectByType<SaveManager>().OyunuKaydet();
        }

        int gun = timeManager != null ? timeManager.mevcutGun : 1;

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(gun);
        }

        // Eger oyuncu PC'yi tutorial sirasinda actiysa mesaiyi hemen baslat ve ilk musteriyi cagir
        bool pcAcik = (pcPowerController == null) || pcPowerController.AcikMi();
        if (pcAcik)
        {
            if (timeManager != null)
                timeManager.MesaiyiBaslat();

            if (customerManager != null)
                customerManager.IlkMusteriyiGetir();
        }
        else if (customerManager != null && pcPowerController != null)
        {
            customerManager.BildirimGuncelle(pcPowerController.baslangicMesaji);
        }
    }

    private void ParlamalariBaslat(TutorialAdimi adim)
    {
        if (adim.beklenenEylem == TutorialBeklenenEylem.RaftanIlacSec)
            ObjeParlat(denemeRafi.gameObject);
        if (adim.parlayacakObjeler != null)
        {
            foreach (GameObject obj in adim.parlayacakObjeler)
            {
                ObjeParlat(obj);
            }
        }

        if (adim.masadakiKimligiParlat && customerManager != null)
            ObjeParlat(customerManager.AktifKimlikObjesiniGetir());

        if (adim.masadakiReceteyiParlat && customerManager != null)
            ObjeParlat(customerManager.AktifReceteObjesiniGetir());
    }

    private void ObjeParlat(GameObject hedef)
    {
        if (hedef == null) return;

        TutorialParlamaEfekti efekt = hedef.GetComponent<TutorialParlamaEfekti>();
        if (efekt == null) efekt = hedef.AddComponent<TutorialParlamaEfekti>();

        efekt.ParlamayiBaslat(sariParlamaRengi, parlamaHizi);
        aktifParlamalar.Add(efekt);
    }

    private void AktifParlamalariDurdur()
    {
        foreach (TutorialParlamaEfekti efekt in aktifParlamalar)
        {
            if (efekt != null) efekt.ParlamayiDurdur();
        }
        aktifParlamalar.Clear();
    }

    // Gerekirse UI Button On Click () uzerinden dogrudan baglanabilir
    public void Buton_BilgisayariAc() { OlayBildir(TutorialBeklenenEylem.BilgisayariAc); }
    public void Buton_KimlikSekmesiAc() { OlayBildir(TutorialBeklenenEylem.KimlikSekmesiAc); }
    public void Buton_ReceteSekmesiAc() { OlayBildir(TutorialBeklenenEylem.ReceteSekmesiAc); }
}