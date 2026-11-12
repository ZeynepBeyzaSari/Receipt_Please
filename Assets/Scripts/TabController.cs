using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Sol Menü Sekme Butonlarý")]
    public Button btnRecete;
    public Button btnKimlik;
    public Button btnIzin;
    public Button btnImza;

    [Header("Açýlacak Ýçerik Sayfalarý")]
    public GameObject pageRecete;
    public GameObject pageKimlik;
    public GameObject pageIzin;
    public GameObject pageImza;

    private void Start()
    {
        // Buton týklamalarýný kod içinden otomatik baðlar (Inspector OnClick ayarý gerektirmez)
        if (btnRecete != null)
        {
            btnRecete.onClick.RemoveAllListeners();
            btnRecete.onClick.AddListener(() => SayfaAc(pageRecete));
        }

        if (btnKimlik != null)
        {
            btnKimlik.onClick.RemoveAllListeners();
            btnKimlik.onClick.AddListener(() => SayfaAc(pageKimlik));
        }

        if (btnIzin != null)
        {
            btnIzin.onClick.RemoveAllListeners();
            btnIzin.onClick.AddListener(() => SayfaAc(pageIzin));
        }

        if (btnImza != null)
        {
            btnImza.onClick.RemoveAllListeners();
            btnImza.onClick.AddListener(() => SayfaAc(pageImza));
        }

        // Oyun baþladýðýnda varsayýlan olarak Reçete sayfasýný açar
        SayfaAc(pageRecete);
    }

    public void SayfaAc(GameObject hedefSayfa)
    {
        if (pageRecete != null) pageRecete.SetActive(pageRecete == hedefSayfa);
        if (pageKimlik != null) pageKimlik.SetActive(pageKimlik == hedefSayfa);
        if (pageIzin != null) pageIzin.SetActive(pageIzin == hedefSayfa);
        if (pageImza != null) pageImza.SetActive(pageImza == hedefSayfa);
    }
}