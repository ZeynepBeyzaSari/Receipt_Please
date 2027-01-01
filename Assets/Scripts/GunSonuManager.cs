using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class GunSonuIslemKaydi
{
    public string musteriAdi;
    public bool dogruMu;
    public string detayAciklama;
    public int paraEtkisi;
}

[System.Serializable]
public class MailVerisi
{
    public string gonderen;
    public string konu;
    [TextArea(3, 6)]
    public string icerik;

    [Header("Opsiyonel: Mail Ile Acilacak Yeni Ilaclar")]
    public List<string> acilacakIlacAdlari = new List<string>();
    public int hediyeDenemeStogu = 3; // Yeni acilan ilactan raflara eklenecek ucretsiz stok
}

[System.Serializable]
public class GunlukMailPaketi
{
    public string gunNotu; // Orn: "2. Gun Sabahi Mailleri"
    public List<MailVerisi> mailler = new List<MailVerisi>();
}

public class GunSonuManager : MonoBehaviour
{
    [Header("Yoneticiler")]
    public TimeManager timeManager;
    public CustomerManager customerManager;
    public ParaVeIlacManager paraVeIlacManager;
    public SaveManager saveManager;

    [Header("Ana Gun Sonu Paneli ve 3 Sayfa")]
    public GameObject gunSonuAnaPanel;
    public GameObject sayfa1_Istatistik;
    public GameObject sayfa2_Market;
    public GameObject sayfa3_Mailler;

    [Header("Sayfa 1: Istatistik UI Elemanlari")]
    public TextMeshProUGUI txtIstatistikBaslik;
    public TextMeshProUGUI txtOzetSayilar;
    public TextMeshProUGUI txtFinansOzet;
    public TextMeshProUGUI txtHataDetaylari;
    public Button btnIstatistikDevam;

    [Header("Sayfa 2: Market UI Elemanlari")]
    public TextMeshProUGUI txtMarketMevcutPara;
    public Transform marketListeAlani;      // Vertical Layout Group iceren Content objesi
    public GameObject marketSatirPrefab;    // MarketSatiriUI takili satir prefab'i
    public Button btnMarketDevam;

    [Header("Sayfa 3: Ertesi Gunun Mailleri UI")]
    public TextMeshProUGUI txtMailBaslik;
    public TextMeshProUGUI txtMailIcerikleri;
    public Button btnYeniGuneBasla;

    [Header("Gunlere Gore Sabah Mailleri (Index 0 = 2. Gun Sabahi)")]
    public List<GunlukMailPaketi> gunlukMailler = new List<GunlukMailPaketi>();

    private List<GunSonuIslemKaydi> gunlukKayitlar = new List<GunSonuIslemKaydi>();
    private List<MarketSatiriUI> aktifMarketSatirlari = new List<MarketSatiriUI>();

    private void Start()
    {
        if (gunSonuAnaPanel != null) gunSonuAnaPanel.SetActive(false);

        if (btnIstatistikDevam != null)
        {
            btnIstatistikDevam.onClick.RemoveAllListeners();
            btnIstatistikDevam.onClick.AddListener(Sayfa2MarketiAc);
        }

        if (btnMarketDevam != null)
        {
            btnMarketDevam.onClick.RemoveAllListeners();
            btnMarketDevam.onClick.AddListener(Sayfa3MailleriAc);
        }

        if (btnYeniGuneBasla != null)
        {
            btnYeniGuneBasla.onClick.RemoveAllListeners();
            btnYeniGuneBasla.onClick.AddListener(YeniGuneBaslaTiklandi);
        }
    }

    public void GunlukVerileriSifirla()
    {
        gunlukKayitlar.Clear();
    }

    public void MusteriSonucuKaydet(string musteriAdi, bool dogruMu, string detayAciklama, int paraEtkisi)
    {
        GunSonuIslemKaydi kayit = new GunSonuIslemKaydi
        {
            musteriAdi = string.IsNullOrEmpty(musteriAdi) ? "Unknown customer" : musteriAdi,
            dogruMu = dogruMu,
            detayAciklama = detayAciklama,
            paraEtkisi = paraEtkisi
        };
        gunlukKayitlar.Add(kayit);
    }

    // Masadaki "Gunu Bitir" tusuna baglanacak metot
    private bool raporAcildi;

    public void GunuBitirButonunaBasildi()
    {
        if (raporAcildi || timeManager == null || !timeManager.gunBitti) return;
        raporAcildi = true;
        if (timeManager != null && timeManager.gunBittiPanel != null)
            timeManager.gunBittiPanel.SetActive(false);

        if (customerManager != null)
            customerManager.MevcutMusteriyiZorlaTemizle();

        if (gunSonuAnaPanel != null)
            gunSonuAnaPanel.SetActive(true);

        Sayfa1IstatistikAc();
    }

    private void Sayfa1IstatistikAc()
    {
        if (sayfa1_Istatistik != null) sayfa1_Istatistik.SetActive(true);
        if (sayfa2_Market != null) sayfa2_Market.SetActive(false);
        if (sayfa3_Mailler != null) sayfa3_Mailler.SetActive(false);

        int mevcutGun = timeManager != null ? timeManager.mevcutGun : 1;
        if (txtIstatistikBaslik != null)
            txtIstatistikBaslik.text = mevcutGun + " - DAILY REPORT";

        int toplamMusteri = gunlukKayitlar.Count;
        int dogruSayisi = 0;
        int yanlisSayisi = 0;
        int brutKazanc = 0;
        int toplamCeza = 0;
        List<string> hataSatirlari = new List<string>();

        foreach (GunSonuIslemKaydi k in gunlukKayitlar)
        {
            if (k.dogruMu)
            {
                dogruSayisi++;
                if (k.paraEtkisi > 0) brutKazanc += k.paraEtkisi;
            }
            else
            {
                yanlisSayisi++;
                if (k.paraEtkisi < 0) toplamCeza += Mathf.Abs(k.paraEtkisi);
                hataSatirlari.Add("- <b>" + k.musteriAdi + ":</b> " + k.detayAciklama);
            }
        }

        int basariYuzdesi = toplamMusteri > 0 ? Mathf.RoundToInt(((float)dogruSayisi / toplamMusteri) * 100f) : 100;
        int netKar = brutKazanc - toplamCeza;

        if (txtOzetSayilar != null)
        {
            txtOzetSayilar.text =
                "Customers: " + toplamMusteri + "\n" +
                "Correct: " + dogruSayisi + "\n" +
                "Errors: " + yanlisSayisi + "\n" +
                "Accuracy: " + basariYuzdesi + "%";
        }

        if (txtFinansOzet != null)
        {
            txtFinansOzet.text =
                "Sales: +" + brutKazanc + " TL\n" +
                "Penalties: -" + toplamCeza + " TL\n" +
                "Net profit: " + (netKar >= 0 ? "+" : "") + netKar + " TL";
        }

        if (txtHataDetaylari != null)
        {
            if (hataSatirlari.Count == 0)
                txtHataDetaylari.text = "Well done! No mistakes today.";
            else
                txtHataDetaylari.text = string.Join("\n", hataSatirlari);
        }
    }

    private void Sayfa2MarketiAc()
    {
        if (sayfa1_Istatistik != null) sayfa1_Istatistik.SetActive(false);
        if (sayfa2_Market != null) sayfa2_Market.SetActive(true);
        if (sayfa3_Mailler != null) sayfa3_Mailler.SetActive(false);

        MarketParasiniGuncelle();
        MarketiDoldur();
    }

    public void MarketParasiniGuncelle()
    {
        if (txtMarketMevcutPara != null && paraVeIlacManager != null)
            txtMarketMevcutPara.text = "Balance: " + paraVeIlacManager.mevcutPara + " TL";
    }

    private void MarketiDoldur()
    {
        if (marketListeAlani == null || marketSatirPrefab == null || paraVeIlacManager == null) return;

        foreach (Transform cocuk in marketListeAlani)
        {
            Destroy(cocuk.gameObject);
        }
        aktifMarketSatirlari.Clear();

        // Sadece kilidi acilmis ilaclari markette goster
        List<IlacFiyatBilgisi> acikIlaclar = paraVeIlacManager.AcikIlaclariGetir();
        foreach (IlacFiyatBilgisi ilac in acikIlaclar)
        {
            GameObject satirObj = Instantiate(marketSatirPrefab, marketListeAlani, false);
            MarketSatiriUI satirUI = satirObj.GetComponent<MarketSatiriUI>();
            if (satirUI != null)
            {
                satirUI.KurulumYap(ilac, paraVeIlacManager, this);
                aktifMarketSatirlari.Add(satirUI);
            }
        }
    }

    private void Sayfa3MailleriAc()
    {
        if (sayfa1_Istatistik != null) sayfa1_Istatistik.SetActive(false);
        if (sayfa2_Market != null) sayfa2_Market.SetActive(false);
        if (sayfa3_Mailler != null) sayfa3_Mailler.SetActive(true);

        int sonrakiGun = (timeManager != null ? timeManager.mevcutGun : 1) + 1;
        if (txtMailBaslik != null)
            txtMailBaslik.text = sonrakiGun + " - MORNING MAIL";

        int mailPaketIndex = sonrakiGun - 2; // 2. gun icin Index 0, 3. gun icin Index 1

        if (gunlukMailler != null && mailPaketIndex >= 0 && mailPaketIndex < gunlukMailler.Count)
        {
            GunlukMailPaketi paket = gunlukMailler[mailPaketIndex];
            List<string> formatliMailler = new List<string>();

            foreach (MailVerisi mail in paket.mailler)
            {
                formatliMailler.Add("<b>[" + mail.gonderen + "] " + mail.konu + "</b>\n" + mail.icerik);

                // Mailde yeni ilac duyurusu varsa kilidini ac ve hediye deneme stogunu rafa ekle
                if (paraVeIlacManager != null && mail.acilacakIlacAdlari != null)
                {
                    foreach (string yeniIlac in mail.acilacakIlacAdlari)
                    {
                        paraVeIlacManager.IlacKilidiniAcVeStokEkle(yeniIlac, mail.hediyeDenemeStogu);
                    }
                }
            }

            if (txtMailIcerikleri != null)
            {
                txtMailIcerikleri.text = formatliMailler.Count > 0
                    ? string.Join("\n\n-----------------------------\n\n", formatliMailler)
                    : "No new messages.";
            }
        }
        else if (txtMailIcerikleri != null)
        {
            txtMailIcerikleri.text = "No new mail today.";
        }
    }

    /*private void YeniGuneBaslaTiklandi()
    {
        GunlukVerileriSifirla();

        if (gunSonuAnaPanel != null)
            gunSonuAnaPanel.SetActive(false);

        if (timeManager != null)
            timeManager.SonrakiGuneGec();
    }*/
    private void YeniGuneBaslaTiklandi()
    {
        if (!raporAcildi) return;
        raporAcildi = false;
        GunlukVerileriSifirla();

        if (gunSonuAnaPanel != null)
            gunSonuAnaPanel.SetActive(false);

        if (timeManager != null)
            timeManager.SonrakiGuneGec();

        if (saveManager == null)
            saveManager = FindObjectOfType<SaveManager>();

        if (saveManager != null)
            saveManager.OyunuKaydet();
    }
}