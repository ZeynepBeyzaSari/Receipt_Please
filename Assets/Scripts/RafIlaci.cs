/*using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class RafIlaci : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static bool satisSecimModu = false;
    public static List<RafIlaci> seciliIlaclar = new List<RafIlaci>();

    [Header("Stok Ayarlari")]
    public int stok = 5;
    public TextMeshProUGUI txtStok;

    [Header("Secim Parlatici (Opsiyonel Ozel Obje)")]
    public GameObject parlakIsaret;

    [Header("Masaya Uretilecek Ilac")]
    public GameObject masaIlaciPrefab;

    private Image imgIlac;
    private Outline parlakCerceve;
    private GameObject suruklenenKopya;
    private Transform anaCanvas;
    private bool seciliMi = false;

    private void Awake()
    {
        imgIlac = GetComponent<Image>();
        Canvas rootC = GetComponentInParent<Canvas>();
        if (rootC != null) anaCanvas = rootC.rootCanvas.transform;

        // Otomatik parlak cerceve bileseni hazirla
        parlakCerceve = GetComponent<Outline>();
        if (parlakCerceve == null)
            parlakCerceve = gameObject.AddComponent<Outline>();

        parlakCerceve.effectColor = new Color(1f, 0.92f, 0.1f, 1f); // Parlak sari isik
        parlakCerceve.effectDistance = new Vector2(4f, -4f);
        parlakCerceve.enabled = false;

        if (parlakIsaret != null) parlakIsaret.SetActive(false);
    }

    private void Start()
    {
        GorseliGuncelle();
    }

    public static void SatisModunuAc()
    {
        SatisModunuKapat();
        satisSecimModu = true;
    }

    public static void SatisModunuKapat()
    {
        for (int i = seciliIlaclar.Count - 1; i >= 0; i--)
        {
            if (seciliIlaclar[i] != null)
                seciliIlaclar[i].SecimiKaldir();
        }
        seciliIlaclar.Clear();
        satisSecimModu = false;
    }

    public static void SeciliIlaclariSat()
    {
        for (int i = seciliIlaclar.Count - 1; i >= 0; i--)
        {
            RafIlaci ilac = seciliIlaclar[i];
            if (ilac != null)
            {
                if (ilac.stok > 0)
                {
                    ilac.stok--;
                    ilac.GorseliGuncelle();
                }
                ilac.SecimiKaldir();
            }
        }
        seciliIlaclar.Clear();
        satisSecimModu = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Sadece "Sat" butonuna basildiktan sonraki secim modunda tiklanabilir
        if (!satisSecimModu || stok <= 0) return;

        if (!seciliMi)
        {
            seciliMi = true;
            if (!seciliIlaclar.Contains(this)) seciliIlaclar.Add(this);
            ParlakligiAyarla(true);
        }
        else
        {
            SecimiKaldir();
            seciliIlaclar.Remove(this);
        }
    }

    public void SecimiKaldir()
    {
        seciliMi = false;
        ParlakligiAyarla(false);
    }

    private void ParlakligiAyarla(bool aktif)
    {
        if (parlakCerceve != null) parlakCerceve.enabled = aktif;
        if (parlakIsaret != null) parlakIsaret.SetActive(aktif);
        if (imgIlac != null && stok > 0)
        {
            imgIlac.color = aktif ? new Color(1f, 1f, 0.75f, 1f) : Color.white;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Satis secim modundayken suruklemeyi engelle, sadece tiklama calissin
        if (satisSecimModu) return;

        if (stok > 0 && masaIlaciPrefab != null && anaCanvas != null)
        {
            stok--;
            GorseliGuncelle();

            suruklenenKopya = Instantiate(masaIlaciPrefab, anaCanvas);
            suruklenenKopya.transform.SetAsLastSibling();
            suruklenenKopya.transform.position = Input.mousePosition;

            Image kopyaResim = suruklenenKopya.GetComponent<Image>();
            if (kopyaResim != null)
            {
                kopyaResim.sprite = imgIlac.sprite;
                kopyaResim.color = Color.white;
                kopyaResim.raycastTarget = false;
            }

            CanvasGroup cg = suruklenenKopya.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (suruklenenKopya != null)
            suruklenenKopya.transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (suruklenenKopya != null)
        {
            Image kopyaResim = suruklenenKopya.GetComponent<Image>();
            if (kopyaResim != null) kopyaResim.raycastTarget = true;

            CanvasGroup cg = suruklenenKopya.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = true;

            suruklenenKopya = null;
        }
    }

    private void GorseliGuncelle()
    {
        if (txtStok != null) txtStok.text = stok.ToString();

        if (imgIlac != null)
        {
            imgIlac.color = (stok <= 0) ? new Color(1, 1, 1, 0) : Color.white;
        }
    }
}*/
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RafIlaci : MonoBehaviour, IPointerClickHandler
{
    [Header("Stok Ayarlari")]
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
        satisModuAktif = true;
        seciliIlaclar.Clear();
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
}