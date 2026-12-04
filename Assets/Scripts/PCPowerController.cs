using UnityEngine;
using UnityEngine.UI;

public class PCPowerController : MonoBehaviour
{
    [Header("Guc Dugmesi ve Siyah Ekran")]
    public Button gucButonu;
    public GameObject siyahEkranObjesi; // Hazir siyah ekran assetinin oldugu Image objesi

    [Header("Kapaninca Gizlenecek Ic Elemanlar")]
    public GameObject[] ekranIcerikleri; // Sol sekmeler, icerik sayfalari, pencere vb.

    private bool pcAcik = true;

    private void Start()
    {
        if (gucButonu != null)
        {
            gucButonu.onClick.RemoveAllListeners();
            gucButonu.onClick.AddListener(GucDegistir);
        }

        DurumuUygula();
    }

    public void GucDegistir()
    {
        pcAcik = !pcAcik;
        DurumuUygula();
    }

    private void DurumuUygula()
    {
        // PC kapaliysa siyah ekrani ac, aciksa kapat
        if (siyahEkranObjesi != null)
        {
            siyahEkranObjesi.SetActive(!pcAcik);
        }

        // Icindeki tum UI elemanlarini kapat/ac (kapaninca gorunmez ve tiklanamaz olur)
        if (ekranIcerikleri != null)
        {
            foreach (GameObject icerik in ekranIcerikleri)
            {
                if (icerik != null)
                {
                    icerik.SetActive(pcAcik);
                }
            }
        }
    }
}
