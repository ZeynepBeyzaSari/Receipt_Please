using UnityEngine;
using UnityEngine.UI;

public class SogutucuKilitKontrol : MonoBehaviour
{
    [Header("Sogutucu Referanslari")]
    public Button btnKulp;              // Saydam kulp butonu (Btn_Kulp)
    public GameObject kilitIkonu;       // KilitGorseli objesi
    public GameObject panelSogutucu;    // Bos (None) birakin

    [Header("Gun Ayari")]
    public TimeManager timeManager;
    public int acilisGunu = 3;          // 1 ve 2. gun kilitli, 3. gun acilir

    private int sonKontrolEdilenGun = -1;

    private void Awake()
    {
        if (timeManager == null)
        {
            timeManager = FindFirstObjectByType<TimeManager>();
        }
    }

    private void Start()
    {
        GunuKontrolEt();
    }

    private void OnEnable()
    {
        GunuKontrolEt();
    }

    private void Update()
    {
        if (timeManager != null && timeManager.mevcutGun != sonKontrolEdilenGun)
        {
            KilitDurumunuGuncelle(timeManager.mevcutGun);
        }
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
        sonKontrolEdilenGun = gun;
        bool acikMi = gun >= acilisGunu;

        // Btn_Kulp saydam oldugu icin ilk 2 gun objeyi tamamen kapatir
        if (btnKulp != null)
        {
            btnKulp.interactable = acikMi;
            btnKulp.gameObject.SetActive(acikMi);
        }

        if (kilitIkonu != null)
        {
            kilitIkonu.SetActive(!acikMi);
        }
    }
}
