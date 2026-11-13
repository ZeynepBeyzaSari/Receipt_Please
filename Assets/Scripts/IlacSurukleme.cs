using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class IlacSurukleme : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Ýlaç Özellikleri")]
    public bool sogukZincirGerekli; // Ýnsülin/Aþý ise tikle, normal hap ise tiki kaldýr.

    private Transform orijinalEbeveyn;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        orijinalEbeveyn = transform.parent; // Eski yeri hafýzaya al

        // Sürüklerken her þeyin en üstünde görünmesi için Canvas'ýn en altýna (ekranda en öne) al
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();

        // Sürüklerken farenin ilacýn arkasýndaki boþ slotlarý algýlayabilmesi için ýþýnlarý kapat
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Ýlacý farenin pozisyonuna takip ettir
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // Býrakýnca tekrar týklanabilir/etkileþimli yap

        // Eðer ilaç masaya/slota deðil de boþluða býrakýldýysa veya reddedildiyse (örn: insülin ahþaba)
        if (transform.parent == transform.root)
        {
            // Eski yuvasýna geri gönder
            transform.SetParent(orijinalEbeveyn);
            transform.localPosition = Vector3.zero;
        }
    }
}