/*using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [Header("Müşteri Görseli")]
    public GameObject customerSprite; 

    [Header("Masaya Konacak Evrak Şablonları")]
    public GameObject idPrefab;       
    public GameObject recetePrefab;   

    [Header("Masadaki Doğma Noktaları")]
    public Transform idSpawnPoint;    
    public Transform receteSpawnPoint;

    [Header("Başlangıç Diyaloğu")]
    public DialogueNode ilkDiyalogDosyasi; // Space'e basınca başlayacak ilk diyalog

    private GameObject currentID;
    private GameObject currentRecete;

    void Start()
    {
        // Oyun başladığında müşteri gizli olsun
        if (customerSprite != null)
            customerSprite.SetActive(false);
    }

    void Update()
    {
        // Klavyeden Boşluk (Space) tuşuna basıldığında
        if (Input.GetKeyDown(KeyCode.Space))
        {
            MusteriGeldi();
        }
    }

    public void MusteriGeldi()
    {
        // 1. Varsa eski evrakları temizle
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        
        // 2. Müşteriyi görünür yap
        if (customerSprite != null)
            customerSprite.SetActive(true);

        // 3. Konuşmayı başlat
        if (ilkDiyalogDosyasi != null)
        {
            FindObjectOfType<DialogueManager>().StartDialogue(ilkDiyalogDosyasi);
        }
        else
        {
            Debug.LogWarning("İlk diyalog dosyası Inspector'dan atanmamış!");
        }
    }

    // Bu metodu DialogueManager içindeki "EvrakFirlat" trigger'ı çağıracak
    public void EvraklariMasayaKoy()
    {
        currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
        currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
    }
}*/

/*using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [Header("Müşteri Görseli (Sol Üst Bölge)")]
    public GameObject customerSprite; 

    [Header("Masadaki Doğma Noktaları (Sağ Alt Masa)")]
    public Transform idSpawnPoint;    
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;       
    public GameObject recetePrefab;   

    [Header("Diyalog Sistemi")]
    public DialogueManager dialogueManager;
    public DialogueNode ilkDiyalogDosyasi;

    private GameObject currentID;
    private GameObject currentRecete;

    void Start()
    {
        // Oyun başladığında müşteri gizli olsun
        if (customerSprite != null)
            customerSprite.SetActive(false);
    }

    void Update()
    {
        // Space tuşuna basıldığında müşteriyi çağır
        if (Input.GetKeyDown(KeyCode.Space))
        {
            MusteriyiCagir();
        }
    }

    public void MusteriyiCagir()
    {
        // 1. Masada eski müşteriden kalan evraklar varsa temizle
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);

        // 2. Sol üstteki müşteri görselini görünür yap
        if (customerSprite != null)
            customerSprite.SetActive(true);

        // 3. Diyalog yöneticisini tetikleyerek konuşmayı başlat
        if (dialogueManager != null && ilkDiyalogDosyasi != null)
        {
            dialogueManager.StartDialogue(ilkDiyalogDosyasi);
        }
        else
        {
            Debug.LogWarning("DialogueManager veya İlk Diyalog Dosyası atanmamış!");
        }
    }

    // Bu metodu daha önce diyalog dosyasına eklediğimiz "EvrakFirlat" tetikleyicisi çağıracak
    public void EvraklariMasayaKoy()
    {
        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));
        }

        if (recetePrefab != null && receteSpawnPoint != null)
        {
            currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));
        }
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
}