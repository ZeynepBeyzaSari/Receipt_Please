/*
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PCPowerController : MonoBehaviour
{
    [Header("Yoneticiler")]
    public CustomerManager customerManager;

    [Header("PC Parcalari")]
    public GameObject siyahEkran;             // Siyah_Ekran (kapali ekran gorseli)
    public Button btnPcGuc;                   // Btn_PC_Guc (acma/kapama dugmesi)
    public CanvasGroup[] icEkranGruplari;     // Kilitlenecek ic paneller (TabButtonsPanel, ContentPages)

    private bool acikMi = false;
    private bool gununIlkMusterisiGeldi = false;

    private void Awake()
    {
        if (customerManager == null)
            customerManager = FindFirstObjectByType<CustomerManager>(FindObjectsInactive.Include);

        if (siyahEkran == null)
        {
            Transform t = AltObjeyiBul(transform, "Siyah_Ekran");
            if (t != null) siyahEkran = t.gameObject;
        }

        if (btnPcGuc == null)
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null) btnPcGuc = t.GetComponent<Button>();
        }
    }

    private Transform AltObjeyiBul(Transform kok, string arananAd)
    {
        foreach (Transform cocuk in kok.GetComponentsInChildren<Transform>(true))
        {
            if (cocuk.name == arananAd) return cocuk;
        }
        return null;
    }

    private void Start()
    {
        if (btnPcGuc != null)
        {
            btnPcGuc.onClick.RemoveListener(DurumDegistir);
            btnPcGuc.onClick.AddListener(DurumDegistir);
            GucTusunuKilittenKoru(btnPcGuc.gameObject);
        }
        else
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null)
            {
                GucTusunuKilittenKoru(t.gameObject);
                PCPowerTiklama algilayici = t.GetComponent<PCPowerTiklama>();
                if (algilayici == null)
                    algilayici = t.gameObject.AddComponent<PCPowerTiklama>();
                algilayici.controller = this;
            }
        }

        YeniGuneSifirla();
    }

    private void GucTusunuKilittenKoru(GameObject hedef)
    {
        CanvasGroup cg = hedef.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = hedef.AddComponent<CanvasGroup>();

        cg.ignoreParentGroups = true;
        cg.blocksRaycasts = true;
        cg.interactable = true;
    }

    public void YeniGuneSifirla()
    {
        gununIlkMusterisiGeldi = false;
        PcKapat();
    }

    public void DurumDegistir()
    {
        if (acikMi)
            PcKapat();
        else
            PcAc();
    }

    public void PcAc()
    {
        acikMi = true;

        if (siyahEkran != null)
            siyahEkran.SetActive(false);

        IcEkraniKilitle(false);

        if (!gununIlkMusterisiGeldi)
        {
            gununIlkMusterisiGeldi = true;

            if (customerManager != null)
            {
                customerManager.IlkMusteriyiGetir();
            }
        }
    }

    public void PcKapat()
    {
        acikMi = false;

        if (siyahEkran != null)
            siyahEkran.SetActive(true);

        IcEkraniKilitle(true);
    }

    private void IcEkraniKilitle(bool kilitliMi)
    {
        if (icEkranGruplari == null) return;

        foreach (CanvasGroup cg in icEkranGruplari)
        {
            if (cg == null) continue;
            cg.blocksRaycasts = !kilitliMi;
            cg.interactable = !kilitliMi;
        }
    }

    public bool AcikMi()
    {
        return acikMi;
    }
}

public class PCPowerTiklama : MonoBehaviour, IPointerClickHandler
{
    public PCPowerController controller;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
            controller.DurumDegistir();
    }
}
*/
/*
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PCPowerController : MonoBehaviour
{
    [Header("Yoneticiler")]
    public CustomerManager customerManager;
    public TimeManager timeManager;

    [Header("PC Parcalari")]
    public GameObject siyahEkran;             // Siyah_Ekran (kapali ekran gorseli)
    public Button btnPcGuc;                   // Btn_PC_Guc (acma/kapama dugmesi)
    public CanvasGroup[] icEkranGruplari;     // Kilitlenecek ic paneller (TabButtonsPanel, ContentPages)

    private bool acikMi = false;
    private bool gununIlkMusterisiGeldi = false;

    private void Awake()
    {
        if (customerManager == null)
            customerManager = FindFirstObjectByType<CustomerManager>(FindObjectsInactive.Include);

        if (timeManager == null)
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);

        if (siyahEkran == null)
        {
            Transform t = AltObjeyiBul(transform, "Siyah_Ekran");
            if (t != null) siyahEkran = t.gameObject;
        }

        if (btnPcGuc == null)
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null) btnPcGuc = t.GetComponent<Button>();
        }
    }

    private Transform AltObjeyiBul(Transform kok, string arananAd)
    {
        foreach (Transform cocuk in kok.GetComponentsInChildren<Transform>(true))
        {
            if (cocuk.name == arananAd) return cocuk;
        }
        return null;
    }

    private void Start()
    {
        if (btnPcGuc != null)
        {
            btnPcGuc.onClick.RemoveListener(DurumDegistir);
            btnPcGuc.onClick.AddListener(DurumDegistir);
            GucTusunuKilittenKoru(btnPcGuc.gameObject);
        }
        else
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null)
            {
                GucTusunuKilittenKoru(t.gameObject);
                PCPowerTiklama algilayici = t.GetComponent<PCPowerTiklama>();
                if (algilayici == null)
                    algilayici = t.gameObject.AddComponent<PCPowerTiklama>();
                algilayici.controller = this;
            }
        }

        YeniGuneSifirla();
    }

    private void GucTusunuKilittenKoru(GameObject hedef)
    {
        CanvasGroup cg = hedef.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = hedef.AddComponent<CanvasGroup>();

        cg.ignoreParentGroups = true;
        cg.blocksRaycasts = true;
        cg.interactable = true;
    }

    public void YeniGuneSifirla()
    {
        gununIlkMusterisiGeldi = false;
        PcKapat();
    }

    public void DurumDegistir()
    {
        if (acikMi)
            PcKapat();
        else
            PcAc();
    }

    public void PcAc()
    {
        acikMi = true;

        if (siyahEkran != null)
            siyahEkran.SetActive(false);

        IcEkraniKilitle(false);

        if (!gununIlkMusterisiGeldi)
        {
            gununIlkMusterisiGeldi = true;

            if (timeManager != null)
            {
                timeManager.MesaiyiBaslat();
            }

            if (customerManager != null)
            {
                customerManager.IlkMusteriyiGetir();
            }
        }
    }

    public void PcKapat()
    {
        acikMi = false;

        if (siyahEkran != null)
            siyahEkran.SetActive(true);

        IcEkraniKilitle(true);
    }

    private void IcEkraniKilitle(bool kilitliMi)
    {
        if (icEkranGruplari == null) return;

        foreach (CanvasGroup cg in icEkranGruplari)
        {
            if (cg == null) continue;
            cg.blocksRaycasts = !kilitliMi;
            cg.interactable = !kilitliMi;
        }
    }

    public bool AcikMi()
    {
        return acikMi;
    }
}

public class PCPowerTiklama : MonoBehaviour, IPointerClickHandler
{
    public PCPowerController controller;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
            controller.DurumDegistir();
    }
}
*/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PCPowerController : MonoBehaviour
{
    [Header("Yoneticiler")]
    public CustomerManager customerManager;
    public TimeManager timeManager;

    [Header("PC Parcalari")]
    public GameObject siyahEkran;             // Siyah_Ekran (kapali ekran gorseli)
    public Button btnPcGuc;                   // Btn_PC_Guc (acma/kapama dugmesi)
    public CanvasGroup[] icEkranGruplari;     // Kilitlenecek ic paneller (TabButtonsPanel, ContentPages)

    [Header("Baslangic Ipucu Mesaji")]
    public string baslangicMesaji = "Press the power button to start.";
    public GameObject ozelIpucuObjesi;        // Opsiyonel: Alt bildirim disinda ayri bir yazi objesi kullanirsan buraya ver

    private enum OyunDurumu { WaitingToStart, Playing, Paused }
    private OyunDurumu durum;
    private float oncekiOlcek;
    private bool oncekiSesDurumu;
    private bool oncekiGezinme;
    private bool donduruldu;
    private int sonTiklama = -1;
    private GucKatmani katman;
    public static bool GirdiKilitli { get; private set; }

    private OyunDurumu pencereOncesi;
    public bool PencereIcinDurdur()
    {
        if (donduruldu) return false;
        pencereOncesi = durum;
        Dondur(true);
        durum = OyunDurumu.Paused;
        return true;
    }

    public void PenceredenDon()
    {
        durum = pencereOncesi;
        DevamEt();
    }

    private void Dondur(bool bekliyor)
    {
        durum = bekliyor ? OyunDurumu.WaitingToStart : OyunDurumu.Paused;
        if (!donduruldu)
        {
            oncekiOlcek = Time.timeScale;
            oncekiSesDurumu = AudioListener.pause;
            oncekiGezinme = EventSystem.current != null && EventSystem.current.sendNavigationEvents;
            donduruldu = true;
        }
        GirdiKilitli = true;
        Time.timeScale = 0;
        AudioListener.pause = true;
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.sendNavigationEvents = false;
        }
        katman?.Goster(true, !bekliyor);
    }

    private void DevamEt()
    {
        if (!donduruldu) return;
        donduruldu = false;
        GirdiKilitli = false;
        Time.timeScale = oncekiOlcek;
        AudioListener.pause = oncekiSesDurumu;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = oncekiGezinme;
        katman?.Goster(false, false);
    }

    private void OnDestroy()
    {
        katman = null;
        DevamEt();
    }

    private void LateUpdate()
    {
        katman?.Konumlandir();
        if (durum != OyunDurumu.WaitingToStart) return;

        // Müdür PC açılmadan önce konuşabilmeli. Mesaiyi eğitim yönetir.
        var tutorial = TutorialManager.Instance;
        bool egitim = tutorial != null && tutorial.tutorialAktif;
        if (egitim && donduruldu) DevamEt();
        else if (!egitim && !donduruldu) Dondur(true);
    }

    private bool acikMi = false;
    private bool gununIlkMusterisiGeldi = false;

    private void Awake()
    {
        if (customerManager == null)
            customerManager = FindFirstObjectByType<CustomerManager>(FindObjectsInactive.Include);

        if (timeManager == null)
            timeManager = FindFirstObjectByType<TimeManager>(FindObjectsInactive.Include);

        if (siyahEkran == null)
        {
            Transform t = AltObjeyiBul(transform, "Siyah_Ekran");
            if (t != null) siyahEkran = t.gameObject;
        }

        if (btnPcGuc == null)
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null) btnPcGuc = t.GetComponent<Button>();
        }
    }

    private Transform AltObjeyiBul(Transform kok, string arananAd)
    {
        foreach (Transform cocuk in kok.GetComponentsInChildren<Transform>(true))
        {
            if (cocuk.name == arananAd) return cocuk;
        }
        return null;
    }

    private void Start()
    {
        if (btnPcGuc != null)
        {
            btnPcGuc.onClick.RemoveListener(DurumDegistir);
            btnPcGuc.onClick.AddListener(DurumDegistir);
            GucTusunuKilittenKoru(btnPcGuc.gameObject);
            katman = new GucKatmani(btnPcGuc);
        }
        else
        {
            Transform t = AltObjeyiBul(transform, "Btn_PC_Guc");
            if (t != null)
            {
                GucTusunuKilittenKoru(t.gameObject);
                PCPowerTiklama algilayici = t.GetComponent<PCPowerTiklama>();
                if (algilayici == null)
                    algilayici = t.gameObject.AddComponent<PCPowerTiklama>();
                algilayici.controller = this;
            }
        }

        YeniGuneSifirla();
    }

    private void GucTusunuKilittenKoru(GameObject hedef)
    {
        CanvasGroup cg = hedef.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = hedef.AddComponent<CanvasGroup>();

        cg.ignoreParentGroups = true;
        cg.blocksRaycasts = true;
        cg.interactable = true;
    }

    public void YeniGuneSifirla()
    {
        gununIlkMusterisiGeldi = false;
        PcKapat();
        Dondur(true);
        IpucuMesajiniGoster();
    }

    public void DurumDegistir()
    {
        if (sonTiklama == Time.frameCount) return;
        if (durum != OyunDurumu.Paused && timeManager != null && timeManager.gunBitti) return;
        sonTiklama = Time.frameCount;
        var tutorial = TutorialManager.Instance;
        if (durum == OyunDurumu.WaitingToStart && tutorial != null && tutorial.tutorialAktif &&
            !tutorial.BeklenenEylemMi(TutorialBeklenenEylem.BilgisayariAc)) return;
        switch (durum)
        {
            case OyunDurumu.WaitingToStart: PcAc(); break;
            case OyunDurumu.Playing: Dondur(false); break;
            case OyunDurumu.Paused: durum = OyunDurumu.Playing; DevamEt(); break;
        }
    }

    public void PcAc()
    {
        durum = OyunDurumu.Playing;
        DevamEt();
        acikMi = true;

        if (siyahEkran != null)
            siyahEkran.SetActive(false);

        IcEkraniKilitle(false);
        IpucuMesajiniGizle();

        if (!gununIlkMusterisiGeldi)
        {
            gununIlkMusterisiGeldi = true;

            if (timeManager != null)
            {
                timeManager.MesaiyiBaslat();
            }

            if (customerManager != null)
            {
                customerManager.IlkMusteriyiGetir();
            }
        }
    }

    public void PcKapat()
    {
        acikMi = false;

        if (siyahEkran != null)
            siyahEkran.SetActive(true);

        IcEkraniKilitle(true);
    }

    private void IpucuMesajiniGoster()
    {
        if (ozelIpucuObjesi != null)
            ozelIpucuObjesi.SetActive(true);

        if (customerManager != null)
            customerManager.BildirimGuncelle(baslangicMesaji);
    }

    private void IpucuMesajiniGizle()
    {
        if (ozelIpucuObjesi != null)
            ozelIpucuObjesi.SetActive(false);

        if (customerManager != null)
            customerManager.BildirimGuncelle("");
    }

    private void IcEkraniKilitle(bool kilitliMi)
    {
        if (icEkranGruplari == null) return;

        foreach (CanvasGroup cg in icEkranGruplari)
        {
            if (cg == null) continue;
            cg.blocksRaycasts = !kilitliMi;
            cg.interactable = !kilitliMi;
        }
    }

    public bool AcikMi()
    {
        return acikMi && !GirdiKilitli;
    }
}

public class PCPowerTiklama : MonoBehaviour, IPointerClickHandler
{
    public PCPowerController controller;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
            controller.DurumDegistir();
    }
}