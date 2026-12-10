/*using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SogutucuKapak : MonoBehaviour
{
    [Header("Kapak Parcalari")]
    public GameObject kapaliKapakObjesi;   // Kapaliyken dolabi orten Image objesi (Btn_Kulp bunun icinde)
    public CanvasGroup icRafCanvasGroup;   // GridTutucu2 uzerindeki CanvasGroup
    public GameObject btnKulpAc;           // KapaliKapak icindeki Btn_Kulp
    public GameObject btnSagKoseKapat;     // Panel_Sogutucu icindeki Btn_SagKoseKapat

    private bool acikMi = false;

    private void Awake()
    {
        // Inspector'da bos birakilan alan varsa isimden otomatik bul
        if (kapaliKapakObjesi == null)
        {
            Transform t = transform.Find("KapaliKapak");
            if (t != null) kapaliKapakObjesi = t.gameObject;
        }

        if (btnKulpAc == null && kapaliKapakObjesi != null)
        {
            Transform t = kapaliKapakObjesi.transform.Find("Btn_Kulp");
            if (t != null) btnKulpAc = t.gameObject;
        }

        if (btnSagKoseKapat == null)
        {
            Transform t = transform.Find("Btn_SagKoseKapat");
            if (t != null) btnSagKoseKapat = t.gameObject;
        }

        if (icRafCanvasGroup == null)
        {
            Transform t = transform.Find("GridTutucu2");
            if (t != null)
            {
                icRafCanvasGroup = t.GetComponent<CanvasGroup>();
                if (icRafCanvasGroup == null)
                    icRafCanvasGroup = t.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    private void Start()
    {
        // Kulp ve kapatma alanlarini Z ekseninde en one al ve tiklama algilayici bagla
        if (kapaliKapakObjesi != null)
        {
            Vector3 pos = kapaliKapakObjesi.transform.localPosition;
            kapaliKapakObjesi.transform.localPosition = new Vector3(pos.x, pos.y, -0.05f);
        }

        if (btnKulpAc != null)
        {
            Vector3 pos = btnKulpAc.transform.localPosition;
            btnKulpAc.transform.localPosition = new Vector3(pos.x, pos.y, -0.05f);
            TiklamaHazirla(btnKulpAc, true);
        }

        if (btnSagKoseKapat != null)
        {
            Vector3 pos = btnSagKoseKapat.transform.localPosition;
            btnSagKoseKapat.transform.localPosition = new Vector3(pos.x, pos.y, -0.1f);
            TiklamaHazirla(btnSagKoseKapat, false);
        }

        KapakKapat();
    }

    private void TiklamaHazirla(GameObject hedef, bool acmaButonuMu)
    {
        Image img = hedef.GetComponent<Image>();
        if (img == null)
        {
            img = hedef.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0f);
        }
        img.raycastTarget = true;

        KapakTiklamaAlgilayici algilayici = hedef.GetComponent<KapakTiklamaAlgilayici>();
        if (algilayici == null)
            algilayici = hedef.AddComponent<KapakTiklamaAlgilayici>();

        algilayici.yonetici = this;
        algilayici.acmaButonuMu = acmaButonuMu;
    }

    public void KapakAc()
    {
        acikMi = true;

        // KapaliKapak kapaninca icindeki Btn_Kulp da otomatik yok olur
        if (kapaliKapakObjesi != null)
            kapaliKapakObjesi.SetActive(false);

        if (icRafCanvasGroup != null)
        {
            icRafCanvasGroup.blocksRaycasts = true;
            icRafCanvasGroup.interactable = true;
        }

        if (btnSagKoseKapat != null)
            btnSagKoseKapat.SetActive(true);
    }

    public void KapakKapat()
    {
        acikMi = false;

        // KapaliKapak acilinca icindeki Btn_Kulp da geri gelir
        if (kapaliKapakObjesi != null)
            kapaliKapakObjesi.SetActive(true);

        if (icRafCanvasGroup != null)
        {
            icRafCanvasGroup.blocksRaycasts = false;
            icRafCanvasGroup.interactable = false;
        }

        if (btnSagKoseKapat != null)
            btnSagKoseKapat.SetActive(false);
    }

    public bool AcikMi()
    {
        return acikMi;
    }
}

public class KapakTiklamaAlgilayici : MonoBehaviour, IPointerClickHandler
{
    public SogutucuKapak yonetici;
    public bool acmaButonuMu;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (yonetici == null) return;

        if (acmaButonuMu)
            yonetici.KapakAc();
        else
            yonetici.KapakKapat();
    }
}*/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SogutucuKapak : MonoBehaviour
{
    [Header("Gun Kilidi")]
    public TimeManager timeManager;
    public int acilmaGunu = 7;
    public GameObject kilitGorseli;        // 7. gunde kaybolacak kilit ikonu objesi

    [Header("Kapak Parcalari")]
    public GameObject kapaliKapakObjesi;   // Kapaliyken dolabi orten Image objesi (Btn_Kulp bunun icinde)
    public CanvasGroup icRafCanvasGroup;   // GridTutucu2 uzerindeki CanvasGroup
    public GameObject btnKulpAc;           // KapaliKapak icindeki Btn_Kulp
    public GameObject btnSagKoseKapat;     // Panel_Sogutucu icindeki Btn_SagKoseKapat

    private bool acikMi = false;

    private void Awake()
    {
        if (timeManager == null)
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);

        if (kapaliKapakObjesi == null)
        {
            Transform t = transform.Find("KapaliKapak");
            if (t != null) kapaliKapakObjesi = t.gameObject;
        }

        if (btnKulpAc == null && kapaliKapakObjesi != null)
        {
            Transform t = kapaliKapakObjesi.transform.Find("Btn_Kulp");
            if (t != null) btnKulpAc = t.gameObject;
        }

        if (btnSagKoseKapat == null)
        {
            Transform t = transform.Find("Btn_SagKoseKapat");
            if (t != null) btnSagKoseKapat = t.gameObject;
        }

        if (icRafCanvasGroup == null)
        {
            Transform t = transform.Find("GridTutucu2");
            if (t != null)
            {
                icRafCanvasGroup = t.GetComponent<CanvasGroup>();
                if (icRafCanvasGroup == null)
                    icRafCanvasGroup = t.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    private void Start()
    {
        if (kapaliKapakObjesi != null)
        {
            Vector3 pos = kapaliKapakObjesi.transform.localPosition;
            kapaliKapakObjesi.transform.localPosition = new Vector3(pos.x, pos.y, -0.05f);
        }

        if (btnKulpAc != null)
        {
            Vector3 pos = btnKulpAc.transform.localPosition;
            btnKulpAc.transform.localPosition = new Vector3(pos.x, pos.y, -0.05f);
            TiklamaHazirla(btnKulpAc, true);
        }

        if (btnSagKoseKapat != null)
        {
            Vector3 pos = btnSagKoseKapat.transform.localPosition;
            btnSagKoseKapat.transform.localPosition = new Vector3(pos.x, pos.y, -0.1f);
            TiklamaHazirla(btnSagKoseKapat, false);
        }

        KapakKapat();
        KilitGorseliniGuncelle();
    }

    private void Update()
    {
        KilitGorseliniGuncelle();

        if (acikMi && !GunAcikMi())
        {
            KapakKapat();
        }
    }

    private void KilitGorseliniGuncelle()
    {
        if (kilitGorseli != null)
        {
            bool kilitliKalacak = !GunAcikMi();
            if (kilitGorseli.activeSelf != kilitliKalacak)
                kilitGorseli.SetActive(kilitliKalacak);
        }
    }

    private bool GunAcikMi()
    {
        if (timeManager == null) return true;
        return timeManager.mevcutGun >= acilmaGunu;
    }

    private void TiklamaHazirla(GameObject hedef, bool acmaButonuMu)
    {
        Image img = hedef.GetComponent<Image>();
        if (img == null)
        {
            img = hedef.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0f);
        }
        img.raycastTarget = true;

        KapakTiklamaAlgilayici algilayici = hedef.GetComponent<KapakTiklamaAlgilayici>();
        if (algilayici == null)
            algilayici = hedef.AddComponent<KapakTiklamaAlgilayici>();

        algilayici.yonetici = this;
        algilayici.acmaButonuMu = acmaButonuMu;
    }

    public void KapakAc()
    {
        if (!GunAcikMi()) return;

        acikMi = true;

        if (kapaliKapakObjesi != null)
            kapaliKapakObjesi.SetActive(false);

        if (icRafCanvasGroup != null)
        {
            icRafCanvasGroup.blocksRaycasts = true;
            icRafCanvasGroup.interactable = true;
        }

        if (btnSagKoseKapat != null)
            btnSagKoseKapat.SetActive(true);
    }

    public void KapakKapat()
    {
        acikMi = false;

        if (kapaliKapakObjesi != null)
            kapaliKapakObjesi.SetActive(true);

        if (icRafCanvasGroup != null)
        {
            icRafCanvasGroup.blocksRaycasts = false;
            icRafCanvasGroup.interactable = false;
        }

        if (btnSagKoseKapat != null)
            btnSagKoseKapat.SetActive(false);
    }

    public bool AcikMi()
    {
        return acikMi;
    }
}

public class KapakTiklamaAlgilayici : MonoBehaviour, IPointerClickHandler
{
    public SogutucuKapak yonetici;
    public bool acmaButonuMu;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (yonetici == null) return;

        if (acmaButonuMu)
            yonetici.KapakAc();
        else
            yonetici.KapakKapat();
    }
}