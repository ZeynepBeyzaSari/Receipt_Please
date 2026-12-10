/*using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Masa Ustu Mesai Bitti Bildirimi")]
    public GameObject gunBittiPanel; // Masanin uzerinde belirecek kucuk bildirim + Gunu Bitir butonu
    public TMP_Text saatText;

    [Header("Mesai Saati Ayarlari")]
    [Min(0.1f)]
    public float mesaiSuresiDakika = 5f;
    public int baslangicSaati = 9;
    public int bitisSaati = 18; // 18:00 (Aksam 6)

    [Header("Anlik Durum")]
    public float gecenSure = 0f;
    public bool gunBitti = false;

    [Header("Gun Ayarlari ve Yoneticiler")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    public TabController tabController;
    public ParaVeIlacManager paraVeIlacManager;

    [Header("Gun Ayarlari ve Yoneticiler")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    public TabController tabController;
    public ParaVeIlacManager paraVeIlacManager;
    public PCPowerController pcPowerController; // YENI EKLENDI

    void Start()
    {
        YeniGunuBaslat();
    }

    void Update()
    {
        if (gunBitti) return;

        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;

        gecenSure += Time.deltaTime;
        gecenSure = Mathf.Min(gecenSure, toplamSure);

        SaatiGuncelle();

        if (gecenSure >= toplamSure)
        {
            gunBitti = true;

            // Sadece masadaki kucuk bildirimi ve "Gunu Bitir" tusunu ac, otomatik gecme!
            if (gunBittiPanel != null)
            {
                gunBittiPanel.SetActive(true);
            }
        }
    }

    void SaatiGuncelle()
    {
        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;
        float ilerleme = Mathf.Clamp01(gecenSure / toplamSure);

        int baslangicDakika = baslangicSaati * 60;
        int bitisDakika = bitisSaati * 60;

        int oyunDakikasi = Mathf.FloorToInt(
            Mathf.Lerp(baslangicDakika, bitisDakika, ilerleme)
        );

        int saat = oyunDakikasi / 60;
        int dakika = oyunDakikasi % 60;

        if (saatText != null)
        {
            saatText.text = $"{saat:00}:{dakika:00}";
        }
    }

    // 3. sayfadaki "Yeni Gune Basla" butonu burayi tetikler
    public void SonrakiGuneGec()
    {
        mevcutGun++;

        if (paraVeIlacManager != null)
        {
            paraVeIlacManager.GunBaslangicKilitleriniGuncelle(mevcutGun);
        }

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }
    
    public void KayitliGunuYukle(int kayitliGun)
    {
        mevcutGun = Mathf.Max(1, kayitliGun);

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }

    void YeniGunuBaslat()
    {
        gecenSure = 0f;
        gunBitti = false;

        if (gunBittiPanel != null)
        {
            gunBittiPanel.SetActive(false);
        }

        if (calenderText != null)
        {
            calenderText.text = mevcutGun.ToString();
        }

        if (tabController != null)
        {
            tabController.KilitDurumunuGuncelle(mevcutGun);
        }

        SaatiGuncelle();
    }
}*/

/*
using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Masa Ustu Mesai Bitti Bildirimi")]
    public GameObject gunBittiPanel; // Masanin uzerinde belirecek kucuk bildirim + Gunu Bitir butonu
    public TMP_Text saatText;

    [Header("Mesai Saati Ayarlari")]
    [Min(0.1f)]
    public float mesaiSuresiDakika = 5f;
    public int baslangicSaati = 9;
    public int bitisSaati = 18; // 18:00 (Aksam 6)

    [Header("Anlik Durum")]
    public float gecenSure = 0f;
    public bool gunBitti = false;

    [Header("Gun Ayarlari ve Yoneticiler")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    public TabController tabController;
    public ParaVeIlacManager paraVeIlacManager;
    public PCPowerController pcPowerController;

    private void Awake()
    {
        if (pcPowerController == null)
        {
            pcPowerController = FindFirstObjectByType<PCPowerController>(FindObjectsInactive.Include);
        }
    }

    void Start()
    {
        YeniGunuBaslat();
    }

    void Update()
    {
        if (gunBitti) return;

        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;

        gecenSure += Time.deltaTime;
        gecenSure = Mathf.Min(gecenSure, toplamSure);

        SaatiGuncelle();

        if (gecenSure >= toplamSure)
        {
            gunBitti = true;

            // Sadece masadaki kucuk bildirimi ve "Gunu Bitir" tusunu ac, otomatik gecme!
            if (gunBittiPanel != null)
            {
                gunBittiPanel.SetActive(true);
            }
        }
    }

    void SaatiGuncelle()
    {
        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;
        float ilerleme = Mathf.Clamp01(gecenSure / toplamSure);

        int baslangicDakika = baslangicSaati * 60;
        int bitisDakika = bitisSaati * 60;

        int oyunDakikasi = Mathf.FloorToInt(
            Mathf.Lerp(baslangicDakika, bitisDakika, ilerleme)
        );

        int saat = oyunDakikasi / 60;
        int dakika = oyunDakikasi % 60;

        if (saatText != null)
        {
            saatText.text = $"{saat:00}:{dakika:00}";
        }
    }

    // 3. sayfadaki "Yeni Gune Basla" butonu burayi tetikler
    public void SonrakiGuneGec()
    {
        mevcutGun++;

        if (paraVeIlacManager != null)
        {
            paraVeIlacManager.GunBaslangicKilitleriniGuncelle(mevcutGun);
        }

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }

    public void KayitliGunuYukle(int kayitliGun)
    {
        mevcutGun = Mathf.Max(1, kayitliGun);

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }

    void YeniGunuBaslat()
    {
        gecenSure = 0f;
        gunBitti = false;

        if (gunBittiPanel != null)
        {
            gunBittiPanel.SetActive(false);
        }

        if (calenderText != null)
        {
            calenderText.text = mevcutGun.ToString();
        }

        if (tabController != null)
        {
            tabController.KilitDurumunuGuncelle(mevcutGun);
        }

        if (pcPowerController != null)
        {
            pcPowerController.YeniGuneSifirla();
        }

        SaatiGuncelle();
    }
}
*/
using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Masa Ustu Mesai Bitti Bildirimi")]
    public GameObject gunBittiPanel; // Masanin uzerinde belirecek kucuk bildirim + Gunu Bitir butonu
    public TMP_Text saatText;

    [Header("Mesai Saati Ayarlari")]
    [Min(0.1f)]
    public float mesaiSuresiDakika = 5f;
    public int baslangicSaati = 9;
    public int bitisSaati = 18; // 18:00 (Aksam 6)

    [Header("Anlik Durum")]
    public float gecenSure = 0f;
    public bool mesaiBasladi = false;
    public bool gunBitti = false;

    [Header("Gun Ayarlari ve Yoneticiler")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    public TabController tabController;
    public ParaVeIlacManager paraVeIlacManager;
    public PCPowerController pcPowerController;

    private void Awake()
    {
        if (pcPowerController == null)
        {
            pcPowerController = FindFirstObjectByType<PCPowerController>(FindObjectsInactive.Include);
        }
    }

    void Start()
    {
        YeniGunuBaslat();
    }

    void Update()
    {
        // PC acilip mesai baslamadiysa veya gun bittiyse saati ilerletme
        if (gunBitti || !mesaiBasladi) return;

        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;

        gecenSure += Time.deltaTime;
        gecenSure = Mathf.Min(gecenSure, toplamSure);

        SaatiGuncelle();

        if (gecenSure >= toplamSure)
        {
            gunBitti = true;

            if (gunBittiPanel != null)
            {
                gunBittiPanel.SetActive(true);
            }
        }
    }

    // PCPowerController ekrani ilk kez actiginda burayi tetikler
    public void MesaiyiBaslat()
    {
        if (gunBitti || mesaiBasladi) return;
        mesaiBasladi = true;
    }

    void SaatiGuncelle()
    {
        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;
        float ilerleme = Mathf.Clamp01(gecenSure / toplamSure);

        int baslangicDakika = baslangicSaati * 60;
        int bitisDakika = bitisSaati * 60;

        int oyunDakikasi = Mathf.FloorToInt(
            Mathf.Lerp(baslangicDakika, bitisDakika, ilerleme)
        );

        int saat = oyunDakikasi / 60;
        int dakika = oyunDakikasi % 60;

        if (saatText != null)
        {
            saatText.text = $"{saat:00}:{dakika:00}";
        }
    }

    // 3. sayfadaki "Yeni Gune Basla" butonu burayi tetikler
    public void SonrakiGuneGec()
    {
        mevcutGun++;

        if (paraVeIlacManager != null)
        {
            paraVeIlacManager.GunBaslangicKilitleriniGuncelle(mevcutGun);
        }

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }

    public void KayitliGunuYukle(int kayitliGun)
    {
        mevcutGun = Mathf.Max(1, kayitliGun);

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan(mevcutGun);
        }

        YeniGunuBaslat();
    }

    void YeniGunuBaslat()
    {
        gecenSure = 0f;
        mesaiBasladi = false;
        gunBitti = false;

        if (gunBittiPanel != null)
        {
            gunBittiPanel.SetActive(false);
        }

        if (calenderText != null)
        {
            calenderText.text = mevcutGun.ToString();
        }

        if (tabController != null)
        {
            tabController.KilitDurumunuGuncelle(mevcutGun);
        }

        if (pcPowerController != null)
        {
            pcPowerController.YeniGuneSifirla();
        }

        SaatiGuncelle();
    }
}