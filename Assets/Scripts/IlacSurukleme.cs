/*using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class IlacSurukleme : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("�la� �zellikleri")]
    public bool sogukZincirGerekli; // �ns�lin/A�� ise tikle, normal hap ise tiki kald�r.

    private Transform orijinalEbeveyn;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        orijinalEbeveyn = transform.parent; // Eski yeri haf�zaya al

        // S�r�klerken her �eyin en �st�nde g�r�nmesi i�in Canvas'�n en alt�na (ekranda en �ne) al
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();

        // S�r�klerken farenin ilac�n arkas�ndaki bo� slotlar� alg�layabilmesi i�in ���nlar� kapat
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // �lac� farenin pozisyonuna takip ettir
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // B�rak�nca tekrar t�klanabilir/etkile�imli yap

        // E�er ila� masaya/slota de�il de bo�lu�a b�rak�ld�ysa veya reddedildiyse (�rn: ins�lin ah�aba)
        if (transform.parent == transform.root)
        {
            // Eski yuvas�na geri g�nder
            transform.SetParent(orijinalEbeveyn);
            transform.localPosition = Vector3.zero;
        }
    }
}*/
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class IlacSurukleme : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Ilac Ozellikleri")]
    public bool sogukZincirGerekli;

    private Transform orijinalEbeveyn;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        orijinalEbeveyn = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (transform.parent == transform.root)
        {
            transform.SetParent(orijinalEbeveyn);
            transform.localPosition = Vector3.zero;
        }
    }
}