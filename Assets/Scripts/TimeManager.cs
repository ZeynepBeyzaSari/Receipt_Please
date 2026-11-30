
using UnityEngine;
using TMPro;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public GameObject gunBittiPanel;
    public TMP_Text saatText;

    [Header("Mesai Saati Ayarlari")]
    [Min(0.1f)]
    public float mesaiSuresiDakika = 20f;

    public int baslangicSaati = 9;
    public int bitisSaati = 17;

    [Header("Anlik Durum")]
    public float gecenSure = 0f;
    public bool gunBitti = false;

    [Header("Gun Ayarlari")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    public TabController tabController;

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

            if (gunBittiPanel != null)
            {
                gunBittiPanel.SetActive(true);
            }

            Debug.Log("Gun bitti!");

            StartCoroutine(SonrakiGunuBekle());
        }
    }

    IEnumerator SonrakiGunuBekle()
    {
        yield return new WaitForSeconds(3f);
        SonrakiGuneGec();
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

    public void SonrakiGuneGec()
    {
        if (!gunBitti) return;

        mevcutGun++;

        if (customerManager != null)
        {
            customerManager.YeniGuneHazirlan();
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
        if (gunBittiPanel != null)
        {
            gunBittiPanel.SetActive(false);
        }

        if (calenderText != null)
        {
            calenderText.text = mevcutGun.ToString();
        }

        // <-- 2. BUNU EKLEYÝN (Her gün baþýnda kilitleri günceller)
        if (tabController != null)
        {
            tabController.KilitDurumunuGuncelle(mevcutGun);
        }
        SaatiGuncelle();
    }
}
