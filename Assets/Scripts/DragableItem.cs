/*using UnityEngine;
using UnityEngine.Rendering; // SortingGroup için gerekli

public class DraggableItem : MonoBehaviour
{
    private Vector3 offset;
    private SpriteRenderer spriteRenderer;
    private SortingGroup sortingGroup;
    private Canvas cardCanvas;

    // Tüm objelerin ortaklaşa artıracağı global en üst katman değeri
    private static int globalTopOrder = 100;

    [Header("Masa Sınırları (Otomatik Alınır)")]
    public string masaTagAdi = "Table"; // Masanın inspector'daki ismi veya Tag'i
    private Bounds masaSinirlari;
    private bool sinirlarBulundu = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Kartın üzerindeki SortingGroup ve Canvas bileşenlerini alıyoruz
        sortingGroup = GetComponent<SortingGroup>();
        if (sortingGroup == null)
            sortingGroup = GetComponentInChildren<SortingGroup>();

        cardCanvas = GetComponentInChildren<Canvas>();

        // Başlangıçta sahnedeki mevcut sıralamayı global sayacımızla eşitleyelim
        int currentOrder = 0;
        if (sortingGroup != null) currentOrder = sortingGroup.sortingOrder;
        else if (spriteRenderer != null) currentOrder = spriteRenderer.sortingOrder;

        if (currentOrder > globalTopOrder)
        {
            globalTopOrder = currentOrder;
        }

        // Oyun başladığında masanın sınırlarını otomatik olarak hesapla
        MasaSinirlariniBul();
    }

    void MasaSinirlariniBul()
    {
        GameObject masaObjesi = GameObject.Find(masaTagAdi);
        if (masaObjesi != null)
        {
            SpriteRenderer masaSprite = masaObjesi.GetComponent<SpriteRenderer>();
            if (masaSprite != null)
            {
                masaSinirlari = masaSprite.bounds;
                sinirlarBulundu = true;
            }
        }
    }

    // Fare objeye tıkladığında
    void OnMouseDown()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        offset = transform.position - mouseWorldPos;

        // Her tıklandığında küresel sayacı 1 artırıp hem gruba hem de yazı canvas'ına veriyoruz.
        globalTopOrder++;

        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = globalTopOrder;
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = globalTopOrder;
        }

        // Yazıların her zaman kartın hemen 1 katman önünde ve görünür olmasını sağla
        if (cardCanvas != null)
        {
            cardCanvas.overrideSorting = true;
            cardCanvas.sortingOrder = globalTopOrder + 1;
        }
    }

    // Fare basılı tutulup sürüklendiğinde
    void OnMouseDrag()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        
        Vector3 targetPosition = mouseWorldPos + offset;

        // Masanın dışına çıkmasını otomatik olarak engelle (Clamp)
        if (sinirlarBulundu)
        {
            float paddingX = 0.5f; // Kağıt masadan tamamen taşmasın diye pay
            float paddingY = 0.5f;

            targetPosition.x = Mathf.Clamp(targetPosition.x, masaSinirlari.min.x + paddingX, masaSinirlari.max.x - paddingX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, masaSinirlari.min.y + paddingY, masaSinirlari.max.y - paddingY);
        }

        transform.position = targetPosition;
    }

    // Fare bırakıldığında sırayı ESKİYE DÖNDÜRMÜYORUZ, önde kalmaya devam ediyor.
    void OnMouseUp()
    {
        // İstediğin ek bırakma (drop) mantıklarını buraya ekleyebilirsin.
    }
}*/
using UnityEngine;
using UnityEngine.Rendering;

public class DraggableItem : MonoBehaviour
{
    private Vector3 offset;
    private SpriteRenderer spriteRenderer;
    private SortingGroup sortingGroup;

    // Tum objelerin ortaklasacagi global en ust katman ve aktif scale objesi
    private static int globalTopOrder = 100;
    private static DraggableItem aktifScaleObjesi = null;
    private static int sonSagTikFrame = -1;

    [Header("Masa Sinirlari (Otomatik Alinir)")]
    public string masaTagAdi = "Table";
    private Bounds masaSinirlari;
    private bool sinirlarBulundu = false;

    [Header("Scale (Buyutme) Modu Ayarlari")]
    public float minScaleCarpan = 0.8f;   // Orijinal boyutunun en fazla ne kadar kuculebilecegi
    public float maxScaleCarpan = 2.0f;   // Orijinal boyutunun en fazla ne kadar buyuyebilecegi
    public float buyutmeHizi = 0.15f;     // Fare tekerlegi hassasiyeti
    public Color scaleModuRengi = new Color(0.85f, 0.95f, 1f, 1f); // Mod acikken hafif vurgu rengi

    private Vector3 orijinalScale;
    private float mevcutCarpan = 1f;
    private bool scaleModuAktif = false;

    void Start()
    {
        orijinalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();

        sortingGroup = GetComponent<SortingGroup>();
        if (sortingGroup == null)
            sortingGroup = GetComponentInChildren<SortingGroup>();

        int currentOrder = 0;
        if (sortingGroup != null) currentOrder = sortingGroup.sortingOrder;
        else if (spriteRenderer != null) currentOrder = spriteRenderer.sortingOrder;

        if (currentOrder > globalTopOrder)
        {
            globalTopOrder = currentOrder;
        }

        MasaSinirlariniBul();
    }

    void MasaSinirlariniBul()
    {
        GameObject masaObjesi = GameObject.Find(masaTagAdi);
        if (masaObjesi != null)
        {
            SpriteRenderer masaSprite = masaObjesi.GetComponent<SpriteRenderer>();
            if (masaSprite != null)
            {
                masaSinirlari = masaSprite.bounds;
                sinirlarBulundu = true;
            }
        }
    }

    void Update()
    {
        if (PCPowerController.GirdiKilitli) return;
        // Sag tik kontrolu (Ust uste binen kagitlarda sadece en usttekini secer)
        if (Input.GetMouseButtonDown(1) && sonSagTikFrame != Time.frameCount)
        {
            sonSagTikFrame = Time.frameCount;
            EnUsttekiKagidaSagTikla();
        }

        // Sadece bu objede Scale Modu aciksa fare tekerlegi ile boyutlandir
        if (scaleModuAktif)
        {
            float scroll = Input.mouseScrollDelta.y;

            // Alternatif olarak klavyeden + ve - tuslari da desteklenir
            if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
                scroll += Time.deltaTime * 5f;
            if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
                scroll -= Time.deltaTime * 5f;

            if (Mathf.Abs(scroll) > 0.001f)
            {
                mevcutCarpan += scroll * buyutmeHizi;
                mevcutCarpan = Mathf.Clamp(mevcutCarpan, minScaleCarpan, maxScaleCarpan);
            }

            Vector3 hedefScale = orijinalScale * mevcutCarpan;
            transform.localScale = Vector3.Lerp(transform.localScale, hedefScale, Time.deltaTime * 15f);
        }
    }

    private static void EnUsttekiKagidaSagTikla()
    {
        if (Camera.main == null) return;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 nokta = new Vector2(mouseWorldPos.x, mouseWorldPos.y);

        Collider2D[] temasEdenler = Physics2D.OverlapPointAll(nokta);
        DraggableItem enUstObje = null;
        int enYuksekSira = int.MinValue;

        foreach (Collider2D col in temasEdenler)
        {
            DraggableItem item = col.GetComponent<DraggableItem>();
            if (item == null) item = col.GetComponentInParent<DraggableItem>();

            if (item != null)
            {
                int sira = item.SiraDegeriniGetir();
                if (sira > enYuksekSira)
                {
                    enYuksekSira = sira;
                    enUstObje = item;
                }
            }
        }

        if (enUstObje != null)
        {
            enUstObje.SagTikIleModDegistir();
        }
    }

    private int SiraDegeriniGetir()
    {
        if (sortingGroup != null) return sortingGroup.sortingOrder;
        if (spriteRenderer != null) return spriteRenderer.sortingOrder;
        return 0;
    }

    public void SagTikIleModDegistir()
    {
        if (scaleModuAktif)
        {
            // Zaten aciksa kapat ve orijinal boyutuna don
            ScaleModunuKapat();
        }
        else
        {
            // Baska bir kagitta scale modu aciksa once onu kapat
            if (aktifScaleObjesi != null && aktifScaleObjesi != this)
            {
                aktifScaleObjesi.ScaleModunuKapat();
            }

            ScaleModunuAc();
        }
    }

    private void ScaleModunuAc()
    {
        scaleModuAktif = true;
        aktifScaleObjesi = this;
        OneGetir();

        if (spriteRenderer != null)
            spriteRenderer.color = scaleModuRengi;
    }

    public void ScaleModunuKapat()
    {
        scaleModuAktif = false;
        mevcutCarpan = 1f;
        transform.localScale = orijinalScale;

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        if (aktifScaleObjesi == this)
            aktifScaleObjesi = null;
    }

    private void OneGetir()
    {
        globalTopOrder++;

        if (sortingGroup != null)
            sortingGroup.sortingOrder = globalTopOrder;
        else if (spriteRenderer != null)
            spriteRenderer.sortingOrder = globalTopOrder;
    }

    void OnMouseDown()
    {
        if (PCPowerController.GirdiKilitli) return;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        offset = transform.position - mouseWorldPos;

        OneGetir();
    }

    void OnMouseDrag()
    {
        if (PCPowerController.GirdiKilitli) return;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector3 targetPosition = mouseWorldPos + offset;

        if (sinirlarBulundu)
        {
            float paddingX = 0.5f;
            float paddingY = 0.5f;

            targetPosition.x = Mathf.Clamp(targetPosition.x, masaSinirlari.min.x + paddingX, masaSinirlari.max.x - paddingX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, masaSinirlari.min.y + paddingY, masaSinirlari.max.y - paddingY);
        }

        transform.position = targetPosition;
    }

    private void OnDestroy()
    {
        if (aktifScaleObjesi == this)
            aktifScaleObjesi = null;
    }
}