using UnityEngine;
using TMPro;

[System.Serializable]
public class KirmiziReceteBilgisi
{
    public string receteNo;
    public string doktorAdi;
    public string doktorImzasiMetni;    // El yazisi fontu ile imza kullanacaksan burayi doldur
    public Sprite doktorImzasiGorseli;  // Gorsel (PNG) imza kullanacaksan burayi surukle
    public string duzenlenmeTarihi;
    public string hastaAdi;
    public string kimlikNo;
    public string dogumTarihi;
}

public class KirmiziReceteKarti : MonoBehaviour
{
    [Header("Kirmizi Recete Uzerindeki 3D Yazi Alanlari")]
    public TMP_Text txtReceteNo;
    public TMP_Text txtDoktorAdi;
    public TMP_Text txtDoktorImzasi;
    public TMP_Text txtDuzenlenmeTarihi;
    public TMP_Text txtHastaAdi;
    public TMP_Text txtKimlikNo;
    public TMP_Text txtDogumTarihi;

    [Header("Opsiyonel Gorsel Doktor Imzasi")]
    public SpriteRenderer srDoktorImzasi;

    public void KirmiziReceteyiGuncelle(KirmiziReceteBilgisi veri)
    {
        if (veri == null) return;

        if (txtReceteNo != null) txtReceteNo.text = veri.receteNo;
        if (txtDoktorAdi != null) txtDoktorAdi.text = veri.doktorAdi;
        if (txtDoktorImzasi != null) txtDoktorImzasi.text = veri.doktorImzasiMetni;
        if (txtDuzenlenmeTarihi != null) txtDuzenlenmeTarihi.text = veri.duzenlenmeTarihi;
        if (txtHastaAdi != null) txtHastaAdi.text = veri.hastaAdi;
        if (txtKimlikNo != null) txtKimlikNo.text = veri.kimlikNo;
        if (txtDogumTarihi != null) txtDogumTarihi.text = veri.dogumTarihi;

        if (srDoktorImzasi != null)
        {
            if (veri.doktorImzasiGorseli != null)
            {
                srDoktorImzasi.sprite = veri.doktorImzasiGorseli;
                srDoktorImzasi.gameObject.SetActive(true);
            }
            else
            {
                srDoktorImzasi.gameObject.SetActive(false);
            }
        }
    }
}
