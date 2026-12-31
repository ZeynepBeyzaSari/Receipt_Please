/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class VatandasKaydi
{
    public string kimlikNo;
    public string adSoyad;
    public string dogumTarihi;
    public Sprite foto;
}

public class KimlikKarsilastirmaManager : MonoBehaviour
{
    [Header("PC Veritabani (Gercek Kayitlar - Sayfalar)")]
    public List<VatandasKaydi> pcVeritabani = new List<VatandasKaydi>();

    [Header("2. Musteri Sirasi (Masadaki Kimlik Kartina Aktarilacak Veriler)")]
    public List<VatandasKaydi> gelenMusteriler = new List<VatandasKaydi>();

    [Header("PC Sayfa Cevirme Butonlari ve Sayac")]
    public Button btnOncekiSayfa;
    public Button btnSonrakiSayfa;
    public TextMeshProUGUI txtSayfaNumarasi;

    [Header("PC Ekrani (page_kimlik) Bilgi Alanlari")]
    public TextMeshProUGUI txtPcKimlikNo;
    public TextMeshProUGUI txtPcAdSoyad;
    public TextMeshProUGUI txtPcDogumTarihi;
    public Image imgPcFoto;

    [Header("Masadaki Kimlik Karti ve Incele Butonu")]
    public KimlikKarti masadakiKimlik; // "KimlikKart" düzeltildi. (Eğer diğer scriptin adı farklıysa burayı ona göre ayarlayın)
    public Button btnIncele;

    [Header("Hata Durumunda Acilacak Kirmizi Kutular")]
    public GameObject kirmiziKutuKimlikNo;
    public GameObject kirmiziKutuAdSoyad;
    public GameObject kirmiziKutuDogumTarihi;
    public GameObject kirmiziKutuFoto;

    [Header("Tarama / Durum Mesaji")]
    public GameObject taramaBilgiPaneli;
    public TextMeshProUGUI txtDurumMesaji;
    public float taramaSuresi = 1.2f;

    private int mevcutPcSayfaIndex = 0;
    private int aktifMusteriIndex = 0;
    private bool taramaYapiliyor = false;

    private void Start()
    {
        TumKirmiziKutulariKapat();
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(false);

        if (btnOncekiSayfa != null)
        {
            btnOncekiSayfa.onClick.RemoveAllListeners();
            btnOncekiSayfa.onClick.AddListener(OncekiSayfa);
        }

        if (btnSonrakiSayfa != null)
        {
            btnSonrakiSayfa.onClick.RemoveAllListeners();
            btnSonrakiSayfa.onClick.AddListener(SonrakiSayfa);
        }

        if (btnIncele != null)
        {
            btnIncele.onClick.RemoveAllListeners();
            btnIncele.onClick.AddListener(IncelemeyiBaslat);
        }

        if (pcVeritabani.Count > 0) PcSayfasiniGoster(0);
        if (gelenMusteriler.Count > 0) MusteriyiCagir(0);
    }

    public void OncekiSayfa()
    {
        if (taramaYapiliyor || pcVeritabani.Count == 0) return;

        mevcutPcSayfaIndex--;
        if (mevcutPcSayfaIndex < 0) mevcutPcSayfaIndex = pcVeritabani.Count - 1;

        PcSayfasiniGoster(mevcutPcSayfaIndex);
    }

    public void SonrakiSayfa()
    {
        if (taramaYapiliyor || pcVeritabani.Count == 0) return;

        mevcutPcSayfaIndex++;
        if (mevcutPcSayfaIndex >= pcVeritabani.Count) mevcutPcSayfaIndex = 0;

        PcSayfasiniGoster(mevcutPcSayfaIndex);
    }

    private void PcSayfasiniGoster(int index)
    {
        mevcutPcSayfaIndex = index;
        TumKirmiziKutulariKapat();
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(false);

        VatandasKaydi kayit = pcVeritabani[mevcutPcSayfaIndex];

        if (txtPcKimlikNo != null) txtPcKimlikNo.text = kayit.kimlikNo;
        if (txtPcAdSoyad != null) txtPcAdSoyad.text = kayit.adSoyad;
        if (txtPcDogumTarihi != null) txtPcDogumTarihi.text = kayit.dogumTarihi;
        if (imgPcFoto != null) imgPcFoto.sprite = kayit.foto;

        if (txtSayfaNumarasi != null)
            txtSayfaNumarasi.text = (mevcutPcSayfaIndex + 1) + " / " + pcVeritabani.Count;
    }

    public void MusteriyiCagir(int musteriIndex)
    {
        if (musteriIndex < 0 || musteriIndex >= gelenMusteriler.Count) return;

        aktifMusteriIndex = musteriIndex;
        TumKirmiziKutulariKapat();
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(false);

        VatandasKaydi musteriVerisi = gelenMusteriler[aktifMusteriIndex];

        if (masadakiKimlik != null)
        {
            masadakiKimlik.KimligiGuncelle(
                musteriVerisi.kimlikNo,
                musteriVerisi.adSoyad,
                musteriVerisi.dogumTarihi,
                musteriVerisi.foto
            );
        }
    }

    public void SiradakiMusteriyeGec()
    {
        int sonrakiIndex = aktifMusteriIndex + 1;
        if (sonrakiIndex < gelenMusteriler.Count)
        {
            MusteriyiCagir(sonrakiIndex);
        }
        else
        {
            DurumYazdir("GUN SONU: Tum musteriler incelendi!", Color.blue);
        }
    }

    public void IncelemeyiBaslat()
    {
        if (taramaYapiliyor || masadakiKimlik == null || pcVeritabani.Count == 0) return;
        StartCoroutine(KarsilastirmaSureci());
    }

    private IEnumerator KarsilastirmaSureci()
    {
        taramaYapiliyor = true;
        TumKirmiziKutulariKapat();
        DurumYazdir("KAYIT KARSILASTIRILIYOR...", Color.black);

        yield return new WaitForSeconds(taramaSuresi);

        VatandasKaydi pcAcikSayfa = pcVeritabani[mevcutPcSayfaIndex];
        bool hataVarMi = false;

        if (!MetinlerEsitMi(masadakiKimlik.kimlikNo, pcAcikSayfa.kimlikNo))
        {
            if (kirmiziKutuKimlikNo != null) kirmiziKutuKimlikNo.SetActive(true);
            hataVarMi = true;
        }

        if (!MetinlerEsitMi(masadakiKimlik.adSoyad, pcAcikSayfa.adSoyad))
        {
            if (kirmiziKutuAdSoyad != null) kirmiziKutuAdSoyad.SetActive(true);
            hataVarMi = true;
        }

        if (!MetinlerEsitMi(masadakiKimlik.dogumTarihi, pcAcikSayfa.dogumTarihi))
        {
            if (kirmiziKutuDogumTarihi != null) kirmiziKutuDogumTarihi.SetActive(true);
            hataVarMi = true;
        }

        if (masadakiKimlik.kimlikFoto != pcAcikSayfa.foto)
        {
            if (kirmiziKutuFoto != null) kirmiziKutuFoto.SetActive(true);
            hataVarMi = true;
        }

        if (hataVarMi)
            DurumYazdir("UYUSMAZLIK! Hatali alanlar isaretlendi.", Color.red);
        else
            DurumYazdir("ESLESTI: Kimlik dogrulandi.", new Color(0f, 0.65f, 0.1f));

        taramaYapiliyor = false;
    }

    private bool MetinlerEsitMi(string a, string b)
    {
        return a.Trim().Equals(b.Trim(), System.StringComparison.OrdinalIgnoreCase);
    }

    private void TumKirmiziKutulariKapat()
    {
        if (kirmiziKutuKimlikNo != null) kirmiziKutuKimlikNo.SetActive(false);
        if (kirmiziKutuAdSoyad != null) kirmiziKutuAdSoyad.SetActive(false);
        if (kirmiziKutuDogumTarihi != null) kirmiziKutuDogumTarihi.SetActive(false);
        if (kirmiziKutuFoto != null) kirmiziKutuFoto.SetActive(false);
    }

    private void DurumYazdir(string mesaj, Color renk)
    {
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(true);
        if (txtDurumMesaji != null)
        {
            txtDurumMesaji.text = mesaj;
            txtDurumMesaji.color = renk;
        }
    }
}*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class VatandasKaydi
{
    public string kimlikNo;
    public string adSoyad;
    public string dogumTarihi;
    public Sprite foto;
}

public class KimlikKarsilastirmaManager : MonoBehaviour
{
    [Header("PC Veritabani (Gercek Kayitlar - Sayfalar)")]
    public List<VatandasKaydi> pcVeritabani = new List<VatandasKaydi>();

    [Header("2. Musteri Sirasi (Opsiyonel Yedek Liste)")]
    public List<VatandasKaydi> gelenMusteriler = new List<VatandasKaydi>();

    [Header("PC Sayfa Cevirme Butonlari ve Sayac")]
    public Button btnOncekiSayfa;
    public Button btnSonrakiSayfa;
    public TextMeshProUGUI txtSayfaNumarasi;

    [Header("PC Ekrani (page_kimlik) Bilgi Alanlari")]
    public TextMeshProUGUI txtPcKimlikNo;
    public TextMeshProUGUI txtPcAdSoyad;
    public TextMeshProUGUI txtPcDogumTarihi;
    public Image imgPcFoto;

    [Header("Masadaki Kimlik Karti ve Incele Butonu")]
    public KimlikKarti masadakiKimlik;
    public Button btnIncele;

    [Header("Hata Durumunda Acilacak Kirmizi Kutular")]
    public GameObject kirmiziKutuKimlikNo;
    public GameObject kirmiziKutuAdSoyad;
    public GameObject kirmiziKutuDogumTarihi;
    public GameObject kirmiziKutuFoto;

    [Header("Tarama / Durum Mesaji")]
    public GameObject taramaBilgiPaneli;
    public TextMeshProUGUI txtDurumMesaji;
    public float taramaSuresi = 1.2f;

    private int mevcutPcSayfaIndex = 0;
    private int aktifMusteriIndex = 0;
    private bool taramaYapiliyor = false;

    private void Start()
    {
        EkraniSifirla();

        if (btnOncekiSayfa != null)
        {
            btnOncekiSayfa.onClick.RemoveAllListeners();
            btnOncekiSayfa.onClick.AddListener(OncekiSayfa);
        }

        if (btnSonrakiSayfa != null)
        {
            btnSonrakiSayfa.onClick.RemoveAllListeners();
            btnSonrakiSayfa.onClick.AddListener(SonrakiSayfa);
        }

        if (btnIncele != null)
        {
            btnIncele.onClick.RemoveAllListeners();
            btnIncele.onClick.AddListener(IncelemeyiBaslat);
        }

        if (pcVeritabani.Count > 0) PcSayfasiniGoster(0);
    }

    public void EkraniSifirla()
    {
        TumKirmiziKutulariKapat();
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(false);
    }

    // CustomerManager masaya yeni kimlik attiginda bu metodu cagirir
    public void YeniMasadakiKimligiAta(KimlikKarti yeniKart, VatandasKaydi kartVerisi)
    {
        masadakiKimlik = yeniKart;
        EkraniSifirla();

        if (masadakiKimlik != null && kartVerisi != null)
        {
            masadakiKimlik.KimligiGuncelle(
                kartVerisi.kimlikNo,
                kartVerisi.adSoyad,
                kartVerisi.dogumTarihi,
                kartVerisi.foto
            );
        }
    }

    public void OncekiSayfa()
    {
        if (taramaYapiliyor || pcVeritabani.Count == 0) return;

        mevcutPcSayfaIndex--;
        if (mevcutPcSayfaIndex < 0) mevcutPcSayfaIndex = pcVeritabani.Count - 1;

        PcSayfasiniGoster(mevcutPcSayfaIndex);
    }

    public void SonrakiSayfa()
    {
        if (taramaYapiliyor || pcVeritabani.Count == 0) return;

        mevcutPcSayfaIndex++;
        if (mevcutPcSayfaIndex >= pcVeritabani.Count) mevcutPcSayfaIndex = 0;

        PcSayfasiniGoster(mevcutPcSayfaIndex);
    }

    private void PcSayfasiniGoster(int index)
    {
        mevcutPcSayfaIndex = index;
        EkraniSifirla();

        VatandasKaydi kayit = pcVeritabani[mevcutPcSayfaIndex];

        if (txtPcKimlikNo != null) txtPcKimlikNo.text = kayit.kimlikNo;
        if (txtPcAdSoyad != null) txtPcAdSoyad.text = kayit.adSoyad;
        if (txtPcDogumTarihi != null) txtPcDogumTarihi.text = kayit.dogumTarihi;
        if (imgPcFoto != null) imgPcFoto.sprite = kayit.foto;

        if (txtSayfaNumarasi != null)
            txtSayfaNumarasi.text = (mevcutPcSayfaIndex + 1) + " / " + pcVeritabani.Count;
    }

    public void MusteriyiCagir(int musteriIndex)
    {
        if (musteriIndex < 0 || musteriIndex >= gelenMusteriler.Count) return;

        aktifMusteriIndex = musteriIndex;
        EkraniSifirla();

        VatandasKaydi musteriVerisi = gelenMusteriler[aktifMusteriIndex];

        if (masadakiKimlik != null)
        {
            masadakiKimlik.KimligiGuncelle(
                musteriVerisi.kimlikNo,
                musteriVerisi.adSoyad,
                musteriVerisi.dogumTarihi,
                musteriVerisi.foto
            );
        }
    }

    public void DenemeKaydi(VatandasKaydi kayit, bool ekle)
    {
        if (ekle) pcVeritabani.Insert(0, kayit);
        else pcVeritabani.Remove(kayit);
        btnOncekiSayfa.interactable = btnSonrakiSayfa.interactable = btnIncele.interactable = !ekle;
        PcSayfasiniGoster(0);
    }

    public void IncelemeyiBaslat()
    {
        if (taramaYapiliyor || pcVeritabani.Count == 0) return;

        if (masadakiKimlik == null)
        {
            DurumYazdir("No ID found on desk!", Color.red);
            return;
        }

        StartCoroutine(KarsilastirmaSureci());
    }

    private IEnumerator KarsilastirmaSureci()
    {
        taramaYapiliyor = true;
        TumKirmiziKutulariKapat();
        DurumYazdir("Comparing record...", Color.black);

        yield return new WaitForSeconds(taramaSuresi);

        VatandasKaydi pcAcikSayfa = pcVeritabani[mevcutPcSayfaIndex];
        bool hataVarMi = false;

        if (!MetinlerEsitMi(masadakiKimlik.kimlikNo, pcAcikSayfa.kimlikNo))
        {
            if (kirmiziKutuKimlikNo != null) kirmiziKutuKimlikNo.SetActive(true);
            hataVarMi = true;
        }

        if (!MetinlerEsitMi(masadakiKimlik.adSoyad, pcAcikSayfa.adSoyad))
        {
            if (kirmiziKutuAdSoyad != null) kirmiziKutuAdSoyad.SetActive(true);
            hataVarMi = true;
        }

        if (!MetinlerEsitMi(masadakiKimlik.dogumTarihi, pcAcikSayfa.dogumTarihi))
        {
            if (kirmiziKutuDogumTarihi != null) kirmiziKutuDogumTarihi.SetActive(true);
            hataVarMi = true;
        }

        if (masadakiKimlik.kimlikFoto != pcAcikSayfa.foto)
        {
            if (kirmiziKutuFoto != null) kirmiziKutuFoto.SetActive(true);
            hataVarMi = true;
        }

        if (hataVarMi)
            DurumYazdir("MISMATCH! Invalid fields highlighted.", Color.red);
        else
            DurumYazdir("MATCH: Identity verified.", new Color(0f, 0.65f, 0.1f));

        taramaYapiliyor = false;
        if (!hataVarMi && TutorialManager.Instance != null)
            TutorialManager.Instance.OlayBildir(TutorialBeklenenEylem.KimlikDogrula);
    }

    private bool MetinlerEsitMi(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
        return a.Trim().Equals(b.Trim(), System.StringComparison.OrdinalIgnoreCase);
    }

    private void TumKirmiziKutulariKapat()
    {
        if (kirmiziKutuKimlikNo != null) kirmiziKutuKimlikNo.SetActive(false);
        if (kirmiziKutuAdSoyad != null) kirmiziKutuAdSoyad.SetActive(false);
        if (kirmiziKutuDogumTarihi != null) kirmiziKutuDogumTarihi.SetActive(false);
        if (kirmiziKutuFoto != null) kirmiziKutuFoto.SetActive(false);
    }

    private void DurumYazdir(string mesaj, Color renk)
    {
        if (taramaBilgiPaneli != null) taramaBilgiPaneli.SetActive(true);
        if (txtDurumMesaji != null)
        {
            txtDurumMesaji.text = mesaj;
            txtDurumMesaji.color = renk;
        }
    }
}