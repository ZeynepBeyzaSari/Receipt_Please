/*using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Menu Sekme Butonlari")]
    public Button btnKimlik;   // ID - Her zaman acik
    public Button btnRecete;   // Recete No - 2. gun acilir
    public Button btnIzin;     // Izin - 3. gun acilir
    public Button btnImza;     // Imza - 5. gun acilir

    [Header("Acilacak Icerik Sayfalari")]
    public GameObject pageKimlik;
    public GameObject pageRecete;
    public GameObject pageIzin;
    public GameObject pageImza;

    [Header("Gun ve Kilit Ayarlari")]
    public TimeManager timeManager;
    public int receteAcilisGunu = 2;
    public int izinAcilisGunu = 3;
    public int imzaAcilisGunu = 5;

    [Header("Opsiyonel Kilit Ikonlari")]
    public GameObject kilitRecete;
    public GameObject kilitIzin;
    public GameObject kilitImza;

    private int aktifGun = 1;

    private void Awake()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        }
    }

    private void Start()
    {
        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() => SayfaAc(pageKimlik));
        }

        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() => SayfaAc(pageRecete));
        }

        if (btnIzin != null)
        {
            btnIzin.onClick.RemoveAllListeners();
            btnIzin.onClick.AddListener(() => SayfaAc(pageIzin));
        }

        if (btnImza != null)
        {
            btnImza.onClick.RemoveAllListeners();
            btnImza.onClick.AddListener(() => SayfaAc(pageImza));
        }

        GunuKontrolEt();
        SayfaAc(aktifGun >= receteAcilisGunu ? pageRecete : pageKimlik);
    }

    private void OnEnable()
    {
        GunuKontrolEt();
    }

    private void GunuKontrolEt()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        }

        int gun = (timeManager != null) ? timeManager.mevcutGun : aktifGun;
        KilitDurumunuGuncelle(gun);
    }

    public void KilitDurumunuGuncelle(int gun)
    {
        aktifGun = Mathf.Max(1, gun);

        bool receteAcikMi = aktifGun >= receteAcilisGunu; // 2. gun ve sonrasi
        bool izinAcikMi = aktifGun >= izinAcilisGunu;     // 3. gun ve sonrasi
        bool imzaAcikMi = aktifGun >= imzaAcilisGunu;     // 5. gun ve sonrasi

        if (btnKimlik != null) btnKimlik.interactable = true; // ID hep acik
        if (btnRecete != null) btnRecete.interactable = receteAcikMi;
        if (btnIzin != null) btnIzin.interactable = izinAcikMi;
        if (btnImza != null) btnImza.interactable = imzaAcikMi;

        if (kilitRecete != null) kilitRecete.SetActive(!receteAcikMi);
        if (kilitIzin != null) kilitIzin.SetActive(!izinAcikMi);
        if (kilitImza != null) kilitImza.SetActive(!imzaAcikMi);

        // Kilitli bir sayfa acik kaldiysa otomatik ID (Kimlik) sayfasina don
        if (!receteAcikMi && pageRecete != null && pageRecete.activeSelf) SayfaAc(pageKimlik);
        if (!izinAcikMi && pageIzin != null && pageIzin.activeSelf) SayfaAc(pageKimlik);
        if (!imzaAcikMi && pageImza != null && pageImza.activeSelf) SayfaAc(pageKimlik);
    }

    public void SayfaAc(GameObject hedefSayfa)
    {
        if (hedefSayfa == pageRecete && aktifGun < receteAcilisGunu) return;
        if (hedefSayfa == pageIzin && aktifGun < izinAcilisGunu) return;
        if (hedefSayfa == pageImza && aktifGun < imzaAcilisGunu) return;

        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);
    }
}*/
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Menu Sekme Butonlari")]
    public Button btnKimlik;   // ID - Her zaman acik
    public Button btnRecete;   // Recete No - 2. gun acilir (tutorial sirasinda gecici olarak acik)
    public Button btnIzin;     // Izin - 3. gun acilir
    public Button btnImza;     // Imza - 5. gun acilir

    [Header("Acilacak Icerik Sayfalari")]
    public GameObject pageKimlik;
    public GameObject pageRecete;
    public GameObject pageIzin;
    public GameObject pageImza;

    [Header("Gun ve Kilit Ayarlari")]
    public TimeManager timeManager;
    public int receteAcilisGunu = 2;
    public int izinAcilisGunu = 3;
    public int imzaAcilisGunu = 5;

    [Header("Opsiyonel Kilit Ikonlari")]
    public GameObject kilitRecete;
    public GameObject kilitIzin;
    public GameObject kilitImza;

    private int aktifGun = 1;
    private bool tutorialReceteIzni = false;

    private void Awake()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        }
    }

    private void Start()
    {
        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() =>
            {
                SayfaAc(pageKimlik);
                if (TutorialManager.Instance != null)
                {
                    TutorialManager.Instance.OlayBildir(TutorialBeklenenEylem.KimlikSekmesiAc);
                }
            });
        }

        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() =>
            {
                if (SayfaAc(pageRecete) && TutorialManager.Instance != null)
                {
                    TutorialManager.Instance.OlayBildir(TutorialBeklenenEylem.ReceteSekmesiAc);
                }
            });
        }

        if (btnIzin != null)
        {
            btnIzin.onClick.RemoveAllListeners();
            btnIzin.onClick.AddListener(() => SayfaAc(pageIzin));
        }

        if (btnImza != null)
        {
            btnImza.onClick.RemoveAllListeners();
            btnImza.onClick.AddListener(() => SayfaAc(pageImza));
        }

        GunuKontrolEt();
        SayfaAc(aktifGun >= receteAcilisGunu ? pageRecete : pageKimlik);
    }

    private void OnEnable()
    {
        GunuKontrolEt();
    }

    private void GunuKontrolEt()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        }

        int gun = (timeManager != null) ? timeManager.mevcutGun : aktifGun;
        KilitDurumunuGuncelle(gun);
    }

    // 1. gundeki tutorial sirasinda Recete sekmesini gecici olarak acar, bitince geri kapatir
    public void TutorialReceteIzniniAyarla(bool izin)
    {
        tutorialReceteIzni = izin;
        GunuKontrolEt();
    }

    public void KilitDurumunuGuncelle(int gun)
    {
        aktifGun = Mathf.Max(1, gun);

        bool receteAcikMi = (aktifGun >= receteAcilisGunu) || tutorialReceteIzni;
        bool izinAcikMi = aktifGun >= izinAcilisGunu;
        bool imzaAcikMi = aktifGun >= imzaAcilisGunu;

        if (btnKimlik != null) btnKimlik.interactable = true;
        if (btnRecete != null) btnRecete.interactable = receteAcikMi;
        if (btnIzin != null) btnIzin.interactable = izinAcikMi;
        if (btnImza != null) btnImza.interactable = imzaAcikMi;

        if (kilitRecete != null) kilitRecete.SetActive(!receteAcikMi);
        if (kilitIzin != null) kilitIzin.SetActive(!izinAcikMi);
        if (kilitImza != null) kilitImza.SetActive(!imzaAcikMi);

        if (!receteAcikMi && pageRecete != null && pageRecete.activeSelf) SayfaAc(pageKimlik);
        if (!izinAcikMi && pageIzin != null && pageIzin.activeSelf) SayfaAc(pageKimlik);
        if (!imzaAcikMi && pageImza != null && pageImza.activeSelf) SayfaAc(pageKimlik);
    }

    public bool SayfaAc(GameObject hedefSayfa)
    {
        if (hedefSayfa == pageRecete && aktifGun < receteAcilisGunu && !tutorialReceteIzni) return false;
        if (hedefSayfa == pageIzin && aktifGun < izinAcilisGunu) return false;
        if (hedefSayfa == pageImza && aktifGun < imzaAcilisGunu) return false;

        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);

        return true;
    }
}