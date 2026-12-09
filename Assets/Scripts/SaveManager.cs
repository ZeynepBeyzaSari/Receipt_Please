using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class IlacStokKaydi
{
    public string ilacAdi;
    public int stok;
    public bool acikMi;
}

[System.Serializable]
public class OyunKayitVerisi
{
    public int kayitliGun = 1;
    public int kayitliPara = 100;
    public List<IlacStokKaydi> ilacStoklari = new List<IlacStokKaydi>();
}

[DefaultExecutionOrder(50)] // Diger yoneticilerin Start() islemleri bittikten sonra calisir
public class SaveManager : MonoBehaviour
{
    [Header("Yoneticiler")]
    public TimeManager timeManager;
    public ParaVeIlacManager paraVeIlacManager;
    public CustomerManager customerManager;

    [Header("Sahne Ayarlari")]
    public string mainMenuSahneAdi = "mainmenu";

    private static string KayitDosyaYolu
    {
        get { return Path.Combine(Application.persistentDataPath, "eczane_save.json"); }
    }

    private void Start()
    {
        if (timeManager == null) timeManager = FindObjectOfType<TimeManager>();
        if (paraVeIlacManager == null) paraVeIlacManager = FindObjectOfType<ParaVeIlacManager>();
        if (customerManager == null) customerManager = FindObjectOfType<CustomerManager>();

        // Oyun sahnesi acildiginda kayit dosyasi varsa otomatik yukle
        KayitVarsaYukle();
    }

    public static bool KayitVarMi()
    {
        return File.Exists(KayitDosyaYolu);
    }

    public static void KaydiSil()
    {
        if (File.Exists(KayitDosyaYolu))
        {
            File.Delete(KayitDosyaYolu);
            Debug.Log("Kayit dosyasi silindi: " + KayitDosyaYolu);
        }
    }

    // "Yeni Gune Basla" butonuna basildiginda otomatik cagrilir
    public void OyunuKaydet()
    {
        if (timeManager == null || paraVeIlacManager == null) return;

        OyunKayitVerisi veri = new OyunKayitVerisi
        {
            kayitliGun = timeManager.mevcutGun,
            kayitliPara = paraVeIlacManager.mevcutPara,
            ilacStoklari = paraVeIlacManager.TumIlacStoklariniGetir()
        };

        string json = JsonUtility.ToJson(veri, true);
        File.WriteAllText(KayitDosyaYolu, json);
        Debug.Log("Oyun kaydedildi (" + veri.kayitliGun + ". Gun): " + KayitDosyaYolu);
    }

    public void KayitVarsaYukle()
    {
        if (!KayitVarMi()) return;

        string json = File.ReadAllText(KayitDosyaYolu);
        OyunKayitVerisi veri = JsonUtility.FromJson<OyunKayitVerisi>(json);
        if (veri == null) return;

        if (paraVeIlacManager != null)
        {
            paraVeIlacManager.KayitliVerileriYukle(veri.kayitliPara, veri.kayitliGun, veri.ilacStoklari);
        }

        if (timeManager != null)
        {
            timeManager.KayitliGunuYukle(veri.kayitliGun);
        }

        Debug.Log("Kayitli oyun yuklendi: " + veri.kayitliGun + ". Gun, Para: " + veri.kayitliPara);
    }

    // Oyun icindeki kucuk kare Main Menu tusuna baglanacak metot
    public void MainMenuyeDon()
    {
        Time.timeScale = 1f;
        RafIlaci.SatisModunuKapat();
        SceneManager.LoadScene(mainMenuSahneAdi);
    }
}