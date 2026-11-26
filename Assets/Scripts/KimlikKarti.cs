/*using UnityEngine;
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
}*/
using UnityEngine;
using TMPro;

public class KimlikKarti : MonoBehaviour
{
    [Header("Kimlik Kartinda Yazan Aktif Veriler")]
    public string kimlikNo;
    public string adSoyad;
    public string dogumTarihi;
    public Sprite kimlikFoto;

    [Header("Kimlik Karti Uzerindeki 3D Bilesenler")]
    public TMP_Text txtKartKimlikNo;
    public TMP_Text txtKartAdSoyad;
    public TMP_Text txtKartDogumTarihi;
    public MeshRenderer meshKartFoto;

    public void KimligiGuncelle(string yeniNo, string yeniAd, string yeniDogum, Sprite yeniFoto)
    {
        kimlikNo = yeniNo;
        adSoyad = yeniAd;
        dogumTarihi = yeniDogum;
        kimlikFoto = yeniFoto;

        if (txtKartKimlikNo != null) txtKartKimlikNo.text = kimlikNo;
        if (txtKartAdSoyad != null) txtKartAdSoyad.text = adSoyad;
        if (txtKartDogumTarihi != null) txtKartDogumTarihi.text = dogumTarihi;

        if (meshKartFoto != null && kimlikFoto != null)
        {
            Texture2D tex = kimlikFoto.texture;
            Rect rect = kimlikFoto.textureRect;

            meshKartFoto.material.mainTexture = tex;
            // Sprite sheet icinden kesilmis bir kare ise sadece o bolgeyi goster
            meshKartFoto.material.mainTextureOffset = new Vector2(rect.x / tex.width, rect.y / tex.height);
            meshKartFoto.material.mainTextureScale = new Vector2(rect.width / tex.width, rect.height / tex.height);
        }
    }
}
