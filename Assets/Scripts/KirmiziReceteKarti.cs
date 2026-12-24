/*using UnityEngine;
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
}*/
using UnityEngine;
using TMPro;

[System.Serializable]
public class KirmiziReceteBilgisi
{
    [Header("Sabit / Kurumsal Metinler (Istersen bos birak)")]
    public string kurum;
    public string ilaconaybelgesi;
    public string bilgi;

    [Header("Musteriye Ozel Bilgiler")]
    public string receteNo;         // recetenoyazi
    public string kimlikNo;         // kimlikno
    public string hastaAdi;         // hastadi
    public string dogumTarihi;      // dgtarih
    public string duzenlenmeTarihi; // tarih (Creation Date)
    public string doktorAdi;        // doktoradi

    [Header("Doktor Imzasi ve Onay Muhru (Gorsel)")]
    public Sprite doktorImzasiGorseli; // PNG imza/kase sprite'ini buraya surukle
    public Sprite onayMuhruGorseli;    // Dogru 'APPROVED' veya hatali 'APPPOVED' PNG sprite'i
}

public class KirmiziReceteKarti : MonoBehaviour
{
    [Header("Kirmizi Recete Uzerindeki Yazi Alanlari")]
    public TMP_Text txtKurum;           // Hierarchy: kurum
    public TMP_Text txtIlacOnayBelgesi; // Hierarchy: ilaconaybelgesi
    public TMP_Text txtBilgi;           // Hierarchy: bilgi
    public TMP_Text txtReceteNo;        // Hierarchy: recetenoyazi
    public TMP_Text txtKimlikNo;        // Hierarchy: kimlikno
    public TMP_Text txtHastaAdi;        // Hierarchy: hastadi
    public TMP_Text txtDogumTarihi;     // Hierarchy: dgtarih
    public TMP_Text txtDuzenlenmeTarihi;// Hierarchy: tarih
    public TMP_Text txtDoktorAdi;       // Hierarchy: doktoradi

    [Header("Gorsel Doktor Imzasi ve Onay Muhru")]
    public SpriteRenderer srDoktorImzasi; // Hierarchy: doktorimza (SpriteRenderer)
    public SpriteRenderer srOnayMuhru;    // Hierarchy: onaymuhru (SpriteRenderer)

    public void KirmiziReceteyiGuncelle(KirmiziReceteBilgisi veri)
    {
        if (veri == null) return;

        // Sabit metinler bos birakilirsa prefab uzerindeki mevcut yaziyi korur
        if (txtKurum != null && !string.IsNullOrEmpty(veri.kurum))
            txtKurum.text = veri.kurum;

        if (txtIlacOnayBelgesi != null && !string.IsNullOrEmpty(veri.ilaconaybelgesi))
            txtIlacOnayBelgesi.text = veri.ilaconaybelgesi;

        if (txtBilgi != null && !string.IsNullOrEmpty(veri.bilgi))
            txtBilgi.text = veri.bilgi;

        if (txtReceteNo != null) txtReceteNo.text = veri.receteNo;
        if (txtKimlikNo != null) txtKimlikNo.text = veri.kimlikNo;
        if (txtHastaAdi != null) txtHastaAdi.text = veri.hastaAdi;
        if (txtDogumTarihi != null) txtDogumTarihi.text = veri.dogumTarihi;
        if (txtDuzenlenmeTarihi != null) txtDuzenlenmeTarihi.text = veri.duzenlenmeTarihi;
        if (txtDoktorAdi != null) txtDoktorAdi.text = veri.doktorAdi;

        // Gorsel Imzayi Guncelle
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

        // Onay Muhrünü (APPROVED / APPPOVED) Guncelle
        if (srOnayMuhru != null)
        {
            if (veri.onayMuhruGorseli != null)
            {
                srOnayMuhru.sprite = veri.onayMuhruGorseli;
                srOnayMuhru.gameObject.SetActive(true);
            }
            else
            {
                srOnayMuhru.gameObject.SetActive(false);
            }
        }
    }
}


