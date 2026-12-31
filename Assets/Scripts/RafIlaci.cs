/*using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RafIlaci : MonoBehaviour, IPointerClickHandler
{
    [Header("Ilac Kimligi ve Stok Ayarlari")]
    public string ilacAdi; // ParaVeIlacManager ve Recete listesiyle ayni isim olmalidir
    public int stok = 5;
    public TextMeshProUGUI txtStok;
    private Image imgIlac;

    [Header("Masaya Klonlanacak Prefab")]
    public GameObject masaIlaciPrefab;

    [Header("Secim Gorseli")]
    public Color normalRenk = Color.white;
    public Color seciliRenk = new Color(1f, 1f, 0.5f, 1f);
    private bool secildiMi = false;
    private GameObject masadakiKlon;

    public static bool satisModuAktif = false;
    public static List<RafIlaci> seciliIlaclar = new List<RafIlaci>();
    public static List<GameObject> aktifMasaKlonlari = new List<GameObject>();

    private void Awake()
    {
        imgIlac = GetComponent<Image>();
    }

    private void Start()
    {
        GorseliGuncelle();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!satisModuAktif || stok <= 0) return;

        secildiMi = !secildiMi;

        if (secildiMi)
        {
            if (!seciliIlaclar.Contains(this))
                seciliIlaclar.Add(this);

            if (imgIlac != null)
                imgIlac.color = seciliRenk;

            MasayaKlonOlustur();
        }
        else
        {
            SecimiKaldir();
        }
    }

    private void MasayaKlonOlustur()
    {
        if (masaIlaciPrefab == null || masadakiKlon != null) return;

        // Rastgele Canvas secmek yerine dogrudan WorldSpace olan EnvanterCanvas'i hedefle
        GameObject envanterCanvasObj = GameObject.Find("EnvanterCanvas");
        Transform parentT = envanterCanvasObj != null ? envanterCanvasObj.transform : null;

        if (parentT == null)
        {
            Canvas[] tumCanvaslar = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (var c in tumCanvaslar)
            {
                if (c != null && c.gameObject.activeInHierarchy && c.renderMode == RenderMode.WorldSpace)
                {
                    parentT = c.transform;
                    break;
                }
            }
        }

        masadakiKlon = parentT != null
            ? Instantiate(masaIlaciPrefab, parentT, false)
            : Instantiate(masaIlaciPrefab);

        masadakiKlon.SetActive(true);
        masadakiKlon.transform.SetAsLastSibling();
        masadakiKlon.transform.localScale = Vector3.one;

        Image kopyaResim = masadakiKlon.GetComponent<Image>();
        if (kopyaResim != null)
        {
            if (imgIlac != null && imgIlac.sprite != null)
                kopyaResim.sprite = imgIlac.sprite;

            kopyaResim.color = Color.white;
        }

        aktifMasaKlonlari.Add(masadakiKlon);
        KlonlariHizala();
    }

    public static void KlonlariHizala()
    {
        GameObject spawnObj = GameObject.Find("Ilac_SpawnPoint");
        if (spawnObj == null) return;

        aktifMasaKlonlari.RemoveAll(k => k == null);
        for (int i = 0; i < aktifMasaKlonlari.Count; i++)
        {
            aktifMasaKlonlari[i].transform.rotation = Quaternion.identity;
            aktifMasaKlonlari[i].transform.localScale = Vector3.one;
            aktifMasaKlonlari[i].transform.position = spawnObj.transform.position + new Vector3(i * 1.2f, 0f, 0f);
        }
    }

    public void SecimiKaldir()
    {
        secildiMi = false;
        if (seciliIlaclar.Contains(this))
            seciliIlaclar.Remove(this);

        if (imgIlac != null && stok > 0)
            imgIlac.color = normalRenk;

        if (masadakiKlon != null)
        {
            aktifMasaKlonlari.Remove(masadakiKlon);
            Destroy(masadakiKlon);
            masadakiKlon = null;
            KlonlariHizala();
        }
    }

    public void GorseliGuncelle()
    {
        if (txtStok != null)
            txtStok.text = stok.ToString();

        if (stok <= 0 && imgIlac != null)
            imgIlac.color = new Color(1f, 1f, 1f, 0f);
        else if (imgIlac != null && !secildiMi)
            imgIlac.color = normalRenk;
    }

    public static void SatisModunuAc()
    {
        SatisModunuKapat();
        satisModuAktif = true;
    }

    public static void SatisModunuKapat()
    {
        satisModuAktif = false;
        foreach (var ilac in new List<RafIlaci>(seciliIlaclar))
        {
            if (ilac != null) ilac.SecimiKaldir();
        }
        seciliIlaclar.Clear();
    }

    public static void SeciliIlaclariSat()
    {
        foreach (var ilac in new List<RafIlaci>(seciliIlaclar))
        {
            if (ilac == null) continue;

            if (ilac.stok > 0)
                ilac.stok--;

            ilac.secildiMi = false;
            ilac.masadakiKlon = null;
            ilac.GorseliGuncelle();
        }

        seciliIlaclar.Clear();
        satisModuAktif = false;
    }

    public static void MasadakiIlaclariTemizle()
    {
        foreach (var klon in aktifMasaKlonlari)
        {
            if (klon != null) Destroy(klon);
        }
        aktifMasaKlonlari.Clear();
    }
}*/
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RafIlaci : MonoBehaviour, IPointerClickHandler
{
    [Header("Ilac Kimligi ve Stok Ayarlari")]
    public string ilacAdi; // ParaVeIlacManager ve Recete listesiyle ayni isim olmalidir
    public int stok = 5;
    public TextMeshProUGUI txtStok;
    private Image imgIlac;

    [Header("Masaya Klonlanacak Prefab")]
    public GameObject masaIlaciPrefab;

    [Header("Secim Gorseli")]
    public Color normalRenk = Color.white;
    public Color seciliRenk = new Color(1f, 1f, 0.5f, 1f);
    private bool secildiMi = false;
    private readonly List<GameObject> klonlar = new List<GameObject>();

    public static bool satisModuAktif = false;
    public static List<RafIlaci> seciliIlaclar = new List<RafIlaci>();
    public static List<GameObject> aktifMasaKlonlari = new List<GameObject>();

    private void Awake()
    {
        imgIlac = GetComponent<Image>();
    }

    private void Start()
    {
        GorseliGuncelle();
    }

    public bool SeciliMi()
    {
        return secildiMi;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (PCPowerController.GirdiKilitli || !satisModuAktif || stok <= 0) return;

        var tutorial = TutorialManager.Instance;
        if (tutorial != null && tutorial.tutorialAktif &&
            (!tutorial.BeklenenEylemMi(TutorialBeklenenEylem.RaftanIlacSec) || tutorial.denemeRafi != this)) return;

        // Sol tık seçimi açar/kapatır. Shift ile aynı üründen bir adet daha ayır.
        if (eventData != null && eventData.button != PointerEventData.InputButton.Left) return;
        SecimiGuncelle(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
    }

    private void SecimiGuncelle(bool ekAdet)
    {
        if (secildiMi && !ekAdet)
        {
            SecimiKaldir();
            return;
        }
        int ayrilan = 0;
        foreach (var raf in seciliIlaclar)
            if (raf == this) ayrilan++;
        if (ayrilan >= stok) return;
        secildiMi = true;
        seciliIlaclar.Add(this);
        if (imgIlac != null) imgIlac.color = seciliRenk;
        MasayaKlonOlustur();
        var tutorial = TutorialManager.Instance;
        if (tutorial != null && tutorial.tutorialAktif)
            tutorial.OlayBildir(TutorialBeklenenEylem.RaftanIlacSec, ilacAdi);
    }

    private void MasayaKlonOlustur()
    {
        if (masaIlaciPrefab == null) return;

        GameObject envanterCanvasObj = GameObject.Find("EnvanterCanvas");
        Transform parentT = envanterCanvasObj != null ? envanterCanvasObj.transform : null;

        if (parentT == null)
        {
            Canvas[] tumCanvaslar = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (var c in tumCanvaslar)
            {
                if (c != null && c.gameObject.activeInHierarchy && c.renderMode == RenderMode.WorldSpace)
                {
                    parentT = c.transform;
                    break;
                }
            }
        }

        var masadakiKlon = parentT != null
            ? Instantiate(masaIlaciPrefab, parentT, false)
            : Instantiate(masaIlaciPrefab);

        masadakiKlon.SetActive(true);
        masadakiKlon.transform.SetAsLastSibling();
        masadakiKlon.transform.localScale = Vector3.one;

        Image kopyaResim = masadakiKlon.GetComponent<Image>();
        if (kopyaResim != null)
        {
            if (imgIlac != null && imgIlac.sprite != null)
                kopyaResim.sprite = imgIlac.sprite;

            kopyaResim.color = Color.white;
        }

        klonlar.Add(masadakiKlon);
        aktifMasaKlonlari.Add(masadakiKlon);
        KlonlariHizala();
    }

    public static void KlonlariHizala()
    {
        GameObject spawnObj = GameObject.Find("Ilac_SpawnPoint");
        if (spawnObj == null) return;

        aktifMasaKlonlari.RemoveAll(k => k == null);
        for (int i = 0; i < aktifMasaKlonlari.Count; i++)
        {
            aktifMasaKlonlari[i].transform.rotation = Quaternion.identity;
            aktifMasaKlonlari[i].transform.localScale = Vector3.one;
            aktifMasaKlonlari[i].transform.position = spawnObj.transform.position + new Vector3(i * 1.2f, 0f, 0f);
        }
    }

    public void SecimiKaldir()
    {
        secildiMi = false;
        seciliIlaclar.RemoveAll(raf => raf == this);
        foreach (var klon in klonlar)
        {
            aktifMasaKlonlari.Remove(klon);
            if (klon != null) Destroy(klon);
        }
        klonlar.Clear();
        GorseliGuncelle();
        KlonlariHizala();
    }

    public void GorseliGuncelle()
    {
        if (txtStok != null)
            txtStok.text = stok.ToString();

        if (stok <= 0 && imgIlac != null)
            imgIlac.color = new Color(1f, 1f, 1f, 0f);
        else if (imgIlac != null && !secildiMi)
            imgIlac.color = normalRenk;
    }

    public static void SatisModunuAc()
    {
        SatisModunuKapat();
        satisModuAktif = true;
    }

    public static void SatisModunuKapat()
    {
        satisModuAktif = false;
        foreach (var ilac in new HashSet<RafIlaci>(seciliIlaclar))
        {
            if (ilac != null) ilac.SecimiKaldir();
        }
        seciliIlaclar.Clear();
    }

    public static void SeciliIlaclariSat()
    {
        if (!satisModuAktif || PCPowerController.GirdiKilitli) return;
        foreach (var ilac in seciliIlaclar)
            if (ilac != null && ilac.stok > 0) ilac.stok--;

        SatisModunuKapat();
    }

    public static void MasadakiIlaclariTemizle()
    {
        foreach (var klon in aktifMasaKlonlari)
        {
            if (klon != null) Destroy(klon);
        }
        aktifMasaKlonlari.Clear();
    }
}