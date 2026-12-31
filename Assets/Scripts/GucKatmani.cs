using UnityEngine;
using UnityEngine.UI;

// Normal oyunda düğme PC ile birlikte evrakların arkasında çizilir.
internal sealed class GucKatmani
{
    readonly RectTransform dugme, panel;
    readonly Transform pc, ustKatman;
    readonly TabletController tablet;
    readonly CanvasGroup gucGrubu;
    bool panelIcinGizli;
    readonly CustomerManager musteriler;
    readonly Vector2 ilkBoyut;
    readonly Vector3 ilkOlcek;
    readonly int ilkSira;
    readonly Vector3 merkez, boyut;
    readonly Camera kamera;
    readonly GameObject engel;

    public GucKatmani(Button guc)
    {
        dugme = (RectTransform)guc.transform;
        gucGrubu = guc.GetComponent<CanvasGroup>();
        pc = dugme.parent;
        var filtre = guc.gameObject.AddComponent<GucEvrakFiltresi>();
        filtre.pc = pc.GetComponent<PCPowerController>();
        musteriler = filtre.pc.customerManager;
        ilkSira = dugme.GetSiblingIndex();
        ilkBoyut = dugme.sizeDelta;
        ilkOlcek = dugme.localScale;
        tablet = Object.FindFirstObjectByType<TabletController>(FindObjectsInactive.Include);
        merkez = dugme.localPosition;
        boyut = Vector3.Scale(dugme.rect.size, dugme.localScale);
        kamera = Camera.main;
        var kok = new GameObject("Güç ve duraklatma", typeof(Canvas), typeof(GraphicRaycaster));
        var canvas = kok.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        var perde = Kutu(kok.transform, "Giriş engeli", Color.clear, 0);
        perde.GetComponent<Image>().raycastTarget = true;
        engel = perde.gameObject;
        panel = Kutu(kok.transform, "Duraklatma", new Color32(51, 34, 43, 255), 0);
        panel.anchorMin = panel.anchorMax = Vector2.one * .5f;
        panel.sizeDelta = new Vector2(420, 104);
        var cerceve = Kutu(panel, "Çerçeve", new Color32(243, 185, 100, 255), 4);
        var zemin = Kutu(cerceve, "Zemin", new Color32(49, 66, 66, 255), 3);
        Yazi(zemin, "OYUN DURDURULDU", 16, 23, new Color32(255, 212, 129, 255));
        Yazi(zemin, "Devam etmek için güç düğmesine basın.", -17, 17, new Color32(255, 245, 214, 255));
        ustKatman = kok.transform;
        Konumlandir();
    }

    static RectTransform Kutu(Transform parent, string ad, Color renk, int kenar)
    {
        var resim = new GameObject(ad, typeof(Image)).GetComponent<Image>();
        resim.color = renk;
        resim.raycastTarget = false;
        var r = resim.rectTransform;
        r.SetParent(parent, false);
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.one * kenar;
        r.offsetMax = -r.offsetMin;
        return r;
    }

    static void Yazi(Transform parent, string metin, int y, int punto, Color renk)
    {
        var t = new GameObject("Yazı", typeof(Text)).GetComponent<Text>();
        t.rectTransform.SetParent(parent, false);
        t.rectTransform.sizeDelta = new Vector2(398, 32);
        t.rectTransform.anchoredPosition = new Vector2(0, y);
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = punto;
        t.fontStyle = y > 0 ? FontStyle.Bold : FontStyle.Normal;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = renk;
        t.raycastTarget = false;
        t.text = metin;
    }

    public void Goster(bool kilit, bool duraklat)
    {
        engel.SetActive(kilit);
        panel.gameObject.SetActive(duraklat);
    }

    public void Konumlandir()
    {
        if (!kamera || !dugme || !pc) return;
        bool evrakVar = musteriler && (musteriler.AktifKimlikObjesiniGetir() || musteriler.AktifReceteObjesiniGetir());
        bool tabletAcik = tablet && tablet.tabletPanel && tablet.tabletPanel.activeInHierarchy;
        var gunSonu = musteriler ? musteriler.gunSonuManager : null;
        bool gunSonuAcik = gunSonu && gunSonu.gunSonuAnaPanel && gunSonu.gunSonuAnaPanel.activeInHierarchy;
        bool gizle = !engel.activeSelf && (tabletAcik || gunSonuAcik);
        if (gizle != panelIcinGizli)
        {
            panelIcinGizli = gizle;
            gucGrubu.alpha = gizle ? 0f : 1f;
            gucGrubu.blocksRaycasts = !gizle;
            gucGrubu.interactable = !gizle;
        }
        bool ustte = !evrakVar || engel.activeSelf;
        if (!ustte)
        {
            if (dugme.parent != pc)
            {
                dugme.SetParent(pc, false);
                dugme.SetSiblingIndex(ilkSira);
                dugme.localScale = ilkOlcek;
                dugme.sizeDelta = ilkBoyut;
                dugme.localPosition = merkez;
            }
            return;
        }
        if (dugme.parent != ustKatman)
        {
            dugme.SetParent(ustKatman, false);
            dugme.SetAsLastSibling();
            dugme.localScale = Vector3.one;
        }
        Vector2 nokta = kamera.WorldToScreenPoint(pc.TransformPoint(merkez));
        Vector2 fark = (Vector2)kamera.WorldToScreenPoint(pc.TransformPoint(merkez + boyut)) - nokta;
        Vector2 olcu = new Vector2(Mathf.Abs(fark.x), Mathf.Abs(fark.y));
        dugme.sizeDelta = olcu;
        Vector2 ekran = new Vector2(Screen.width, Screen.height);
        Vector2 sinir = (ekran - olcu) * .5f;
        dugme.anchoredPosition = Vector2.Max(-sinir, Vector2.Min(sinir, nokta - ekran * .5f));
        if (!panel.gameObject.activeSelf) return;
        float k = Mathf.Min(Mathf.Min(ekran.x / 480f, ekran.y / 320f), Mathf.Max(1, ekran.y / 900f));
        panel.localScale = Vector3.one * k;
        var p = dugme.anchoredPosition;
        bool cakisma = Mathf.Abs(p.x) < 210 * k + olcu.x / 2 && Mathf.Abs(p.y) < 52 * k + olcu.y / 2;
        float kayma = 58 * k + olcu.y / 2 - Mathf.Abs(p.y);
        panel.anchoredPosition = cakisma ? Vector2.up * (p.y > 0 ? -kayma : kayma) : Vector2.zero;
    }
}

// Sprite evraklar UI raycast listesini kendiliğinden engellemez.
internal sealed class GucEvrakFiltresi : MonoBehaviour, ICanvasRaycastFilter
{
    public PCPowerController pc;

    public bool IsRaycastLocationValid(Vector2 nokta, Camera kamera)
    {
        if (!pc || transform.parent != pc.transform || !pc.customerManager) return true;
        kamera = kamera ? kamera : Camera.main;
        if (!kamera) return true;
        Vector2 dunya = kamera.ScreenToWorldPoint(nokta);
        return !Orter(pc.customerManager.AktifKimlikObjesiniGetir(), dunya) &&
               !Orter(pc.customerManager.AktifReceteObjesiniGetir(), dunya);
    }

    static bool Orter(GameObject evrak, Vector2 nokta) =>
        evrak && evrak.activeInHierarchy && evrak.TryGetComponent(out Collider2D alan) && alan.OverlapPoint(nokta);
}
