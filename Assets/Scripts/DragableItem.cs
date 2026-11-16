/*using UnityEngine;

public class DraggableItem : MonoBehaviour
{
    private Vector3 offset;
    private SpriteRenderer spriteRenderer;

    // Tüm objelerin ortaklaşa artıracağı global en üst katman değeri
    private static int globalTopOrder = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Başlangıçta sahnedeki mevcut sırasını global sayacımızla eşitleyelim
        if (spriteRenderer.sortingOrder > globalTopOrder)
        {
            globalTopOrder = spriteRenderer.sortingOrder;
        }
    }

    // Fare objeye tıkladığında
    void OnMouseDown()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        offset = transform.position - mouseWorldPos;

        // Her tıklandığında küresel sayacı 1 artırıp bu objeye veriyoruz.
        // Böylece en son tıklanan obje her zaman en yüksek değere sahip olur.
        globalTopOrder++;
        spriteRenderer.sortingOrder = globalTopOrder; 
    }

    // Fare basılı tutulup sürüklendiğinde
    void OnMouseDrag()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        transform.position = mouseWorldPos + offset;
    }

    // Fare bırakıldığında sırayı ESKİYE DÖNDÜRMÜYORUZ, önde kalmaya devam ediyor.
    void OnMouseUp()
    {
        // İstediğiniz ek bırakma (drop) mantıklarını buraya ekleyebilirsiniz.
    }
}*/
using UnityEngine;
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
}