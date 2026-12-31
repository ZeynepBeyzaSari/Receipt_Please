using TMPro;
using UnityEngine;

public class IzinReferansSayfasi : MonoBehaviour
{
    [SerializeField] GameObject[] doktorlar;
    [SerializeField] TMP_Text sayfaNumarasi;
    int indeks;

    void OnEnable() => Goster(0);
    public void OncekiSayfa() => Goster(indeks - 1);
    public void SonrakiSayfa() => Goster(indeks + 1);

    void Goster(int hedef)
    {
        if (doktorlar == null || doktorlar.Length == 0) return;
        indeks = (hedef + doktorlar.Length) % doktorlar.Length;
        for (int i = 0; i < doktorlar.Length; i++)
            if (doktorlar[i]) doktorlar[i].SetActive(i == indeks);
        if (sayfaNumarasi) sayfaNumarasi.text = (indeks + 1) + " / " + doktorlar.Length;
    }
}
