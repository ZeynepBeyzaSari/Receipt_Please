/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu; // Inspector'da ayirt etmek icin (Orn: "1. Musteri - Sahte Kimlik")
    public Sprite musteriGorseli; // Bos birakilirsa mevcut sprite kullanilir
    public VatandasKaydi kimlikVerisi; // Masaya atilacak kimlikteki bilgiler
    public DialogueNode ilkDiyalog; // Musteri geldiginde baslayacak konusma
    public DialogueNode soruDiyalogu; // Inceleme sirasinda musteriye tiklanip soru sorulursa acilacak konusma
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Sirali Musteri Listesi")]
    public List<MusteriSenaryosu> musteriListesi = new List<MusteriSenaryosu>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public DialogueNode ilkDiyalogDosyasi; // Liste bos ise yedek olarak kullanilir

    [Header("Musteriye Tiklayinca Acilan Karar Paneli")]
    public GameObject kararPaneli;
    public Button btnSoruSor;
    public Button btnSat;
    public Button btnSatma;
    public Button btnYenidenGozdenGecir;
    public TextMeshProUGUI txtSatButonu;
    public TextMeshProUGUI txtKararBilgi;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;
    private bool satisOnayBekliyor = false;

    void Start()
    {
        if (customerSprite != null)
            customerSprite.SetActive(false);

        if (kararPaneli != null)
            kararPaneli.SetActive(false);

        ButonlariBagla();
    }

    void ButonlariBagla()
    {
        if (btnSoruSor != null)
        {
            btnSoruSor.onClick.RemoveAllListeners();
            btnSoruSor.onClick.AddListener(TekrarSoruSor);
        }

        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnYenidenGozdenGecir != null)
        {
            btnYenidenGozdenGecir.onClick.RemoveAllListeners();
            btnYenidenGozdenGecir.onClick.AddListener(YenidenGozdenGecirSecildi);
        }
    }

    void Update()
    {
        // Sahne bosken Space tusuna basildiginda siradaki musteriyi cagir
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            SiradakiMusteriyiCagir();
        }
    }

    public void SiradakiMusteriyiCagir()
    {
        if (musteriListesi.Count > 0 && aktifMusteriIndex >= musteriListesi.Count)
        {
            Debug.Log("Gun sonu: Tum musteriler tamamlandi!");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        // 1. Eski evraklari ve panelleri temizle
        EvraklariTemizle();
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        musteriSahnede = true;

        // 2. Aktif musteri verisini al
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        // 3. Sol ustteki musteri gorselini ayarla ve goster
        if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }
            customerSprite.SetActive(true);
        }

        // 4. Konusmayi baslat
        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        if (dialogueManager != null && baslangicNode != null)
        {
            dialogueManager.StartDialogue(baslangicNode);
        }
    }

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        if (musteriListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < musteriListesi.Count)
        {
            return musteriListesi[aktifMusteriIndex];
        }
        return null;
    }

    // Diyalogdaki "EvrakFirlat" tetikleyicisi burayi calistirir
    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            // Yeni uretilen kimlik kartini doldur ve karsilastirma yoneticisine bagla
            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                VatandasKaydi veri = (aktifSenaryo != null) ? aktifSenaryo.kimlikVerisi : null;
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, veri);
            }
        }

        if (recetePrefab != null && receteSpawnPoint != null)
        {
            currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));
        }
    }

    // Musteriye tiklandiginda (CustomerClickHandler tarafindan) cagirilir
    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        // Soru sor butonu sadece o musteri icin soru diyalogu tanimliysa gorunsun
        if (btnSoruSor != null)
        {
            bool soruVar = (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null);
            btnSoruSor.gameObject.SetActive(soruVar);
        }

        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");
        if (txtKararBilgi != null) txtKararBilgi.text = "Musteri ile ne yapmak istiyorsun?";

        if (kararPaneli != null)
            kararPaneli.SetActive(true);
    }

    public void TekrarSoruSor()
    {
        if (kararPaneli != null) kararPaneli.SetActive(false);

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(aktifSenaryo.soruDiyalogu);
        }
    }

    public void YenidenGozdenGecirSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");

        if (kararPaneli != null)
            kararPaneli.SetActive(false);
    }

    public void SatmaSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    public void SatButonunaBasildi()
    {
        if (!satisOnayBekliyor)
        {
            // 1. ASAMA: Raflari secilebilir yap
            satisOnayBekliyor = true;
            RafIlaci.SatisModunuAc();
            SatButonMetniniGuncelle("Sat (Onayla)");
            if (txtKararBilgi != null)
                txtKararBilgi.text = "Raftan verilecek ilaclari secip tekrar Sat'a bas.";
        }
        else
        {
            // 2. ASAMA: Secili (parlak) ilaclari sat ve stoktan dus
            if (RafIlaci.seciliIlaclar.Count == 0)
            {
                if (txtKararBilgi != null)
                    txtKararBilgi.text = "Once raftan en az 1 ilac secmelisin!";
                return;
            }

            RafIlaci.SeciliIlaclariSat();
            satisOnayBekliyor = false;
            SatButonMetniniGuncelle("Sat");

            if (kararPaneli != null) kararPaneli.SetActive(false);

            StartCoroutine(MusteriyiGonderVeSiradakineGec());
        }
    }

    private void SatButonMetniniGuncelle(string metin)
    {
        if (txtSatButonu != null) txtSatButonu.text = metin;
    }

    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        aktifMusteriIndex++;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        // Listede siradaki musteri varsa otomatik cagir
        if (musteriListesi != null && aktifMusteriIndex < musteriListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
}*/
/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu;
    public Sprite musteriGorseli;
    public VatandasKaydi kimlikVerisi;
    public string receteKodu; // Masadaki receteye yazilacak kod (Orn: "RX-101")
    public DialogueNode ilkDiyalog;
    public DialogueNode soruDiyalogu;
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Sirali Musteri Listesi")]
    public List<MusteriSenaryosu> musteriListesi = new List<MusteriSenaryosu>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public ReceteSorguManager receteSorguManager;
    public ParaVeIlacManager paraVeIlacManager;
    public DialogueNode ilkDiyalogDosyasi;

    [Header("Musteriye Tiklayinca Acilan Karar Paneli")]
    public GameObject kararPaneli;
    public Button btnSoruSor;
    public Button btnSat;
    public Button btnSatma;
    public Button btnYenidenGozdenGecir;
    public TextMeshProUGUI txtSatButonu;
    public TextMeshProUGUI txtKararBilgi;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;
    private bool satisOnayBekliyor = false;

    void Start()
    {
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kararPaneli != null) kararPaneli.SetActive(false);
        ButonlariBagla();
    }

    void ButonlariBagla()
    {
        if (btnSoruSor != null)
        {
            btnSoruSor.onClick.RemoveAllListeners();
            btnSoruSor.onClick.AddListener(TekrarSoruSor);
        }

        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnYenidenGozdenGecir != null)
        {
            btnYenidenGozdenGecir.onClick.RemoveAllListeners();
            btnYenidenGozdenGecir.onClick.AddListener(YenidenGozdenGecirSecildi);
        }
    }

    void Update()
    {
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            SiradakiMusteriyiCagir();
        }
    }

    public void SiradakiMusteriyiCagir()
    {
        if (musteriListesi.Count > 0 && aktifMusteriIndex >= musteriListesi.Count)
        {
            Debug.Log("Gun sonu: Tum musteriler tamamlandi!");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        EvraklariTemizle();
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        musteriSahnede = true;
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }
            customerSprite.SetActive(true);
        }

        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        if (dialogueManager != null && baslangicNode != null)
        {
            dialogueManager.StartDialogue(baslangicNode);
        }
    }

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        if (musteriListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < musteriListesi.Count)
        {
            return musteriListesi[aktifMusteriIndex];
        }
        return null;
    }

    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        // 1. Kimlik Kartini Olustur ve Doldur
        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                VatandasKaydi veri = (aktifSenaryo != null) ? aktifSenaryo.kimlikVerisi : null;
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, veri);
            }
        }

        // 2. Recete Kagidini Olustur ve Kodunu Yazdir
        if (recetePrefab != null && receteSpawnPoint != null)
        {
            currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            ReceteKarti receteScript = currentRecete.GetComponent<ReceteKarti>();
            if (receteScript != null)
            {
                string kod = (aktifSenaryo != null) ? aktifSenaryo.receteKodu : "";
                receteScript.ReceteyiGuncelle(kod);
            }
        }
    }

    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (btnSoruSor != null)
        {
            bool soruVar = (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null);
            btnSoruSor.gameObject.SetActive(soruVar);
        }

        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");
        if (txtKararBilgi != null) txtKararBilgi.text = "Musteri ile ne yapmak istiyorsun?";

        if (kararPaneli != null) kararPaneli.SetActive(true);
    }

    public void TekrarSoruSor()
    {
        if (kararPaneli != null) kararPaneli.SetActive(false);

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(aktifSenaryo.soruDiyalogu);
        }
    }

    public void YenidenGozdenGecirSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");

        if (kararPaneli != null) kararPaneli.SetActive(false);
    }

    public void SatmaSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    public void SatButonunaBasildi()
    {
        if (!satisOnayBekliyor)
        {
            satisOnayBekliyor = true;
            RafIlaci.SatisModunuAc();
            SatButonMetniniGuncelle("Sat (Onayla)");
            if (txtKararBilgi != null)
                txtKararBilgi.text = "Raftan verilecek ilaclari secip tekrar Sat'a bas.";
        }
        else
        {
            if (RafIlaci.seciliIlaclar.Count == 0)
            {
                if (txtKararBilgi != null)
                    txtKararBilgi.text = "Once raftan en az 1 ilac secmelisin!";
                return;
            }

            // Satis dogrulamasini yap ve odeme / ceza uygula
            SatisiDegerlendirVeUygula();

            // Secili ilaclarin stogunu 1 azalt ve parlakligi kapat
            RafIlaci.SeciliIlaclariSat();
            satisOnayBekliyor = false;
            SatButonMetniniGuncelle("Sat");

            if (kararPaneli != null) kararPaneli.SetActive(false);

            StartCoroutine(MusteriyiGonderVeSiradakineGec());
        }
    }

    private void SatisiDegerlendirVeUygula()
    {
        if (paraVeIlacManager == null) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        ReceteVerisi gecerliRecete = (aktifSenaryo != null && receteSorguManager != null)
            ? receteSorguManager.ReceteGetir(aktifSenaryo.receteKodu)
            : null;

        // Recete veritabaninda hic yoksa veya gerekli ilac listesi bossa satis hatalidir
        if (gecerliRecete == null || gecerliRecete.gerekliIlaclar == null || gecerliRecete.gerekliIlaclar.Count == 0)
        {
            paraVeIlacManager.CezaUygula();
            return;
        }

        // Secilen ilac sayisi ile recetedeki ilac sayisi esit degilse (eksik veya fazla ilac) ceza kes
        if (RafIlaci.seciliIlaclar.Count != gecerliRecete.gerekliIlaclar.Count)
        {
            paraVeIlacManager.CezaUygula();
            return;
        }

        List<string> kontrolListesi = new List<string>();
        foreach (string ilac in gecerliRecete.gerekliIlaclar)
        {
            kontrolListesi.Add(ilac.Trim().ToLowerInvariant());
        }

        int toplamKazanc = 0;
        bool hataliIlacVar = false;

        foreach (RafIlaci secilen in RafIlaci.seciliIlaclar)
        {
            string temizAd = secilen.ilacAdi.Trim().ToLowerInvariant();
            if (kontrolListesi.Contains(temizAd))
            {
                kontrolListesi.Remove(temizAd);
                toplamKazanc += paraVeIlacManager.IlacSatisFiyatiGetir(secilen.ilacAdi);
            }
            else
            {
                hataliIlacVar = true;
                break;
            }
        }

        if (hataliIlacVar || kontrolListesi.Count > 0)
        {
            paraVeIlacManager.CezaUygula();
        }
        else
        {
            paraVeIlacManager.ParaKazan(toplamKazanc);
        }
    }

    private void SatButonMetniniGuncelle(string metin)
    {
        if (txtSatButonu != null) txtSatButonu.text = metin;
    }

    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        aktifMusteriIndex++;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (musteriListesi != null && aktifMusteriIndex < musteriListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
}*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu;
    public bool satisYapilabilirMi = true; // Tikli = Gecerli musteri | Tiksiz = Satilmamasi gereken musteri (satilirsa ceza yer)
    public Sprite musteriGorseli;
    public RuntimeAnimatorController ozelAnimator; // Sadece ozel animasyonu olan karakterlere surukle
    public VatandasKaydi kimlikVerisi;
    public string receteKodu;
    public DialogueNode ilkDiyalog;
    public DialogueNode soruDiyalogu;
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Sirali Musteri Listesi")]
    public List<MusteriSenaryosu> musteriListesi = new List<MusteriSenaryosu>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public ReceteSorguManager receteSorguManager;
    public ParaVeIlacManager paraVeIlacManager;
    public DialogueNode ilkDiyalogDosyasi;

    [Header("Musteriye Tiklayinca Acilan Karar Paneli")]
    public GameObject kararPaneli;
    public Button btnSoruSor;
    public Button btnSat;
    public Button btnSatma;
    public Button btnYenidenGozdenGecir;
    public TextMeshProUGUI txtSatButonu;
    public TextMeshProUGUI txtKararBilgi;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;
    private bool satisOnayBekliyor = false;

    void Start()
    {
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kararPaneli != null) kararPaneli.SetActive(false);
        ButonlariBagla();
    }

    void ButonlariBagla()
    {
        if (btnSoruSor != null)
        {
            btnSoruSor.onClick.RemoveAllListeners();
            btnSoruSor.onClick.AddListener(TekrarSoruSor);
        }

        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnYenidenGozdenGecir != null)
        {
            btnYenidenGozdenGecir.onClick.RemoveAllListeners();
            btnYenidenGozdenGecir.onClick.AddListener(YenidenGozdenGecirSecildi);
        }
    }

    void Update()
    {
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            SiradakiMusteriyiCagir();
        }
    }

    public void SiradakiMusteriyiCagir()
    {
        if (musteriListesi.Count > 0 && aktifMusteriIndex >= musteriListesi.Count)
        {
            Debug.Log("Gun sonu: Tum musteriler tamamlandi!");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        EvraklariTemizle();
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        musteriSahnede = true;
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        /*if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }

            customerSprite.SetActive(true);

            // Yurume animasyonu varsa once yurut, yerine ulasinca konusmayi baslat
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.GelisAnimasyonunuBaslat(() =>
                {
                    if (dialogueManager != null && baslangicNode != null)
                        dialogueManager.StartDialogue(baslangicNode);
                });
            }
            else if (dialogueManager != null && baslangicNode != null)
            {
                dialogueManager.StartDialogue(baslangicNode);
            }
        }*/
        if (customerSprite != null)
        {
            // Once Animator varsa kontrol et: Sadece bu musterinin ozelAnimator'u varsa aktif et
            Animator animController = customerSprite.GetComponent<Animator>();
            if (animController != null)
            {
                if (aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
                {
                    animController.runtimeAnimatorController = aktifSenaryo.ozelAnimator;
                    animController.enabled = true;
                }
                else
                {
                    animController.runtimeAnimatorController = null;
                    animController.enabled = false;
                }
            }

            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }

            customerSprite.SetActive(true);

            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.GelisAnimasyonunuBaslat(() =>
                {
                    if (dialogueManager != null && baslangicNode != null)
                        dialogueManager.StartDialogue(baslangicNode);
                });
            }
            else if (dialogueManager != null && baslangicNode != null)
            {
                dialogueManager.StartDialogue(baslangicNode);
            }
        }
    }
    

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        if (musteriListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < musteriListesi.Count)
        {
            return musteriListesi[aktifMusteriIndex];
        }
        return null;
    }

    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                VatandasKaydi veri = (aktifSenaryo != null) ? aktifSenaryo.kimlikVerisi : null;
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, veri);
            }
        }

        if (recetePrefab != null && receteSpawnPoint != null)
        {
            currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            ReceteKarti receteScript = currentRecete.GetComponent<ReceteKarti>();
            if (receteScript != null)
            {
                string kod = (aktifSenaryo != null) ? aktifSenaryo.receteKodu : "";
                receteScript.ReceteyiGuncelle(kod);
            }
        }
    }

    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (btnSoruSor != null)
        {
            bool soruVar = (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null);
            btnSoruSor.gameObject.SetActive(soruVar);
        }

        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");
        if (txtKararBilgi != null) txtKararBilgi.text = "Musteri ile ne yapmak istiyorsun?";

        if (kararPaneli != null) kararPaneli.SetActive(true);
    }

    public void TekrarSoruSor()
    {
        if (kararPaneli != null) kararPaneli.SetActive(false);

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(aktifSenaryo.soruDiyalogu);
        }
    }

    public void YenidenGozdenGecirSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");

        if (kararPaneli != null) kararPaneli.SetActive(false);
    }

    public void SatmaSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }
    public void MusteriyiReddetVeGonder()
    {
        SatmaSecildi();
    }

    public void SatButonunaBasildi()
    {
        if (!satisOnayBekliyor)
        {
            satisOnayBekliyor = true;
            RafIlaci.SatisModunuAc();
            SatButonMetniniGuncelle("Sat (Onayla)");
            if (txtKararBilgi != null)
                txtKararBilgi.text = "Raftan verilecek ilaclari secip tekrar Sat'a bas.";
        }
        else
        {
            if (RafIlaci.seciliIlaclar.Count == 0)
            {
                if (txtKararBilgi != null)
                    txtKararBilgi.text = "Once raftan en az 1 ilac secmelisin!";
                return;
            }

            SatisiDegerlendirVeUygula();

            RafIlaci.SeciliIlaclariSat();
            satisOnayBekliyor = false;
            SatButonMetniniGuncelle("Sat");

            if (kararPaneli != null) kararPaneli.SetActive(false);

            StartCoroutine(MusteriyiGonderVeSiradakineGec());
        }
    }

    private void SatisiDegerlendirVeUygula()
    {
        if (paraVeIlacManager == null) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        // 1. KONTROL: Musteriye satis yapilmamasi gerekiyorsa (sahte kimlik, gecersiz evrak vb.) direkt ceza kes!
        if (aktifSenaryo != null && !aktifSenaryo.satisYapilabilirMi)
        {
            paraVeIlacManager.CezaUygula();
            return;
        }

        ReceteVerisi gecerliRecete = (aktifSenaryo != null && receteSorguManager != null)
            ? receteSorguManager.ReceteGetir(aktifSenaryo.receteKodu)
            : null;

        // 2. KONTROL: Recete veritabaninda yoksa veya ilac listesi bossa ceza kes
        if (gecerliRecete == null || gecerliRecete.gerekliIlaclar == null || gecerliRecete.gerekliIlaclar.Count == 0)
        {
            paraVeIlacManager.CezaUygula();
            return;
        }

        // 3. KONTROL: Secilen ilac sayisi recetedeki ilac sayisiyla ayni degilse (eksik veya fazla ilac) ceza kes
        if (RafIlaci.seciliIlaclar.Count != gecerliRecete.gerekliIlaclar.Count)
        {
            paraVeIlacManager.CezaUygula();
            return;
        }

        // 4. KONTROL: Secilen ilac isimleri recetedeki isimlerle birebir eslesiyor mu?
        List<string> kontrolListesi = new List<string>();
        foreach (ReceteIlacKalemi kalem in gecerliRecete.gerekliIlaclar)
        {
            if (!string.IsNullOrEmpty(kalem.ilacAdi))
                kontrolListesi.Add(kalem.ilacAdi.Trim().ToLowerInvariant());
        }

        int toplamKazanc = 0;
        bool hataliIlacVar = false;

        foreach (RafIlaci secilen in RafIlaci.seciliIlaclar)
        {
            string temizAd = secilen.ilacAdi.Trim().ToLowerInvariant();
            if (kontrolListesi.Contains(temizAd))
            {
                kontrolListesi.Remove(temizAd);
                toplamKazanc += paraVeIlacManager.IlacSatisFiyatiGetir(secilen.ilacAdi);
            }
            else
            {
                hataliIlacVar = true;
                break;
            }
        }

        if (hataliIlacVar || kontrolListesi.Count > 0)
        {
            paraVeIlacManager.CezaUygula();
        }
        else
        {
            paraVeIlacManager.ParaKazan(toplamKazanc);
        }
    }

    private void SatButonMetniniGuncelle(string metin)
    {
        if (txtSatButonu != null) txtSatButonu.text = metin;
    }

    /*private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        aktifMusteriIndex++;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (musteriListesi != null && aktifMusteriIndex < musteriListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }*/
    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        if (customerSprite != null && customerSprite.activeSelf)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                bool gidisTamamlandi = false;
                anim.GidisAnimasyonunuBaslat(() => gidisTamamlandi = true);
                yield return new WaitUntil(() => gidisTamamlandi);
            }
            customerSprite.SetActive(false);
        }

        aktifMusteriIndex++;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (musteriListesi != null && aktifMusteriIndex < musteriListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
    public void YeniGuneHazirlan()
    {
        StopAllCoroutines();

        aktifMusteriIndex = 0;
        musteriSahnede = false;
        satisOnayBekliyor = false;

        EvraklariTemizle();
        RafIlaci.SatisModunuKapat();

        if (customerSprite != null)
            customerSprite.SetActive(false);

        if (kararPaneli != null)
            kararPaneli.SetActive(false);

        if (dialogueManager != null)
            dialogueManager.EndDialogue();

        if (kimlikKarsilastirmaManager != null)
            kimlikKarsilastirmaManager.EkraniSifirla();

        Debug.Log("Musteri sistemi yeni gune hazir!");
        SiradakiMusteriyiCagir();
    }
  
}