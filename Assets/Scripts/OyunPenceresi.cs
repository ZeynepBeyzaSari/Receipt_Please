using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public static class OyunPenceresi
{
    static GameObject pencere;
    static readonly Color32 koyu = new Color32(51,34,43,255);
    static readonly Color32 altin = new Color32(255,212,129,255);

    static RectTransform Kutu(Transform ust, string ad, float w, float h, float x, float y, Color renk)
    {
        var img = new GameObject(ad, typeof(Image)).GetComponent<Image>();
        var r = img.rectTransform;
        r.SetParent(ust,false);
        r.sizeDelta = new Vector2(w,h);
        r.anchoredPosition = new Vector2(x,y);
        img.color = renk;
        return r;
    }

    static Canvas Katman(string ad, int sira)
    {
        var c = new GameObject(ad,typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = sira;
        var scaler = c.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return c;
    }

    static void Yazi(Transform ust, string metin, int y, int boyut, Color renk)
    {
        var t = new GameObject("Label",typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        t.rectTransform.SetParent(ust,false);
        t.rectTransform.sizeDelta = new Vector2(((RectTransform)ust).sizeDelta.x-12,boyut*2.6f);
        t.rectTransform.anchoredPosition = new Vector2(0,y);
        foreach (var f in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            if (f.name == "BoldPixels SDF") { t.font = f; break; }
        t.raycastTarget = false;
        t.alignment = TextAlignmentOptions.Center;
        t.color = renk;
        t.fontSizeMax = boyut;
        t.fontSizeMin = 13;
        t.enableAutoSizing = true;
        t.text = metin;
    }

    static void Tus(Transform ust, string ad, int x, int y, int w, Action bas)
    {
        var r = Kutu(ust,ad,w,40,x,y,altin);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = r.GetComponent<Image>();
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        b.onClick.AddListener(() => bas());
        Yazi(r,ad,0,22,koyu);
    }

    public static GameObject GunSonu(Action bas)
    {
        var c = Katman("Day Complete",10);
        var r = Kutu(c.transform,"Day Complete!",236,106,0,0,koyu);
        r.anchorMin = r.anchorMax = new Vector2(.18f,.71f);
        r.anchoredPosition = Vector2.zero;
        Yazi(r,"Day Complete!",24,25,altin);
        Tus(r,"End Day Early",0,-21,212,bas);
        return c.gameObject;
    }

    public static void Restart(Action evet) => Goster("Restart Game",
        "Are you sure you want to restart the game?\nAll game progress will be reset.",evet);

    public static void SifirlamaHatasi() => Goster("Restart Failed",
        "Your progress could not be reset. Please try again.",null);

    public static void KayitHatasi() => Goster("Save Failed",
        "Your progress could not be saved. Please try again.",null);

    static void Goster(string baslik,string mesaj,Action evet)
    {
        if (pencere != null) return;
        var pc = UnityEngine.Object.FindFirstObjectByType<PCPowerController>();
        bool devam = pc != null && pc.PencereIcinDurdur();
        var olay = UnityEngine.EventSystems.EventSystem.current;
        bool gezinme = olay != null && olay.sendNavigationEvents;
        if (olay != null) olay.sendNavigationEvents = false;
        var c = Katman(baslik,32767);
        pencere = c.gameObject;
        var engel = Kutu(c.transform,"Block",0,0,0,0,new Color(0,0,0,.45f));
        engel.anchorMin = Vector2.zero;
        engel.anchorMax = Vector2.one;
        var cerceve = Kutu(engel,"Frame",540,210,0,0,altin);
        var r = Kutu(cerceve,"Panel",532,202,0,0,new Color32(49,66,66,255));
        Yazi(r,baslik,65,30,altin);
        Yazi(r,mesaj,6,21,Color.white);
        void Kapat()
        {
            if (!c.gameObject.activeSelf) return;
            c.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(c.gameObject);
            pencere = null;
            if (olay != null) olay.sendNavigationEvents = gezinme;
            if (devam) pc.PenceredenDon();
        }
        if (evet == null) Tus(r,"OK",0,-62,132,Kapat);
        else
        {
            Tus(r,"YES",-82,-62,132,() => { if (c.gameObject.activeSelf) { Kapat(); evet(); } });
            Tus(r,"NO",82,-62,132,Kapat);
        }
    }
}
