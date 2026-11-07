using UnityEngine;

public class DraggableItem : MonoBehaviour
{
    private Vector3 offset;
    private SpriteRenderer spriteRenderer;
    private int originalSortingOrder;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSortingOrder = spriteRenderer.sortingOrder;
    }

    // Fare objeye tıkladığında
    void OnMouseDown()
    {
        // Farenin dünya koordinatını alıp objenin merkeziyle arasındaki farkı hesaplıyoruz
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        offset = transform.position - mouseWorldPos;

        // Tutulan obje her şeyin üstünde görünsün
        spriteRenderer.sortingOrder = 100; 
    }

    // Fare basılı tutulup sürüklendiğinde
    void OnMouseDrag()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        transform.position = mouseWorldPos + offset;
    }

    // Fare bırakıldığında
    void OnMouseUp()
    {
        // İşlem bitince orijinal katman sırasına geri dön (gelişmiş versiyonda en son bırakılan en üstte kalacak şekilde dinamik bir order sistemi yazabilirsin)
        spriteRenderer.sortingOrder = originalSortingOrder; 
    }
}