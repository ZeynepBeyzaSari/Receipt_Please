
using UnityEngine;
using TMPro;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public GameObject gunBittiPanel;
    public TMP_Text saatText;

    [Header("Saat Ayarlari")]
    public float gunSuresi = 120f;
    public float kalanSure;
    public bool gunBitti = false;

    [Header("Gun Ayarlari")]
    public int mevcutGun = 1;
    public TMP_Text calenderText;
    public CustomerManager customerManager;
    void Start()
    {
        YeniGunuBaslat();
    }

    void Update()
    {
        if (gunBitti) return;

        kalanSure -= Time.deltaTime;
        kalanSure = Mathf.Max(0, kalanSure);

        SaatiGuncelle();

        if (kalanSure <= 0)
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
        int dakika = Mathf.FloorToInt(kalanSure / 60);
        int saniye = Mathf.FloorToInt(kalanSure % 60);

        if (saatText != null)
        {
            saatText.text = $"{dakika:00}:{saniye:00}";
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
        kalanSure = gunSuresi;
        gunBitti = false;

        if (gunBittiPanel != null)
        {
            gunBittiPanel.SetActive(false);
        }

        if (calenderText != null)
        {
            calenderText.text = mevcutGun.ToString();
        }

        SaatiGuncelle();
    }
}

