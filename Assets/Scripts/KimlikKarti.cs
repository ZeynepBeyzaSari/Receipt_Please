using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KimlikKarti : MonoBehaviour
{
    [Header("Kimlik Kartinda Yazan Aktif Veriler")]
    public string kimlikNo;
    public string adSoyad;
    public string dogumTarihi;
    public Sprite kimlikFoto;

    [Header("Kimlik Karti uzerindeki UI Bilesenleri")]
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
