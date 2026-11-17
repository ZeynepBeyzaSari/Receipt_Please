/*using UnityEngine;
using UnityEngine.EventSystems;

public enum RafTipi { Normal, Sogutucu }

public class EnvanterSlotu : MonoBehaviour, IDropHandler
{
    [Header("Bu Slot Hangi Dolapta?")]
    public RafTipi rafTipi; // Inspector'dan Ah�ap raf i�in Normal, Mavi raf i�in Sogutucu se�.

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            IlacSurukleme suruklenenIlac = eventData.pointerDrag.GetComponent<IlacSurukleme>();

            if (suruklenenIlac != null)
            {
                // KURAL KONTROL�: �la� so�uk zincir gerektiriyorsa ama raf normal ise REDDET
                if (suruklenenIlac.sogukZincirGerekli && rafTipi == RafTipi.Normal)
                {
                    Debug.Log("UYARI: Bu ila� (�rn: �ns�lin) sadece so�utucuda saklanabilir!");
                    return; // Fonksiyondan ��k, ilac� kabul etme
                }

                // Her �ey uygunsa ilac� bu slota yerle�tir
                suruklenenIlac.transform.SetParent(transform);
                suruklenenIlac.transform.localPosition = Vector3.zero;
            }
        }
    }
}*/
using UnityEngine;
using UnityEngine.EventSystems;

public enum RafTipi { Normal, Sogutucu }

public class EnvanterSlotu : MonoBehaviour, IDropHandler
{
    [Header("Bu Slot Hangi Dolapta?")]
    public RafTipi rafTipi;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            IlacSurukleme suruklenenIlac = eventData.pointerDrag.GetComponent<IlacSurukleme>();

            if (suruklenenIlac != null)
            {
                if (suruklenenIlac.sogukZincirGerekli && rafTipi == RafTipi.Normal)
                {
                    Debug.Log("UYARI: Bu ilac sadece sogutucuda saklanabilir!");
                    return;
                }

                suruklenenIlac.transform.SetParent(transform);
                suruklenenIlac.transform.localPosition = Vector3.zero;
            }
        }
    }
}