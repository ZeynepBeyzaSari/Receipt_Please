/*using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Men� Sekme Butonlar�")]
    public Button btnRecete;
    public Button btnKimlik;
    public Button btnIzin;
    public Button btnImza;

    [Header("A��lacak ��erik Sayfalar�")]
    public GameObject pageRecete;
    public GameObject pageKimlik;
    public GameObject pageIzin;
    public GameObject pageImza;

    private void Start()
    {
        // Buton t�klamalar�n� kod i�inden otomatik ba�lar (Inspector OnClick ayar� gerektirmez)
        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() => SayfaAc(pageRecete));
        }

        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() => SayfaAc(pageKimlik));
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

        // Oyun ba�lad���nda varsay�lan olarak Re�ete sayfas�n� a�ar
        SayfaAc(pageRecete);
    }

    public void SayfaAc(GameObject hedefSayfa)
    {
        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);
    }
}*/
/*using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Menu Sekme Butonlari")]
    public Button btnRecete;
    public Button btnKimlik;
    public Button btnIzin;
    public Button btnImza;

    [Header("Acilacak Icerik Sayfalari")]
    public GameObject pageRecete;
    public GameObject pageKimlik;
    public GameObject pageIzin;
    public GameObject pageImza;

    private void Start()
    {
        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() => SayfaAc(pageRecete));
        }

        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() => SayfaAc(pageKimlik));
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

        SayfaAc(pageRecete);
    }

    public void SayfaAc(GameObject hedefSayfa)
    {
        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);
    }
}*/
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Menu Sekme Butonlari")]
    public Button btnRecete;
    public Button btnKimlik;
    public Button btnIzin;
    public Button btnImza;

    [Header("Acilacak Icerik Sayfalari")]
    public GameObject pageRecete;
    public GameObject pageKimlik;
    public GameObject pageIzin;
    public GameObject pageImza;

    [Header("Gun ve Kilit Ayarlari")]
    public TimeManager timeManager;
    public GameObject kilitIzin; // Opsiyonel: Kilit ikonu objesi varsa
    public GameObject kilitImza; // Opsiyonel: Kilit ikonu objesi varsa

    private int aktifGun = 1;

    private void Awake()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>();
        }
    }

    private void Start()
    {
        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() => SayfaAc(pageRecete));
        }

        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() => SayfaAc(pageKimlik));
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
        SayfaAc(pageRecete);
    }

    private void OnEnable()
    {
        GunuKontrolEt();
    }

    private void GunuKontrolEt()
    {
        if (timeManager != null)
        {
            KilitDurumunuGuncelle(timeManager.mevcutGun);
        }
    }

    public void KilitDurumunuGuncelle(int gun)
    {
        aktifGun = gun;
        bool acikMi = aktifGun > 3; // 1, 2, 3. günler kilitli; 4. günden itibaren açık

        if (btnIzin != null) btnIzin.interactable = acikMi;
        if (btnImza != null) btnImza.interactable = acikMi;

        if (kilitIzin != null) kilitIzin.SetActive(!acikMi);
        if (kilitImza != null) kilitImza.SetActive(!acikMi);
    }

    public void SayfaAc(GameObject hedefSayfa)
    {
        if (aktifGun <= 3 && (hedefSayfa == pageIzin || hedefSayfa == pageImza))
            return;

        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);
    }
}