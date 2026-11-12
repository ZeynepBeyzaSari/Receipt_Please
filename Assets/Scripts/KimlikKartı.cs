using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KimlikKartı : MonoBehaviour
{
    [Header("Kimlik Kartında Yazan Aktif Veriler")]
    public string kimlikNo;
    public string adSoyad;
    public string dogumTarihi;
    public Sprite kimlikFoto;

    [Header("Kimlik Kartı Üzerindeki UI Bileşenleri")]
    public TextMeshProUGUI txtKartKimlikNo;
    public TextMeshProUGUI txtKartAdSoyad;
    public TextMeshProUGUI txtKartDogumTarihi;
    public Image imgKartFoto;

    public void KimligiGuncelle(string yeniNo, string yeniAd, string yeniDogum, Sprite yeniFoto)
    {
        kimlikNo = yeniNo;
        adSoyad = yeniAd;
        dogumTarihi = yeniDogum;
        kimlikFoto = yeniFoto;

        if (txtKartKimlikNo != null) txtKartKimlikNo.text = kimlikNo;
        if (txtKartAdSoyad != null) txtKartAdSoyad.text = adSoyad;
        if (txtKartDogumTarihi != null) txtKartDogumTarihi.text = dogumTarihi;
        if (imgKartFoto != null) imgKartFoto.sprite = kimlikFoto;
    }
}
