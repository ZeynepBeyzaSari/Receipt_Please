/*
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SozlesmeManager : MonoBehaviour
{
    public const string OYUNCU_ADI_KEY = "OyuncuAdi";

    [Header("Sahne Ayari")]
    public string oyunSahnesiAdi = "SampleScene"; // Asil oyun sahnenin adini yaz
    public GameObject sozlesmePaneli;             // MainMenu icindeki Panel_Sozlesme

    [Header("Isim Girisi")]
    public TMP_InputField inputIsim;
    public TextMeshProUGUI txtUyari;

    [Header("Imza Alani")]
    public Button btnImzaKutusu;
    public Image imgCerceve;           // Yanip sonecek kenarlik Image'i
    public GameObject txtImzaIpucu;    // "Tikla" yazisi
    public Image imgOyuncuImzasi;      // Oyuncunun imza PNG'si (Filled efektiyle cizilir)

    [Header("Imza Efekti (Animatorsuz)")]
    public bool yazmaEfektiKullan = true; // Kapaliysa tiklayinca aninda belirir
    public float yazmaSuresi = 0.65f;

    [Header("Devam Butonu")]
    public Button btnIseBasla;

    private bool imzalandi = false;
    private bool imzaCiziliyor = false;

    private void Start()
    {
        if (sozlesmePaneli != null) sozlesmePaneli.SetActive(false);

        if (btnImzaKutusu != null)
        {
            btnImzaKutusu.onClick.RemoveListener(ImzaKutusunaTiklandi);
            btnImzaKutusu.onClick.AddListener(ImzaKutusunaTiklandi);
        }

        if (btnIseBasla != null)
        {
            btnIseBasla.onClick.RemoveListener(OyunaBasla);
            btnIseBasla.onClick.AddListener(OyunaBasla);
            btnIseBasla.gameObject.SetActive(false);
        }

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.type = Image.Type.Filled;
            imgOyuncuImzasi.fillMethod = Image.FillMethod.Horizontal;
            imgOyuncuImzasi.fillOrigin = (int)Image.OriginHorizontal.Left;
            imgOyuncuImzasi.fillAmount = 0f;
            imgOyuncuImzasi.gameObject.SetActive(false);
        }

        if (txtUyari != null) txtUyari.text = "";
    }

    private void Update()
    {
        if (sozlesmePaneli == null || !sozlesmePaneli.activeSelf) return;

        // Isim girildiyse ve henuz imza atilmadiysa kutunun kenarlari hafif parlayip sonsun
        if (imgCerceve != null)
        {
            bool isimVar = inputIsim != null && !string.IsNullOrWhiteSpace(inputIsim.text);
            Color c = imgCerceve.color;

            if (!imzalandi && isimVar)
                c.a = Mathf.Lerp(0.35f, 1f, Mathf.PingPong(Time.time * 2.2f, 1f));
            else if (!imzalandi)
                c.a = 0.25f;
            else
                c.a = 1f;

            imgCerceve.color = c;
        }
    }

    // MainMenu'deki START butonu bu metodu cagirir
    public void SozlesmeyiAc()
    {
        Debug.Log("SozlesmeyiAc cagrildi! Stack: " + System.Environment.StackTrace);

        imzalandi = false;
        imzaCiziliyor = false;

        if (inputIsim != null)
        {
            inputIsim.interactable = true;
            inputIsim.text = PlayerPrefs.GetString(OYUNCU_ADI_KEY, "");
        }

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.fillAmount = 0f;
            imgOyuncuImzasi.gameObject.SetActive(false);
        }

        if (txtImzaIpucu != null) txtImzaIpucu.SetActive(true);
        if (txtUyari != null) txtUyari.text = "";
        if (btnIseBasla != null) btnIseBasla.gameObject.SetActive(false);
        if (sozlesmePaneli != null) sozlesmePaneli.SetActive(true);
    }

    public void ImzaKutusunaTiklandi()
    {
        if (imzalandi || imzaCiziliyor) return;

        string girilenIsim = (inputIsim != null) ? inputIsim.text.Trim() : "";
        if (string.IsNullOrEmpty(girilenIsim))
        {
            if (txtUyari != null) txtUyari.text = "Please enter your name before signing.";
            return;
        }

        if (txtUyari != null) txtUyari.text = "";
        if (inputIsim != null) inputIsim.interactable = false; // Imza atinca isim kilitlensin
        if (txtImzaIpucu != null) txtImzaIpucu.SetActive(false);

        // Oyuncu adini kalici kaydet
        PlayerPrefs.SetString(OYUNCU_ADI_KEY, girilenIsim);
        PlayerPrefs.Save();

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.gameObject.SetActive(true);

            if (yazmaEfektiKullan)
                StartCoroutine(ImzayiCizerekGoster());
            else
                ImzayiTamamla();
        }
        else
        {
            ImzayiTamamla();
        }
    }

    private IEnumerator ImzayiCizerekGoster()
    {
        imzaCiziliyor = true;
        float gecen = 0f;

        while (gecen < yazmaSuresi)
        {
            gecen += Time.deltaTime;
            imgOyuncuImzasi.fillAmount = Mathf.Clamp01(gecen / yazmaSuresi);
            yield return null;
        }

        ImzayiTamamla();
    }

    private void ImzayiTamamla()
    {
        imzaCiziliyor = false;
        imzalandi = true;

        if (imgOyuncuImzasi != null)
            imgOyuncuImzasi.fillAmount = 1f;

        if (btnIseBasla != null)
            btnIseBasla.gameObject.SetActive(true);
    }

    public void OyunaBasla()
    {
        if (!imzalandi) return;
        SceneManager.LoadScene(oyunSahnesiAdi);
    }

    // Diger tum scriptlerden oyuncu ismine tek satirda ulasmak icin
    public static string OyuncuAdiniGetir(string varsayilanAd = "Pharmacist")
    {
        string kayitli = PlayerPrefs.GetString(OYUNCU_ADI_KEY, "");
        return string.IsNullOrWhiteSpace(kayitli) ? varsayilanAd : kayitli;
    }
}
*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SozlesmeManager : MonoBehaviour
{
    public const string OYUNCU_ADI_KEY = "OyuncuAdi";
    public const string SOZLESME_IMZALANDI_KEY = "SozlesmeImzalandi";

    [Header("Sahne Ayari")]
    public string oyunSahnesiAdi = "SampleScene"; // Asil oyun sahnenin adini yaz
    public GameObject sozlesmePaneli;             // MainMenu icindeki Panel_Sozlesme

    [Header("Isim Girisi")]
    public TMP_InputField inputIsim;
    public TextMeshProUGUI txtUyari;

    [Header("Imza Alani")]
    public Button btnImzaKutusu;
    public Image imgCerceve;           // Yanip sonecek kenarlik Image'i
    public GameObject txtImzaIpucu;    // "Tikla" yazisi
    public Image imgOyuncuImzasi;      // Oyuncunun imza PNG'si (Filled efektiyle cizilir)

    [Header("Imza Efekti (Animatorsuz)")]
    public bool yazmaEfektiKullan = true;
    public float yazmaSuresi = 0.65f;

    [Header("Devam Butonu")]
    public Button btnIseBasla;

    private bool imzalandi = false;
    private bool imzaCiziliyor = false;

    private void Start()
    {
        if (sozlesmePaneli != null) sozlesmePaneli.SetActive(false);

        if (btnImzaKutusu != null)
        {
            btnImzaKutusu.onClick.RemoveListener(ImzaKutusunaTiklandi);
            btnImzaKutusu.onClick.AddListener(ImzaKutusunaTiklandi);
        }

        if (btnIseBasla != null)
        {
            btnIseBasla.onClick.RemoveListener(OyunaBasla);
            btnIseBasla.onClick.AddListener(OyunaBasla);
            btnIseBasla.gameObject.SetActive(false);
        }

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.type = Image.Type.Filled;
            imgOyuncuImzasi.fillMethod = Image.FillMethod.Horizontal;
            imgOyuncuImzasi.fillOrigin = (int)Image.OriginHorizontal.Left;
            imgOyuncuImzasi.fillAmount = 0f;
            imgOyuncuImzasi.gameObject.SetActive(false);
        }

        if (txtUyari != null) txtUyari.text = "";
    }

    private void Update()
    {
        if (sozlesmePaneli == null || !sozlesmePaneli.activeSelf) return;

        if (imgCerceve != null)
        {
            bool isimVar = inputIsim != null && !string.IsNullOrWhiteSpace(inputIsim.text);
            Color c = imgCerceve.color;

            if (!imzalandi && isimVar)
                c.a = Mathf.Lerp(0.35f, 1f, Mathf.PingPong(Time.time * 2.2f, 1f));
            else if (!imzalandi)
                c.a = 0.25f;
            else
                c.a = 1f;

            imgCerceve.color = c;
        }
    }

    // MainMenu'deki START butonu bu metodu cagirir
    public void SozlesmeyiAc()
    {
        // Daha once imzalandiysa sozlesmeyi atla, direkt oyuna gir
        if (PlayerPrefs.GetInt(SOZLESME_IMZALANDI_KEY, 0) == 1)
        {
            SceneManager.LoadScene(oyunSahnesiAdi);
            return;
        }

        SozlesmePaneliniGoster();
    }

    // MainMenu'deki RESTART butonu bu metodu cagirir
    public void YenidenBaslatSozlesmeAc()
    {
        OyunPenceresi.Restart(YeniOyunuBaslat);
    }

    private void YeniOyunuBaslat()
    {
        try
        {
            SaveManager.KaydiSil();
        }
        catch (System.Exception e) when (e is System.IO.IOException || e is System.UnauthorizedAccessException)
        {
            Debug.LogWarning("Kayıt sıfırlanamadı: " + e.Message);
            OyunPenceresi.SifirlamaHatasi();
            return;
        }

        PlayerPrefs.DeleteKey(SOZLESME_IMZALANDI_KEY);
        PlayerPrefs.DeleteKey(OYUNCU_ADI_KEY);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SozlesmePaneliniGoster();
    }


    private void SozlesmePaneliniGoster()
    {
        StopAllCoroutines();
        imzalandi = false;
        imzaCiziliyor = false;

        if (inputIsim != null)
        {
            inputIsim.interactable = true;
            inputIsim.text = PlayerPrefs.GetString(OYUNCU_ADI_KEY, "");
        }

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.fillAmount = 0f;
            imgOyuncuImzasi.gameObject.SetActive(false);
        }

        if (txtImzaIpucu != null) txtImzaIpucu.SetActive(true);
        if (txtUyari != null) txtUyari.text = "";
        if (btnIseBasla != null) btnIseBasla.gameObject.SetActive(false);
        if (sozlesmePaneli != null) sozlesmePaneli.SetActive(true);
    }

    public void ImzaKutusunaTiklandi()
    {
        if (imzalandi || imzaCiziliyor) return;

        string girilenIsim = (inputIsim != null) ? inputIsim.text.Trim() : "";
        if (string.IsNullOrEmpty(girilenIsim))
        {
            if (txtUyari != null) txtUyari.text = "Please enter your name before signing.";
            return;
        }

        if (txtUyari != null) txtUyari.text = "";
        if (inputIsim != null) inputIsim.interactable = false;
        if (txtImzaIpucu != null) txtImzaIpucu.SetActive(false);

        PlayerPrefs.SetString(OYUNCU_ADI_KEY, girilenIsim);
        PlayerPrefs.Save();

        if (imgOyuncuImzasi != null)
        {
            imgOyuncuImzasi.gameObject.SetActive(true);

            if (yazmaEfektiKullan)
                StartCoroutine(ImzayiCizerekGoster());
            else
                ImzayiTamamla();
        }
        else
        {
            ImzayiTamamla();
        }
    }

    private IEnumerator ImzayiCizerekGoster()
    {
        imzaCiziliyor = true;
        float gecen = 0f;

        while (gecen < yazmaSuresi)
        {
            gecen += Time.unscaledDeltaTime;
            imgOyuncuImzasi.fillAmount = Mathf.Clamp01(gecen / yazmaSuresi);
            yield return null;
        }

        ImzayiTamamla();
    }

    private void ImzayiTamamla()
    {
        imzaCiziliyor = false;
        imzalandi = true;

        // Sozlesmenin imzalandigini kalici kaydet
        PlayerPrefs.SetInt(SOZLESME_IMZALANDI_KEY, 1);
        PlayerPrefs.Save();

        if (imgOyuncuImzasi != null)
            imgOyuncuImzasi.fillAmount = 1f;

        if (btnIseBasla != null)
            btnIseBasla.gameObject.SetActive(true);
    }

    public void OyunaBasla()
    {
        if (!imzalandi) return;
        SceneManager.LoadScene(oyunSahnesiAdi);
    }

    public static string OyuncuAdiniGetir(string varsayilanAd = "Pharmacist")
    {
        string kayitli = PlayerPrefs.GetString(OYUNCU_ADI_KEY, "");
        return string.IsNullOrWhiteSpace(kayitli) ? varsayilanAd : kayitli;
    }
}
