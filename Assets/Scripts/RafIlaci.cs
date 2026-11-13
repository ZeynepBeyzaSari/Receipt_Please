using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class RafIlaci : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Stok Ayarlarý")]
    public int stok = 5;
    public TextMeshProUGUI txtStok;
    private Image imgIlac;

    [Header("Masaya Üretilecek Ýlaç")]
    public GameObject masaIlaciPrefab;
    private GameObject suruklenenKopya;
    private Transform anaCanvas;

    private void Awake()
    {
        imgIlac = GetComponent<Image>();
        // Doðrudan içinde bulunduðumuz ana Canvas'ý buluyoruz
        anaCanvas = GetComponentInParent<Canvas>().rootCanvas.transform;
    }

    private void Start()
    {
        GorseliGuncelle();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (stok > 0)
        {
            stok--;
            GorseliGuncelle();

            // 1. Masaya gidecek kopyayý ana Canvas altýnda üret
            suruklenenKopya = Instantiate(masaIlaciPrefab, anaCanvas);
            suruklenenKopya.transform.SetAsLastSibling();
            suruklenenKopya.transform.position = Input.mousePosition;

            // 2. Görseli raftakiyle ayný yap ve raycast'ini kapat (farenin altýný engellemesin)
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
        // Fareyi hareket ettirdikçe kopya farenin ucundan ayrýlmasýn
        if (suruklenenKopya != null)
        {
            suruklenenKopya.transform.position = Input.mousePosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Masaya býrakýnca kopyayý serbest býrak
        if (suruklenenKopya != null)
        {
            Image kopyaResim = suruklenenKopya.GetComponent<Image>();
            if (kopyaResim != null)
            {
                kopyaResim.raycastTarget = true;
            }

            CanvasGroup cg = suruklenenKopya.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = true;

            suruklenenKopya = null;
        }
    }

    private void GorseliGuncelle()
    {
        if (txtStok != null) txtStok.text = stok.ToString();

        if (stok <= 0)
        {
            imgIlac.color = new Color(1, 1, 1, 0); // Stok biterse þeffaflaþ
        }
    }
}
