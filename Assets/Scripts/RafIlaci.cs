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
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RafIlaci : MonoBehaviour, IPointerClickHandler
{
    [Header("Stok Ayarları")]
    public int stok = 5;
    public TextMeshProUGUI txtStok;
    private Image imgIlac;

    [Header("Masaya/Müşterinin Önüne Klonlanacak Prefab")]
    public GameObject masaIlaciPrefab; // Hangi ilacın masada çıkacağı
    private static Transform anaCanvas;

    [Header("Seçim Görseli")]
    public Color normalRenk = Color.white;
    public Color seciliRenk = new Color(1f, 1f, 0.5f, 1f); // Seçildiğinde sarımsı/parlak olsun
    private bool secildiMi = false;

    // CustomerManager.cs'in doğrudan eriştiği static değişkenler ve liste
    public static bool satisModuAktif = false;
    public static List<RafIlaci> seciliIlaclar = new List<RafIlaci>();

    private void Awake()
    {
        imgIlac = GetComponent<Image>();
        if (anaCanvas == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) anaCanvas = canvas.rootCanvas.transform;
        }
    }

    private void Start()
    {
        GorseliGuncelle();
    }

    // Raftaki ilaca tıklandığında çalışır
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!satisModuAktif) return;
        if (stok <= 0) return;

        secildiMi = !secildiMi;

        if (secildiMi)
        {
            if (!seciliIlaclar.Contains(this))
            {
                seciliIlaclar.Add(this);
                if (imgIlac != null) imgIlac.color = seciliRenk;
            }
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
        {
            seciliIlaclar.Remove(this);
        }
        if (imgIlac != null) imgIlac.color = normalRenk;
    }

    public void GorseliGuncelle()
    {
        if (txtStok != null) txtStok.text = stok.ToString();

        if (stok <= 0 && imgIlac != null)
        {
            imgIlac.color = new Color(1, 1, 1, 0); // Stok biterse rafı şeffaf yap
        }
    }

    // ==========================================
    // CUSTOMER MANAGER TARAFINDAN ÇAĞRILAN KÖPRÜLER
    // ==========================================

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
        // Sahnedeki ana Canvas'ı buluyoruz
        Canvas anaCanvasObj = Object.FindObjectOfType<Canvas>();

        foreach (var ilac in new List<RafIlaci>(seciliIlaclar))
        {
            if (ilac != null)
            {
                // 1. Stoktan düş
                ilac.stok--;
                ilac.GorseliGuncelle();

                // 2. Masada/müşterinin önünde ilacı klonla (spawn et)
                if (ilac.masaIlaciPrefab != null && anaCanvasObj != null)
                {
                    GameObject klonIlac = Instantiate(ilac.masaIlaciPrefab, anaCanvasObj.transform, false);
                    klonIlac.transform.SetAsLastSibling();

                    // İlacın görselini raftaki ilaçla eşitle
                    Image kopyaResim = klonIlac.GetComponent<Image>();
                    if (kopyaResim != null && ilac.imgIlac != null)
                    {
                        kopyaResim.sprite = ilac.imgIlac.sprite;
                        kopyaResim.color = Color.white;

                        // İŞTE BURASI: Eşyanın orijinal 1:1 boyutunu (native size) korumasını sağlar!
                        kopyaResim.SetNativeSize();
                    }

                    // Konum ve ölçek ayarı
                    RectTransform rect = klonIlac.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        rect.anchoredPosition = Vector2.zero; // Masanın ortasına konumlandırır
                        rect.localScale = Vector3.one;
                    }

                    Debug.Log(ilac.gameObject.name + " başarıyla 1:1 orijinal boyutunda masada klonlandı!");
                }
                else
                {
                    Debug.LogWarning("HATA: Masa İlacı Prefab'ı boş veya sahnede Canvas bulunamadı!");
                }

                ilac.SecimiKaldir();
            }
        }
        seciliIlaclar.Clear();
        satisModuAktif = false;
    }
}