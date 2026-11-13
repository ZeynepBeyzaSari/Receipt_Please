using UnityEngine;
using UnityEngine.EventSystems;

public enum RafTipi { Normal, Sogutucu }

public class EnvanterSlotu : MonoBehaviour, IDropHandler
{
    [Header("Bu Slot Hangi Dolapta?")]
    public RafTipi rafTipi; // Inspector'dan Ahþap raf için Normal, Mavi raf için Sogutucu seç.

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            IlacSurukleme suruklenenIlac = eventData.pointerDrag.GetComponent<IlacSurukleme>();

            if (suruklenenIlac != null)
            {
                // KURAL KONTROLÜ: Ýlaç soðuk zincir gerektiriyorsa ama raf normal ise REDDET
                if (suruklenenIlac.sogukZincirGerekli && rafTipi == RafTipi.Normal)
                {
                    Debug.Log("UYARI: Bu ilaç (örn: Ýnsülin) sadece soðutucuda saklanabilir!");
                    return; // Fonksiyondan çýk, ilacý kabul etme
                }

                // Her þey uygunsa ilacý bu slota yerleþtir
                suruklenenIlac.transform.SetParent(transform);
                suruklenenIlac.transform.localPosition = Vector3.zero;
            }
        }
    }
}