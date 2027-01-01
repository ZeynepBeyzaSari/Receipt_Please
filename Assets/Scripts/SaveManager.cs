/*using System.Collections.Generic;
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
}*/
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
    public bool tutorialTamamlandi = false;
    public List<IlacStokKaydi> ilacStoklari = new List<IlacStokKaydi>();
}

[DefaultExecutionOrder(50)]
public class SaveManager : MonoBehaviour
{
    [Header("Yoneticiler")]
    public TimeManager timeManager;
    public ParaVeIlacManager paraVeIlacManager;
    public CustomerManager customerManager;
    public TutorialManager tutorialManager;

    [Header("Sahne Ayarlari")]
    public string mainMenuSahneAdi = "mainmenu";

    private static string KayitDosyaYolu
    {
        get { return Path.Combine(Application.persistentDataPath, "eczane_save.json"); }
    }

    private void Start()
    {
        if (timeManager == null) timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);
        if (paraVeIlacManager == null) paraVeIlacManager = FindFirstObjectByType<ParaVeIlacManager>(FindObjectsInactive.Include);
        if (customerManager == null) customerManager = FindFirstObjectByType<CustomerManager>(FindObjectsInactive.Include);
        if (tutorialManager == null) tutorialManager = FindFirstObjectByType<TutorialManager>(FindObjectsInactive.Include);

        KayitVarsaYukle();
    }

    private static string Yedek => KayitDosyaYolu + ".bak";
    private static string Gecici => KayitDosyaYolu + ".tmp";

    public static bool KayitVarMi() =>
        File.Exists(KayitDosyaYolu) || File.Exists(Yedek) || File.Exists(Gecici);

    // Yalnızca oyuncunun açıkça seçtiği yeniden başlatma yolu.
    public static void KaydiSil()
    {
        File.Delete(Gecici);
        File.Delete(Yedek);
        File.Delete(KayitDosyaYolu);
    }

    private static bool Oku(string yol, out OyunKayitVerisi veri)
    {
        veri = null;
        if (!File.Exists(yol)) return false;
        try
        {
            string json = File.ReadAllText(yol).Trim();
            if (!json.StartsWith("{") || !json.EndsWith("}")) return false;
            var aday = new OyunKayitVerisi { kayitliGun = 0, kayitliPara = int.MinValue, ilacStoklari = null };
            JsonUtility.FromJsonOverwrite(json, aday);
            if (aday.kayitliGun < 1 || aday.kayitliGun == int.MaxValue ||
                aday.kayitliPara == int.MinValue || aday.ilacStoklari == null || aday.ilacStoklari.Count == 0)
                return false;

            var adlar = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var stok in aday.ilacStoklari)
                if (stok == null || string.IsNullOrWhiteSpace(stok.ilacAdi) ||
                    stok.stok < 0 || !adlar.Add(stok.ilacAdi.Trim())) return false;

            veri = aday;
            return true;
        }
        catch (System.Exception e) when (e is IOException || e is System.UnauthorizedAccessException || e is System.ArgumentException)
        {
            Debug.LogWarning("Kayıt okunamadı: " + e.Message);
            return false;
        }
    }

    public void OyunuKaydet()
    {
        if (timeManager == null || paraVeIlacManager == null)
        {
            OyunPenceresi.KayitHatasi();
            return;
        }

        OyunKayitVerisi veri = new OyunKayitVerisi
        {
            kayitliGun = timeManager.mevcutGun,
            kayitliPara = paraVeIlacManager.mevcutPara,
            tutorialTamamlandi = (tutorialManager != null && tutorialManager.tutorialTamamlandi) || timeManager.mevcutGun > 1,
            ilacStoklari = paraVeIlacManager.TumIlacStoklariniGetir()
        };

        string json = JsonUtility.ToJson(veri, true);
        try
        {
            // Geçici dosya tek sağlam kopyaysa yeni yazıdan önce koru.
            bool saglam = Oku(KayitDosyaYolu, out _);
            if (!saglam && !Oku(Yedek, out _) && Oku(Gecici, out _))
                File.Copy(Gecici, Yedek, true);

            using (var akis = new FileStream(Gecici, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] icerik = System.Text.Encoding.UTF8.GetBytes(json);
                akis.Write(icerik, 0, icerik.Length);
                akis.Flush(true);
            }
            if (!Oku(Gecici, out _))
            {
                Debug.LogWarning("Yeni kayıt doğrulanamadı. Önceki kayıt korundu.");
                OyunPenceresi.KayitHatasi();
                return;
            }
            if (File.Exists(KayitDosyaYolu))
            {
                string yedekYol = saglam ? Yedek : KayitDosyaYolu + ".bozuk-" + System.Guid.NewGuid().ToString("N");
                File.Replace(Gecici, KayitDosyaYolu, yedekYol);
            }
            else File.Move(Gecici, KayitDosyaYolu);
        }
        catch (System.Exception e) when (e is IOException || e is System.UnauthorizedAccessException || e is System.NotSupportedException)
        {
            Debug.LogWarning("Oyun kaydedilemedi: " + e.Message);
            OyunPenceresi.KayitHatasi();
        }
    }

    public void KayitVarsaYukle()
    {
        if (!KayitVarMi()) return;
        if (!Oku(KayitDosyaYolu, out var veri))
        {
            if (!Oku(Gecici, out veri) && !Oku(Yedek, out veri))
            {
                Debug.LogWarning("Geçerli kayıt bulunamadı. Dosyalar korunuyor.");
                return;
            }
            Debug.LogWarning("Ana kayıt okunamadı. Sağlam kopya yüklendi.");
        }

        if (tutorialManager != null)
        {
            tutorialManager.tutorialTamamlandi = veri.tutorialTamamlandi || veri.kayitliGun > 1;
        }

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

    public void MainMenuyeDon()
    {
        MenuyeGit(mainMenuSahneAdi);
    }

    public static void MenuyeGit(string sahne)
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        RafIlaci.SatisModunuKapat();
        SceneManager.LoadScene(sahne);
    }
}