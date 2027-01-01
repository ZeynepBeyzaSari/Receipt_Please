/*using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Masa Ustu Mesai Bitti Bildirimi")]
    public GameObject gunBittiPanel; // Masanin uzerinde belirecek kucuk bildirim + Gunu Bitir butonu
    public TMP_Text saatText;        // Masadaki saat yazisi
    public TMP_Text pcSaatText;      // PC icindeki saat yazisi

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

        string saatMetni = $"{saat:00}:{dakika:00}";

        if (saatText != null)
        {
            saatText.text = saatMetni;
        }

        if (pcSaatText != null)
        {
            pcSaatText.text = saatMetni;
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
}*/
using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Masa Ustu Mesai Bitti Bildirimi")]
    public GameObject gunBittiPanel; // Masanin uzerinde belirecek kucuk bildirim + Gunu Bitir butonu
    public TMP_Text saatText;        // Masadaki saat yazisi
    public TMP_Text pcSaatText;      // PC icindeki saat yazisi
    public TMP_Text pcTarihText;

    [Header("Mesai Saati Ayarlari")]
    [Min(0.1f)]
    public float mesaiSuresiDakika = 5f;
    public int baslangicSaati = 9;
    public int bitisSaati = 18; // 18:00 (Aksam 6)

    [Header("Anlik Durum")]
    public float gecenSure = 0f;
    public bool mesaiBasladi = false;
    public bool gunBitti = false;
    public bool tutorialAktif = false;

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
        // Tutorial suruyorsa, PC acilip mesai baslamadiysa veya gun bittiyse saati ilerletme
        if (gunBitti || !mesaiBasladi || tutorialAktif) return;

        float toplamSure = Mathf.Max(0.1f, mesaiSuresiDakika) * 60f;

        gecenSure += Time.deltaTime;
        gecenSure = Mathf.Min(gecenSure, toplamSure);

        SaatiGuncelle();

        if (gecenSure >= toplamSure)
            MesaiyiBitir(false);
    }

    public void MesaiyiBitir(bool erken)
    {
        if (gunBitti || !mesaiBasladi || tutorialAktif) return;
        gunBitti = true;
        customerManager.MesaiyiKapat();
        if (erken) customerManager.gunSonuManager.GunuBitirButonunaBasildi();
        else if (gunBittiPanel != null) gunBittiPanel.SetActive(true);
    }

    // PCPowerController ekrani ilk kez actiginda burayi tetikler
    public void MesaiyiBaslat()
    {
        if (gunBitti || mesaiBasladi || tutorialAktif) return;
        mesaiBasladi = true;
    }

    public void TutorialModunuAyarla(bool aktif)
    {
        tutorialAktif = aktif;

        if (aktif)
        {
            gecenSure = 0f;
            mesaiBasladi = false;
            SaatiGuncelle();
        }

        if (tabController != null)
        {
            tabController.TutorialReceteIzniniAyarla(aktif);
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

        string saatMetni = $"{saat:00}:{dakika:00}";

        if (saatText != null)
        {
            saatText.text = saatMetni;
        }

        if (pcSaatText != null)
        {
            pcSaatText.text = saatMetni;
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

        if (pcTarihText != null)
        {
            var tarih = new System.DateTime(2089, 2, 1).AddDays(mevcutGun - 1);
            pcTarihText.text = tarih.ToString("d.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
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