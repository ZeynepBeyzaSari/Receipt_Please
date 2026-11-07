using UnityEngine;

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
}