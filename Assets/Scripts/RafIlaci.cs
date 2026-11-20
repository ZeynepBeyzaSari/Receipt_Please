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

    public static bool satisModuAktif = false;
    public static List<RafIlaci> seciliIlaclar = new List<RafIlaci>();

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
        }
        else
        {
            SecimiKaldir();
        }
    }

    public void SecimiKaldir()
    {
        secildiMi = false;
        if (seciliIlaclar.Contains(this))
            seciliIlaclar.Remove(this);
        if (imgIlac != null)
            imgIlac.color = normalRenk;
    }

    public void GorseliGuncelle()
    {
        if (txtStok != null)
            txtStok.text = stok.ToString();

        if (stok <= 0 && imgIlac != null)
            imgIlac.color = new Color(1f, 1f, 1f, 0f);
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
        Debug.Log("SATIS GIRIS - Secili sayi: " + seciliIlaclar.Count);

        GameObject spawnNoktasi = GameObject.Find("Ilac_SpawnPoint");
        Canvas anaCanvasObj = Object.FindObjectOfType<Canvas>();

        int index = 0;
        foreach (var ilac in new List<RafIlaci>(seciliIlaclar))
        {
            if (ilac == null) continue;

            ilac.stok--;
            ilac.GorseliGuncelle();

            if (ilac.masaIlaciPrefab != null)
            {
                Transform parentHedef = anaCanvasObj != null ? anaCanvasObj.transform : null;
                GameObject klon = parentHedef != null
                    ? Instantiate(ilac.masaIlaciPrefab, parentHedef, false)
                    : Instantiate(ilac.masaIlaciPrefab);

                klon.SetActive(true);
                klon.transform.SetAsLastSibling();

                Image kopyaResim = klon.GetComponent<Image>();
                if (kopyaResim != null)
                {
                    if (ilac.imgIlac != null && ilac.imgIlac.sprite != null)
                        kopyaResim.sprite = ilac.imgIlac.sprite;
                    kopyaResim.color = Color.white;
                    if (kopyaResim.sprite != null)
                        kopyaResim.SetNativeSize();
                }

                if (spawnNoktasi != null)
                {
                    klon.transform.position = spawnNoktasi.transform.position + new Vector3(index * 0.6f, 0f, 0f);
                }
                klon.transform.localScale = Vector3.one;

                Debug.Log($"[RafIlaci] Klonlandi: {klon.name} | Parent: {(klon.transform.parent ? klon.transform.parent.name : "ROOT")}");
                index++;
            }
            else
            {
                Debug.LogWarning($"[RafIlaci] {ilac.name} uzerinde masaIlaciPrefab BOS!");
            }

            ilac.SecimiKaldir();
        }

        seciliIlaclar.Clear();
        satisModuAktif = false;
    }
}