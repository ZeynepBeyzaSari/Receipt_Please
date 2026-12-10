/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MusteriEvrakTipi
{
    SadeceKimlik,
    KimlikVeNormalRecete,
    KimlikVeKirmiziRecete
}

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu;
    public bool satisYapilabilirMi = true;

    [Header("Musterinin Verecegi Evraklar")]
    public MusteriEvrakTipi evrakTipi = MusteriEvrakTipi.KimlikVeNormalRecete;

    [Header("Gorsel ve Animasyon")]
    public Sprite musteriGorseli;
    public RuntimeAnimatorController ozelAnimator;

    [Header("Kimlik ve Recete Verileri")]
    public VatandasKaydi kimlikVerisi;
    public string receteKodu;
    public KirmiziReceteBilgisi kirmiziReceteVerisi;

    [Header("Sadece Kimlik ile Gelenler Icin Istenen Ilaclar")]
    public List<string> recetesizIstenenIlaclar = new List<string>();

    [Header("Diyaloglar")]
    public DialogueNode ilkDiyalog;
    public DialogueNode soruDiyalogu;
}

[System.Serializable]
public class GunlukMusteriProgrami
{
    public string gunAdi;
    public List<MusteriSenaryosu> musteriler = new List<MusteriSenaryosu>();
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Gunlere Gore Ayri Musteri Listeleri")]
    public List<GunlukMusteriProgrami> gunlukMusteriListeleri = new List<GunlukMusteriProgrami>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;
    public GameObject kirmiziRecetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public ReceteSorguManager receteSorguManager;
    public ParaVeIlacManager paraVeIlacManager;
    public GunSonuManager gunSonuManager;
    public TimeManager timeManager;
    public DialogueNode ilkDiyalogDosyasi;

    [Header("Musteriye Tiklayinca Acilan Karar Paneli")]
    public GameObject kararPaneli;
    public Button btnSoruSor;
    public Button btnSat;
    public Button btnSatma;
    public Button btnYenidenGozdenGecir;
    public TextMeshProUGUI txtSatButonu;
    public TextMeshProUGUI txtKararBilgi;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifGunIndex = 0;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;
    private bool satisOnayBekliyor = false;

    void Start()
    {
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kararPaneli != null) kararPaneli.SetActive(false);
        ButonlariBagla();
    }

    void ButonlariBagla()
    {
        if (btnSoruSor != null)
        {
            btnSoruSor.onClick.RemoveAllListeners();
            btnSoruSor.onClick.AddListener(TekrarSoruSor);
        }

        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnYenidenGozdenGecir != null)
        {
            btnYenidenGozdenGecir.onClick.RemoveAllListeners();
            btnYenidenGozdenGecir.onClick.AddListener(YenidenGozdenGecirSecildi);
        }
    }

    void Update()
    {
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            if (timeManager != null && timeManager.gunBitti) return;
            SiradakiMusteriyiCagir();
        }
    }

    public void YeniGuneHazirlan(int yeniGunNumarasi)
    {
        aktifGunIndex = Mathf.Max(0, yeniGunNumarasi - 1);
        aktifMusteriIndex = 0;
        MevcutMusteriyiZorlaTemizle();
        SiradakiMusteriyiCagir();
    }

    public void MevcutMusteriyiZorlaTemizle()
    {
        StopAllCoroutines();
        musteriSahnede = false;
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        EvraklariTemizle();

        if (kararPaneli != null) kararPaneli.SetActive(false);
        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();
    }

    private List<MusteriSenaryosu> AktifGununListesiniGetir()
    {
        if (gunlukMusteriListeleri != null && aktifGunIndex >= 0 && aktifGunIndex < gunlukMusteriListeleri.Count)
        {
            return gunlukMusteriListeleri[aktifGunIndex].musteriler;
        }
        return null;
    }

    public void SiradakiMusteriyiCagir()
    {
        if (timeManager != null && timeManager.gunBitti) return;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi == null || aktifMusteriIndex >= bugununListesi.Count)
        {
            Debug.Log("Bugunun tum musterileri tamamlandi!");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        EvraklariTemizle();
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        musteriSahnede = true;
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }

            customerSprite.SetActive(true);

            Animator animController = customerSprite.GetComponent<Animator>();
            if (animController == null && aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
            {
                animController = customerSprite.AddComponent<Animator>();
            }

            if (animController != null)
            {
                if (aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
                {
                    animController.enabled = true;
                    animController.runtimeAnimatorController = aktifSenaryo.ozelAnimator;
                    animController.Rebind();
                    animController.Update(0f);
                }
                else
                {
                    animController.runtimeAnimatorController = null;
                    animController.enabled = false;
                }
            }

            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.GelisAnimasyonunuBaslat(() =>
                {
                    if (dialogueManager != null && baslangicNode != null)
                        dialogueManager.StartDialogue(baslangicNode);
                });
            }
            else if (dialogueManager != null && baslangicNode != null)
            {
                dialogueManager.StartDialogue(baslangicNode);
            }
        }
    }

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < bugununListesi.Count)
        {
            return bugununListesi[aktifMusteriIndex];
        }
        return null;
    }

    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        // 1. Tum evrak tiplerinde Kimlik masaya koyulur
        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, aktifSenaryo.kimlikVerisi);
            }
        }

        // 2. Musterinin evrak tipine gore Normal Recete veya Kirmizi Recete koyulur
        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeNormalRecete)
        {
            if (recetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                ReceteKarti receteScript = currentRecete.GetComponent<ReceteKarti>();
                if (receteScript != null)
                {
                    receteScript.ReceteyiGuncelle(aktifSenaryo.receteKodu);
                }
            }
        }
        else if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete)
        {
            if (kirmiziRecetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(kirmiziRecetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                KirmiziReceteKarti kirmiziScript = currentRecete.GetComponent<KirmiziReceteKarti>();
                if (kirmiziScript != null)
                {
                    kirmiziScript.KirmiziReceteyiGuncelle(aktifSenaryo.kirmiziReceteVerisi);
                }
            }
        }
    }

    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (btnSoruSor != null)
        {
            bool soruVar = (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null);
            btnSoruSor.gameObject.SetActive(soruVar);
        }

        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");
        if (txtKararBilgi != null) txtKararBilgi.text = "Musteri ile ne yapmak istiyorsun?";

        if (kararPaneli != null) kararPaneli.SetActive(true);
    }

    public void TekrarSoruSor()
    {
        if (kararPaneli != null) kararPaneli.SetActive(false);

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.soruDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(aktifSenaryo.soruDiyalogu);
        }
    }

    public void YenidenGozdenGecirSecildi()
    {
        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        SatButonMetniniGuncelle("Sat");

        if (kararPaneli != null) kararPaneli.SetActive(false);
    }

    public void MusteriyiReddetVeGonder()
    {
        SatmaSecildi();
    }

    public void SatmaSecildi()
    {
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);

        if (gunSonuManager != null && aktifSenaryo != null)
        {
            if (!aktifSenaryo.satisYapilabilirMi)
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Supheli/hatali musteri dogru sekilde reddedildi.", 0);
            }
            else
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Gecerli evraklara ragmen musteri geri cevrildi.", 0);
            }
        }

        satisOnayBekliyor = false;
        RafIlaci.SatisModunuKapat();
        if (kararPaneli != null) kararPaneli.SetActive(false);

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    public void SatButonunaBasildi()
    {
        if (!satisOnayBekliyor)
        {
            satisOnayBekliyor = true;
            RafIlaci.SatisModunuAc();
            SatButonMetniniGuncelle("Sat (Onayla)");
            if (txtKararBilgi != null)
                txtKararBilgi.text = "Raftan verilecek ilaclari secip tekrar Sat'a bas.";
        }
        else
        {
            if (RafIlaci.seciliIlaclar.Count == 0)
            {
                if (txtKararBilgi != null)
                    txtKararBilgi.text = "Once raftan en az 1 ilac secmelisin!";
                return;
            }

            SatisiDegerlendirVeUygula();

            RafIlaci.SeciliIlaclariSat();
            satisOnayBekliyor = false;
            SatButonMetniniGuncelle("Sat");

            if (kararPaneli != null) kararPaneli.SetActive(false);

            StartCoroutine(MusteriyiGonderVeSiradakineGec());
        }
    }

    private string MusteriAdiniGetir(MusteriSenaryosu senaryo)
    {
        if (senaryo == null) return "Musteri";
        if (senaryo.kimlikVerisi != null && !string.IsNullOrEmpty(senaryo.kimlikVerisi.adSoyad))
            return senaryo.kimlikVerisi.adSoyad;
        return !string.IsNullOrEmpty(senaryo.musteriNotu) ? senaryo.musteriNotu : "Musteri";
    }

    private void SatisiDegerlendirVeUygula()
    {
        if (paraVeIlacManager == null) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);
        int ceza = paraVeIlacManager.yanlisSatisCezasi;

        // 1. KONTROL: Satilmamasi gereken musteri (sahte kimlik, sahte imza, suresi gecmis kirmizi recete vb.)
        if (!aktifSenaryo.satisYapilabilirMi)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Satis yapilmamasi gereken musteriye ilac verildi.", -ceza);
            return;
        }

        // Beklenen ilac isimleri listesini olustur (Recetesiz ise diyalog listesinden, receteli ise PC veritabanindan)
        List<string> beklenenIlaclar = new List<string>();

        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.SadeceKimlik)
        {
            if (aktifSenaryo.recetesizIstenenIlaclar != null)
            {
                foreach (string ilac in aktifSenaryo.recetesizIstenenIlaclar)
                {
                    if (!string.IsNullOrEmpty(ilac))
                        beklenenIlaclar.Add(ilac.Trim().ToLowerInvariant());
                }
            }

            if (beklenenIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Recetesiz satis icin tanimli ilac bulunamadi.", -ceza);
                return;
            }
        }
        else
        {
            // Normal veya Kirmizi Recete sorgusu
            string sorgulanacakKod = aktifSenaryo.receteKodu;
            if (string.IsNullOrEmpty(sorgulanacakKod) && aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete && aktifSenaryo.kirmiziReceteVerisi != null)
            {
                sorgulanacakKod = aktifSenaryo.kirmiziReceteVerisi.receteNo;
            }

            ReceteVerisi gecerliRecete = (receteSorguManager != null)
                ? receteSorguManager.ReceteGetir(sorgulanacakKod)
                : null;

            if (gecerliRecete == null || gecerliRecete.gerekliIlaclar == null || gecerliRecete.gerekliIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Sistemde kayitli olmayan gecersiz receteye satis yapildi.", -ceza);
                return;
            }

            foreach (ReceteIlacKalemi kalem in gecerliRecete.gerekliIlaclar)
            {
                if (!string.IsNullOrEmpty(kalem.ilacAdi))
                    beklenenIlaclar.Add(kalem.ilacAdi.Trim().ToLowerInvariant());
            }
        }

        // Ilac sayisi kontrolu
        if (RafIlaci.seciliIlaclar.Count != beklenenIlaclar.Count)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenenden eksik veya fazla sayida ilac verildi.", -ceza);
            return;
        }

        // Ilac isimleri eslesme kontrolu
        int toplamKazanc = 0;
        bool hataliIlacVar = false;

        foreach (RafIlaci secilen in RafIlaci.seciliIlaclar)
        {
            string temizAd = secilen.ilacAdi.Trim().ToLowerInvariant();
            if (beklenenIlaclar.Contains(temizAd))
            {
                beklenenIlaclar.Remove(temizAd);
                toplamKazanc += paraVeIlacManager.IlacSatisFiyatiGetir(secilen.ilacAdi);
            }
            else
            {
                hataliIlacVar = true;
                break;
            }
        }

        if (hataliIlacVar || beklenenIlaclar.Count > 0)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenen ilac yerine yanlis ilac verildi.", -ceza);
        }
        else
        {
            paraVeIlacManager.ParaKazan(toplamKazanc);
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Dogru ilaclar satildi.", toplamKazanc);
        }
    }

    private void SatButonMetniniGuncelle(string metin)
    {
        if (txtSatButonu != null) txtSatButonu.text = metin;
    }

    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        if (customerSprite != null && customerSprite.activeSelf)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                bool gidisTamamlandi = false;
                anim.GidisAnimasyonunuBaslat(() => gidisTamamlandi = true);
                yield return new WaitUntil(() => gidisTamamlandi);
            }
            customerSprite.SetActive(false);
        }

        aktifMusteriIndex++;

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex < bugununListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
}*/

/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MusteriEvrakTipi
{
    SadeceKimlik,
    KimlikVeNormalRecete,
    KimlikVeKirmiziRecete
}

[System.Serializable]
public class MusteriSorusu
{
    [TextArea(1, 2)]
    public string soruButonMetni;       // Butonda yazacak soru (Orn: "Kimlikteki rengin neden farkli?")
    public DialogueNode cevapDiyalogu;  // Soruya tiklaninca musterinin verecegi cevap
    public string animasyonTriggerAdi;  // Opsiyonel: Cevap verirken calisacak Animator Trigger adi (Orn: "RenkDegistir")
}

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu;
    public bool satisYapilabilirMi = true;

    [Header("Musterinin Verecegi Evraklar")]
    public MusteriEvrakTipi evrakTipi = MusteriEvrakTipi.KimlikVeNormalRecete;

    [Header("Gorsel ve Animasyon")]
    public Sprite musteriGorseli;
    public RuntimeAnimatorController ozelAnimator;

    [Header("Kimlik ve Recete Verileri")]
    public VatandasKaydi kimlikVerisi;
    public string receteKodu;
    public KirmiziReceteBilgisi kirmiziReceteVerisi;

    [Header("Sadece Kimlik ile Gelenler Icin Istenen Ilaclar")]
    public List<string> recetesizIstenenIlaclar = new List<string>();

    [Header("Diyalog ve Musteriye Sorulabilecek Sorular (0 - 3 Adet)")]
    public DialogueNode ilkDiyalog;
    public List<MusteriSorusu> ozelSorular = new List<MusteriSorusu>();
}

[System.Serializable]
public class GunlukMusteriProgrami
{
    public string gunAdi;
    public List<MusteriSenaryosu> musteriler = new List<MusteriSenaryosu>();
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Gunlere Gore Ayri Musteri Listeleri")]
    public List<GunlukMusteriProgrami> gunlukMusteriListeleri = new List<GunlukMusteriProgrami>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;
    public GameObject kirmiziRecetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public ReceteSorguManager receteSorguManager;
    public ParaVeIlacManager paraVeIlacManager;
    public GunSonuManager gunSonuManager;
    public TimeManager timeManager;
    public DialogueNode ilkDiyalogDosyasi;

    [Header("Masadaki Yesil (Sat) ve Kirmizi (Satma) Butonlari")]
    public Button btnSat;
    public Button btnSatma;

    [Header("Musteriye Tiklayinca Acilan Soru Paneli (0 - 3 Soru)")]
    public GameObject soruPaneli;
    public Button[] soruButonlari;
    public TextMeshProUGUI[] soruButonMetinleri;
    public Button btnSoruPaneliKapat;

    [Header("Ekran En Alt Bildirim Mesaji")]
    public TextMeshProUGUI txtBildirimMesaji;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifGunIndex = 0;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;

    void Start()
    {
        if (customerSprite != null) customerSprite.SetActive(false);
        if (soruPaneli != null) soruPaneli.SetActive(false);
        BildirimGuncelle("");
        ButonlariBagla();
        MasaButonlariniAyarla(false);
    }

    void ButonlariBagla()
    {
        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnSoruPaneliKapat != null)
        {
            btnSoruPaneliKapat.onClick.RemoveAllListeners();
            btnSoruPaneliKapat.onClick.AddListener(SoruPaneliniKapat);
        }
    }

    private void MasaButonlariniAyarla(bool aktifMi)
    {
        if (btnSat != null) btnSat.interactable = aktifMi;
        if (btnSatma != null) btnSatma.interactable = aktifMi;
    }

    //private void BildirimGuncelle(string mesaj) { if (txtBildirimMesaji != null) { txtBildirimMesaji.text = mesaj; } }

    private void BildirimGuncelle(string mesaj)
    {
        if (txtBildirimMesaji != null)
        {
            bool gosterilsinMi = !string.IsNullOrEmpty(mesaj);
            txtBildirimMesaji.text = mesaj;

            // Bildirim yazisinin icinde bulundugu arka plan panelini (Bildirim) otomatik ac/kapat
            if (txtBildirimMesaji.transform.parent != null &&
                txtBildirimMesaji.transform.parent.name.Contains("Bildirim"))
            {
                txtBildirimMesaji.transform.parent.gameObject.SetActive(gosterilsinMi);
            }
            else
            {
                txtBildirimMesaji.gameObject.SetActive(gosterilsinMi);
            }
        }
    }

    void Update()
    {
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            if (timeManager != null && timeManager.gunBitti) return;
            SiradakiMusteriyiCagir();
        }
    }

    public void YeniGuneHazirlan(int yeniGunNumarasi)
    {
        aktifGunIndex = Mathf.Max(0, yeniGunNumarasi - 1);
        aktifMusteriIndex = 0;
        MevcutMusteriyiZorlaTemizle();
        SiradakiMusteriyiCagir();
    }

    public void MevcutMusteriyiZorlaTemizle()
    {
        StopAllCoroutines();
        musteriSahnede = false;
        RafIlaci.SatisModunuKapat();
        MasaButonlariniAyarla(false);
        EvraklariTemizle();
        BildirimGuncelle("");

        if (soruPaneli != null) soruPaneli.SetActive(false);
        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();
    }

    private List<MusteriSenaryosu> AktifGununListesiniGetir()
    {
        if (gunlukMusteriListeleri != null && aktifGunIndex >= 0 && aktifGunIndex < gunlukMusteriListeleri.Count)
        {
            return gunlukMusteriListeleri[aktifGunIndex].musteriler;
        }
        return null;
    }

    public void SiradakiMusteriyiCagir()
    {
        if (timeManager != null && timeManager.gunBitti) return;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi == null || aktifMusteriIndex >= bugununListesi.Count)
        {
            BildirimGuncelle("Bugunun tum musterileri tamamlandi.");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        EvraklariTemizle();
        if (soruPaneli != null) soruPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        // Ilaclar musteri geldigi andan itibaren her zaman secilebilir olsun
        RafIlaci.SatisModunuAc();
        MasaButonlariniAyarla(true);
        BildirimGuncelle("");

        musteriSahnede = true;
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }

            customerSprite.SetActive(true);

            Animator animController = customerSprite.GetComponent<Animator>();
            if (animController == null && aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
            {
                animController = customerSprite.AddComponent<Animator>();
            }

            if (animController != null)
            {
                if (aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
                {
                    animController.enabled = true;
                    animController.runtimeAnimatorController = aktifSenaryo.ozelAnimator;
                    animController.Rebind();
                    animController.Update(0f);
                }
                else
                {
                    animController.runtimeAnimatorController = null;
                    animController.enabled = false;
                }
            }

            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.GelisAnimasyonunuBaslat(() =>
                {
                    if (dialogueManager != null && baslangicNode != null)
                        dialogueManager.StartDialogue(baslangicNode);
                });
            }
            else if (dialogueManager != null && baslangicNode != null)
            {
                dialogueManager.StartDialogue(baslangicNode);
            }
        }
    }

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < bugununListesi.Count)
        {
            return bugununListesi[aktifMusteriIndex];
        }
        return null;
    }

    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, aktifSenaryo.kimlikVerisi);
            }
        }

        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeNormalRecete)
        {
            if (recetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                ReceteKarti receteScript = currentRecete.GetComponent<ReceteKarti>();
                if (receteScript != null)
                {
                    receteScript.ReceteyiGuncelle(aktifSenaryo.receteKodu);
                }
            }
        }
        else if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete)
        {
            if (kirmiziRecetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(kirmiziRecetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                KirmiziReceteKarti kirmiziScript = currentRecete.GetComponent<KirmiziReceteKarti>();
                if (kirmiziScript != null)
                {
                    kirmiziScript.KirmiziReceteyiGuncelle(aktifSenaryo.kirmiziReceteVerisi);
                }
            }
        }
    }

    // Diyalog balonu kapandiginda alttaki yonlendirme mesajini otomatik gosterir
    public void DiyalogKapandiBildir()
    {
        if (!musteriSahnede) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.ozelSorular != null && aktifSenaryo.ozelSorular.Count > 0)
        {
            BildirimGuncelle("Soru sormak icin musteriye tiklayin.");
        }
        else
        {
            BildirimGuncelle("Evraklari incele, ilaclari sec ve masadaki Yesil veya Kirmizi tusa bas.");
        }
    }

    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        // Musterinin sorulacak hic sorusu yoksa panel acma, altta bilgi ver
        if (aktifSenaryo == null || aktifSenaryo.ozelSorular == null || aktifSenaryo.ozelSorular.Count == 0)
        {
            BildirimGuncelle("Bu musteriye sorulacak ozel bir soru yok.");
            return;
        }

        if (soruButonlari != null)
        {
            for (int i = 0; i < soruButonlari.Length; i++)
            {
                if (soruButonlari[i] == null) continue;

                if (i < aktifSenaryo.ozelSorular.Count)
                {
                    MusteriSorusu soru = aktifSenaryo.ozelSorular[i];
                    soruButonlari[i].gameObject.SetActive(true);

                    if (soruButonMetinleri != null && i < soruButonMetinleri.Length && soruButonMetinleri[i] != null)
                    {
                        soruButonMetinleri[i].text = soru.soruButonMetni;
                    }

                    soruButonlari[i].onClick.RemoveAllListeners();
                    soruButonlari[i].onClick.AddListener(() => SoruyuSor(soru));
                }
                else
                {
                    soruButonlari[i].gameObject.SetActive(false);
                }
            }
        }

        if (soruPaneli != null) soruPaneli.SetActive(true);
    }

    private void SoruyuSor(MusteriSorusu secilenSoru)
    {
        SoruPaneliniKapat();
        BildirimGuncelle("");

        if (secilenSoru == null) return;

        // 1. Soruya ozel animasyon tanimlandiysa (Orn: Bukalemun renk degistirme) tetikle
        if (!string.IsNullOrEmpty(secilenSoru.animasyonTriggerAdi) && customerSprite != null)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.OzelAnimasyonTetikle(secilenSoru.animasyonTriggerAdi);
            }
        }

        // 2. Sorunun cevap diyalogunu baslat
        if (secilenSoru.cevapDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(secilenSoru.cevapDiyalogu);
        }
    }

    public void SoruPaneliniKapat()
    {
        if (soruPaneli != null) soruPaneli.SetActive(false);
    }

    public void MusteriyiReddetVeGonder()
    {
        SatmaSecildi();
    }

    // Masadaki KIRMIZI tusa basildiginda dogrudan calisir
    public void SatmaSecildi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);

        if (gunSonuManager != null && aktifSenaryo != null)
        {
            if (!aktifSenaryo.satisYapilabilirMi)
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Supheli/hatali musteri dogru sekilde reddedildi.", 0);
            }
            else
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Gecerli evraklara ragmen musteri geri cevrildi.", 0);
            }
        }

        SoruPaneliniKapat();
        RafIlaci.SatisModunuKapat();
        MasaButonlariniAyarla(false);
        BildirimGuncelle("");

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    // Masadaki YESIL tusa basildiginda secili ilaclari dogrudan satar
    public void SatButonunaBasildi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        if (RafIlaci.seciliIlaclar.Count == 0)
        {
            BildirimGuncelle("Once raftan en az 1 ilac secmelisiniz!");
            return;
        }

        SatisiDegerlendirVeUygula();

        RafIlaci.SeciliIlaclariSat();
        RafIlaci.SatisModunuKapat();
        SoruPaneliniKapat();
        MasaButonlariniAyarla(false);
        BildirimGuncelle("");

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    private string MusteriAdiniGetir(MusteriSenaryosu senaryo)
    {
        if (senaryo == null) return "Musteri";
        if (senaryo.kimlikVerisi != null && !string.IsNullOrEmpty(senaryo.kimlikVerisi.adSoyad))
            return senaryo.kimlikVerisi.adSoyad;
        return !string.IsNullOrEmpty(senaryo.musteriNotu) ? senaryo.musteriNotu : "Musteri";
    }

    private void SatisiDegerlendirVeUygula()
    {
        if (paraVeIlacManager == null) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);
        int ceza = paraVeIlacManager.yanlisSatisCezasi;

        // 1. KONTROL: Satilmamasi gereken musteri
        if (!aktifSenaryo.satisYapilabilirMi)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Satis yapilmamasi gereken musteriye ilac verildi.", -ceza);
            return;
        }

        List<string> beklenenIlaclar = new List<string>();

        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.SadeceKimlik)
        {
            if (aktifSenaryo.recetesizIstenenIlaclar != null)
            {
                foreach (string ilac in aktifSenaryo.recetesizIstenenIlaclar)
                {
                    if (!string.IsNullOrEmpty(ilac))
                        beklenenIlaclar.Add(ilac.Trim().ToLowerInvariant());
                }
            }

            if (beklenenIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Recetesiz satis icin tanimli ilac bulunamadi.", -ceza);
                return;
            }
        }
        else
        {
            string sorgulanacakKod = aktifSenaryo.receteKodu;
            if (string.IsNullOrEmpty(sorgulanacakKod) && aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete && aktifSenaryo.kirmiziReceteVerisi != null)
            {
                sorgulanacakKod = aktifSenaryo.kirmiziReceteVerisi.receteNo;
            }

            ReceteVerisi gecerliRecete = (receteSorguManager != null)
                ? receteSorguManager.ReceteGetir(sorgulanacakKod)
                : null;

            if (gecerliRecete == null || gecerliRecete.gerekliIlaclar == null || gecerliRecete.gerekliIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Sistemde kayitli olmayan gecersiz receteye satis yapildi.", -ceza);
                return;
            }

            foreach (ReceteIlacKalemi kalem in gecerliRecete.gerekliIlaclar)
            {
                if (!string.IsNullOrEmpty(kalem.ilacAdi))
                    beklenenIlaclar.Add(kalem.ilacAdi.Trim().ToLowerInvariant());
            }
        }

        if (RafIlaci.seciliIlaclar.Count != beklenenIlaclar.Count)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenenden eksik veya fazla sayida ilac verildi.", -ceza);
            return;
        }

        int toplamKazanc = 0;
        bool hataliIlacVar = false;

        foreach (RafIlaci secilen in RafIlaci.seciliIlaclar)
        {
            string temizAd = secilen.ilacAdi.Trim().ToLowerInvariant();
            if (beklenenIlaclar.Contains(temizAd))
            {
                beklenenIlaclar.Remove(temizAd);
                toplamKazanc += paraVeIlacManager.IlacSatisFiyatiGetir(secilen.ilacAdi);
            }
            else
            {
                hataliIlacVar = true;
                break;
            }
        }

        if (hataliIlacVar || beklenenIlaclar.Count > 0)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenen ilac yerine yanlis ilac verildi.", -ceza);
        }
        else
        {
            paraVeIlacManager.ParaKazan(toplamKazanc);
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Dogru ilaclar satildi.", toplamKazanc);
        }
    }

    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        if (customerSprite != null && customerSprite.activeSelf)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                bool gidisTamamlandi = false;
                anim.GidisAnimasyonunuBaslat(() => gidisTamamlandi = true);
                yield return new WaitUntil(() => gidisTamamlandi);
            }
            customerSprite.SetActive(false);
        }

        aktifMusteriIndex++;

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex < bugununListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
}
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MusteriEvrakTipi
{
    SadeceKimlik,
    KimlikVeNormalRecete,
    KimlikVeKirmiziRecete
}

[System.Serializable]
public class MusteriSorusu
{
    [TextArea(1, 2)]
    public string soruButonMetni;       // Butonda yazacak soru (Orn: "Kimlikteki rengin neden farkli?")
    public DialogueNode cevapDiyalogu;  // Soruya tiklaninca musterinin verecegi cevap
    public string animasyonTriggerAdi;  // Opsiyonel: Cevap verirken calisacak Animator Trigger adi (Orn: "RenkDegistir")
}

[System.Serializable]
public class MusteriSenaryosu
{
    public string musteriNotu;
    public bool satisYapilabilirMi = true;

    [Header("Musterinin Verecegi Evraklar")]
    public MusteriEvrakTipi evrakTipi = MusteriEvrakTipi.KimlikVeNormalRecete;

    [Header("Gorsel ve Animasyon")]
    public Sprite musteriGorseli;
    public RuntimeAnimatorController ozelAnimator;

    [Header("Kimlik ve Recete Verileri")]
    public VatandasKaydi kimlikVerisi;
    public string receteKodu;
    public KirmiziReceteBilgisi kirmiziReceteVerisi;

    [Header("Sadece Kimlik ile Gelenler Icin Istenen Ilaclar")]
    public List<string> recetesizIstenenIlaclar = new List<string>();

    [Header("Diyalog ve Musteriye Sorulabilecek Sorular (0 - 3 Adet)")]
    public DialogueNode ilkDiyalog;
    public List<MusteriSorusu> ozelSorular = new List<MusteriSorusu>();
}

[System.Serializable]
public class GunlukMusteriProgrami
{
    public string gunAdi;
    public List<MusteriSenaryosu> musteriler = new List<MusteriSenaryosu>();
}

public class CustomerManager : MonoBehaviour
{
    [Header("Musteri Gorseli (Sol Ust Bolge)")]
    public GameObject customerSprite;

    [Header("Gunlere Gore Ayri Musteri Listeleri")]
    public List<GunlukMusteriProgrami> gunlukMusteriListeleri = new List<GunlukMusteriProgrami>();
    public float sonrakiMusteriBeklemeSuresi = 1.5f;

    [Header("Masadaki Dogma Noktalari (Sag Alt Masa)")]
    public Transform idSpawnPoint;
    public Transform receteSpawnPoint;

    [Header("Prefab Nesneler")]
    public GameObject idPrefab;
    public GameObject recetePrefab;
    public GameObject kirmiziRecetePrefab;

    [Header("Yoneticiler")]
    public DialogueManager dialogueManager;
    public KimlikKarsilastirmaManager kimlikKarsilastirmaManager;
    public ReceteSorguManager receteSorguManager;
    public ParaVeIlacManager paraVeIlacManager;
    public GunSonuManager gunSonuManager;
    public TimeManager timeManager;
    public PCPowerController pcPowerController;
    public DialogueNode ilkDiyalogDosyasi;

    [Header("Masadaki Yesil (Sat) ve Kirmizi (Satma) Butonlari")]
    public Button btnSat;
    public Button btnSatma;

    [Header("Musteriye Tiklayinca Acilan Soru Paneli (0 - 3 Soru)")]
    public GameObject soruPaneli;
    public Button[] soruButonlari;
    public TextMeshProUGUI[] soruButonMetinleri;
    public Button btnSoruPaneliKapat;

    [Header("Ekran En Alt Bildirim Mesaji")]
    public TextMeshProUGUI txtBildirimMesaji;

    private GameObject currentID;
    private GameObject currentRecete;
    private int aktifGunIndex = 0;
    private int aktifMusteriIndex = 0;
    private bool musteriSahnede = false;

    private void Awake()
    {
        if (pcPowerController == null)
        {
            pcPowerController = FindFirstObjectByType<PCPowerController>(FindObjectsInactive.Include);
        }
    }

    void Start()
    {
        if (customerSprite != null) customerSprite.SetActive(false);
        if (soruPaneli != null) soruPaneli.SetActive(false);

        if (pcPowerController != null && !pcPowerController.AcikMi())
            BildirimGuncelle(pcPowerController.baslangicMesaji);
        else
            BildirimGuncelle("");

        ButonlariBagla();
        MasaButonlariniAyarla(false);
    }

    void ButonlariBagla()
    {
        if (btnSat != null)
        {
            btnSat.onClick.RemoveAllListeners();
            btnSat.onClick.AddListener(SatButonunaBasildi);
        }

        if (btnSatma != null)
        {
            btnSatma.onClick.RemoveAllListeners();
            btnSatma.onClick.AddListener(SatmaSecildi);
        }

        if (btnSoruPaneliKapat != null)
        {
            btnSoruPaneliKapat.onClick.RemoveAllListeners();
            btnSoruPaneliKapat.onClick.AddListener(SoruPaneliniKapat);
        }
    }

    private void MasaButonlariniAyarla(bool aktifMi)
    {
        if (btnSat != null) btnSat.interactable = aktifMi;
        if (btnSatma != null) btnSatma.interactable = aktifMi;
    }

    public void BildirimGuncelle(string mesaj)
    {
        if (txtBildirimMesaji != null)
        {
            bool gosterilsinMi = !string.IsNullOrEmpty(mesaj);
            txtBildirimMesaji.text = mesaj;

            if (txtBildirimMesaji.transform.parent != null &&
                txtBildirimMesaji.transform.parent.name.Contains("Bildirim"))
            {
                txtBildirimMesaji.transform.parent.gameObject.SetActive(gosterilsinMi);
            }
            else
            {
                txtBildirimMesaji.gameObject.SetActive(gosterilsinMi);
            }
        }
    }

    void Update()
    {
        if (!musteriSahnede && Input.GetKeyDown(KeyCode.Space))
        {
            if (timeManager != null && timeManager.gunBitti) return;
            if (pcPowerController != null && !pcPowerController.AcikMi()) return;
            SiradakiMusteriyiCagir();
        }
    }

    // Gun basinda musteriyi hemen getirmez; PC acilana kadar bekler
    public void YeniGuneHazirlan(int yeniGunNumarasi)
    {
        aktifGunIndex = Mathf.Max(0, yeniGunNumarasi - 1);
        aktifMusteriIndex = 0;
        MevcutMusteriyiZorlaTemizle();
    }

    // PCPowerController ekrani actiginda burayi cagirir
    public void IlkMusteriyiGetir()
    {
        if (timeManager != null && timeManager.gunBitti) return;
        if (musteriSahnede) return;

        SiradakiMusteriyiCagir();
    }

    public void MevcutMusteriyiZorlaTemizle()
    {
        StopAllCoroutines();
        musteriSahnede = false;
        RafIlaci.SatisModunuKapat();
        MasaButonlariniAyarla(false);
        EvraklariTemizle();
        BildirimGuncelle("");

        if (soruPaneli != null) soruPaneli.SetActive(false);
        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (customerSprite != null) customerSprite.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();
    }

    private List<MusteriSenaryosu> AktifGununListesiniGetir()
    {
        if (gunlukMusteriListeleri != null && aktifGunIndex >= 0 && aktifGunIndex < gunlukMusteriListeleri.Count)
        {
            return gunlukMusteriListeleri[aktifGunIndex].musteriler;
        }
        return null;
    }

    public void SiradakiMusteriyiCagir()
    {
        if (timeManager != null && timeManager.gunBitti) return;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi == null || aktifMusteriIndex >= bugununListesi.Count)
        {
            BildirimGuncelle("Bugunun tum musterileri tamamlandi.");
            return;
        }

        MusteriyiCagir();
    }

    public void MusteriyiCagir()
    {
        EvraklariTemizle();
        if (soruPaneli != null) soruPaneli.SetActive(false);
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        RafIlaci.SatisModunuAc();
        MasaButonlariniAyarla(true);
        BildirimGuncelle("");

        musteriSahnede = true;
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        DialogueNode baslangicNode = (aktifSenaryo != null && aktifSenaryo.ilkDiyalog != null)
            ? aktifSenaryo.ilkDiyalog
            : ilkDiyalogDosyasi;

        if (customerSprite != null)
        {
            if (aktifSenaryo != null && aktifSenaryo.musteriGorseli != null)
            {
                SpriteRenderer sr = customerSprite.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = aktifSenaryo.musteriGorseli;

                Image uiImg = customerSprite.GetComponent<Image>();
                if (uiImg != null) uiImg.sprite = aktifSenaryo.musteriGorseli;
            }

            customerSprite.SetActive(true);

            Animator animController = customerSprite.GetComponent<Animator>();
            if (animController == null && aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
            {
                animController = customerSprite.AddComponent<Animator>();
            }

            if (animController != null)
            {
                if (aktifSenaryo != null && aktifSenaryo.ozelAnimator != null)
                {
                    animController.enabled = true;
                    animController.runtimeAnimatorController = aktifSenaryo.ozelAnimator;
                    animController.Rebind();
                    animController.Update(0f);
                }
                else
                {
                    animController.runtimeAnimatorController = null;
                    animController.enabled = false;
                }
            }

            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.GelisAnimasyonunuBaslat(() =>
                {
                    if (dialogueManager != null && baslangicNode != null)
                        dialogueManager.StartDialogue(baslangicNode);
                });
            }
            else if (dialogueManager != null && baslangicNode != null)
            {
                dialogueManager.StartDialogue(baslangicNode);
            }
        }
    }

    private MusteriSenaryosu AktifSenaryoyuGetir()
    {
        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex >= 0 && aktifMusteriIndex < bugununListesi.Count)
        {
            return bugununListesi[aktifMusteriIndex];
        }
        return null;
    }

    public void EvraklariMasayaKoy()
    {
        EvraklariTemizle();
        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        if (idPrefab != null && idSpawnPoint != null)
        {
            currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

            KimlikKarti kartScript = currentID.GetComponent<KimlikKarti>();
            if (kartScript != null && kimlikKarsilastirmaManager != null)
            {
                kimlikKarsilastirmaManager.YeniMasadakiKimligiAta(kartScript, aktifSenaryo.kimlikVerisi);
            }
        }

        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeNormalRecete)
        {
            if (recetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                ReceteKarti receteScript = currentRecete.GetComponent<ReceteKarti>();
                if (receteScript != null)
                {
                    receteScript.ReceteyiGuncelle(aktifSenaryo.receteKodu);
                }
            }
        }
        else if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete)
        {
            if (kirmiziRecetePrefab != null && receteSpawnPoint != null)
            {
                currentRecete = Instantiate(kirmiziRecetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-10f, 10f)));

                KirmiziReceteKarti kirmiziScript = currentRecete.GetComponent<KirmiziReceteKarti>();
                if (kirmiziScript != null)
                {
                    kirmiziScript.KirmiziReceteyiGuncelle(aktifSenaryo.kirmiziReceteVerisi);
                }
            }
        }
    }

    public void DiyalogKapandiBildir()
    {
        if (!musteriSahnede) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo != null && aktifSenaryo.ozelSorular != null && aktifSenaryo.ozelSorular.Count > 0)
        {
            BildirimGuncelle("Soru sormak icin musteriye tiklayin.");
        }
        else
        {
            BildirimGuncelle("Evraklari incele, ilaclari sec ve masadaki Yesil veya Kirmizi tusa bas.");
        }
    }

    public void MusteriyeTiklandi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();

        if (aktifSenaryo == null || aktifSenaryo.ozelSorular == null || aktifSenaryo.ozelSorular.Count == 0)
        {
            BildirimGuncelle("Bu musteriye sorulacak ozel bir soru yok.");
            return;
        }

        if (soruButonlari != null)
        {
            for (int i = 0; i < soruButonlari.Length; i++)
            {
                if (soruButonlari[i] == null) continue;

                if (i < aktifSenaryo.ozelSorular.Count)
                {
                    MusteriSorusu soru = aktifSenaryo.ozelSorular[i];
                    soruButonlari[i].gameObject.SetActive(true);

                    if (soruButonMetinleri != null && i < soruButonMetinleri.Length && soruButonMetinleri[i] != null)
                    {
                        soruButonMetinleri[i].text = soru.soruButonMetni;
                    }

                    soruButonlari[i].onClick.RemoveAllListeners();
                    soruButonlari[i].onClick.AddListener(() => SoruyuSor(soru));
                }
                else
                {
                    soruButonlari[i].gameObject.SetActive(false);
                }
            }
        }

        if (soruPaneli != null) soruPaneli.SetActive(true);
    }

    private void SoruyuSor(MusteriSorusu secilenSoru)
    {
        SoruPaneliniKapat();
        BildirimGuncelle("");

        if (secilenSoru == null) return;

        if (!string.IsNullOrEmpty(secilenSoru.animasyonTriggerAdi) && customerSprite != null)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                anim.OzelAnimasyonTetikle(secilenSoru.animasyonTriggerAdi);
            }
        }

        if (secilenSoru.cevapDiyalogu != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(secilenSoru.cevapDiyalogu);
        }
    }

    public void SoruPaneliniKapat()
    {
        if (soruPaneli != null) soruPaneli.SetActive(false);
    }

    public void MusteriyiReddetVeGonder()
    {
        SatmaSecildi();
    }

    public void SatmaSecildi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);

        if (gunSonuManager != null && aktifSenaryo != null)
        {
            if (!aktifSenaryo.satisYapilabilirMi)
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Supheli/hatali musteri dogru sekilde reddedildi.", 0);
            }
            else
            {
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Gecerli evraklara ragmen musteri geri cevrildi.", 0);
            }
        }

        SoruPaneliniKapat();
        RafIlaci.SatisModunuKapat();
        MasaButonlariniAyarla(false);
        BildirimGuncelle("");

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    public void SatButonunaBasildi()
    {
        if (!musteriSahnede) return;
        if (dialogueManager != null && dialogueManager.DiyalogAcikMi()) return;

        if (RafIlaci.seciliIlaclar.Count == 0)
        {
            BildirimGuncelle("Once raftan en az 1 ilac secmelisiniz!");
            return;
        }

        SatisiDegerlendirVeUygula();

        RafIlaci.SeciliIlaclariSat();
        RafIlaci.SatisModunuKapat();
        SoruPaneliniKapat();
        MasaButonlariniAyarla(false);
        BildirimGuncelle("");

        StartCoroutine(MusteriyiGonderVeSiradakineGec());
    }

    private string MusteriAdiniGetir(MusteriSenaryosu senaryo)
    {
        if (senaryo == null) return "Musteri";
        if (senaryo.kimlikVerisi != null && !string.IsNullOrEmpty(senaryo.kimlikVerisi.adSoyad))
            return senaryo.kimlikVerisi.adSoyad;
        return !string.IsNullOrEmpty(senaryo.musteriNotu) ? senaryo.musteriNotu : "Musteri";
    }

    private void SatisiDegerlendirVeUygula()
    {
        if (paraVeIlacManager == null) return;

        MusteriSenaryosu aktifSenaryo = AktifSenaryoyuGetir();
        if (aktifSenaryo == null) return;

        string musteriAdi = MusteriAdiniGetir(aktifSenaryo);
        int ceza = paraVeIlacManager.yanlisSatisCezasi;

        if (!aktifSenaryo.satisYapilabilirMi)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Satis yapilmamasi gereken musteriye ilac verildi.", -ceza);
            return;
        }

        List<string> beklenenIlaclar = new List<string>();

        if (aktifSenaryo.evrakTipi == MusteriEvrakTipi.SadeceKimlik)
        {
            if (aktifSenaryo.recetesizIstenenIlaclar != null)
            {
                foreach (string ilac in aktifSenaryo.recetesizIstenenIlaclar)
                {
                    if (!string.IsNullOrEmpty(ilac))
                        beklenenIlaclar.Add(ilac.Trim().ToLowerInvariant());
                }
            }

            if (beklenenIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Recetesiz satis icin tanimli ilac bulunamadi.", -ceza);
                return;
            }
        }
        else
        {
            string sorgulanacakKod = aktifSenaryo.receteKodu;
            if (string.IsNullOrEmpty(sorgulanacakKod) && aktifSenaryo.evrakTipi == MusteriEvrakTipi.KimlikVeKirmiziRecete && aktifSenaryo.kirmiziReceteVerisi != null)
            {
                sorgulanacakKod = aktifSenaryo.kirmiziReceteVerisi.receteNo;
            }

            ReceteVerisi gecerliRecete = (receteSorguManager != null)
                ? receteSorguManager.ReceteGetir(sorgulanacakKod)
                : null;

            if (gecerliRecete == null || gecerliRecete.gerekliIlaclar == null || gecerliRecete.gerekliIlaclar.Count == 0)
            {
                paraVeIlacManager.CezaUygula();
                if (gunSonuManager != null)
                    gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Sistemde kayitli olmayan gecersiz receteye satis yapildi.", -ceza);
                return;
            }

            foreach (ReceteIlacKalemi kalem in gecerliRecete.gerekliIlaclar)
            {
                if (!string.IsNullOrEmpty(kalem.ilacAdi))
                    beklenenIlaclar.Add(kalem.ilacAdi.Trim().ToLowerInvariant());
            }
        }

        if (RafIlaci.seciliIlaclar.Count != beklenenIlaclar.Count)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenenden eksik veya fazla sayida ilac verildi.", -ceza);
            return;
        }

        int toplamKazanc = 0;
        bool hataliIlacVar = false;

        foreach (RafIlaci secilen in RafIlaci.seciliIlaclar)
        {
            string temizAd = secilen.ilacAdi.Trim().ToLowerInvariant();
            if (beklenenIlaclar.Contains(temizAd))
            {
                beklenenIlaclar.Remove(temizAd);
                toplamKazanc += paraVeIlacManager.IlacSatisFiyatiGetir(secilen.ilacAdi);
            }
            else
            {
                hataliIlacVar = true;
                break;
            }
        }

        if (hataliIlacVar || beklenenIlaclar.Count > 0)
        {
            paraVeIlacManager.CezaUygula();
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, false, "Istenen ilac yerine yanlis ilac verildi.", -ceza);
        }
        else
        {
            paraVeIlacManager.ParaKazan(toplamKazanc);
            if (gunSonuManager != null)
                gunSonuManager.MusteriSonucuKaydet(musteriAdi, true, "Dogru ilaclar satildi.", toplamKazanc);
        }
    }

    private IEnumerator MusteriyiGonderVeSiradakineGec()
    {
        musteriSahnede = false;
        EvraklariTemizle();

        if (dialogueManager != null) dialogueManager.EndDialogue();
        if (kimlikKarsilastirmaManager != null) kimlikKarsilastirmaManager.EkraniSifirla();

        if (customerSprite != null && customerSprite.activeSelf)
        {
            CustomerAnimasyon anim = customerSprite.GetComponent<CustomerAnimasyon>();
            if (anim != null)
            {
                bool gidisTamamlandi = false;
                anim.GidisAnimasyonunuBaslat(() => gidisTamamlandi = true);
                yield return new WaitUntil(() => gidisTamamlandi);
            }
            customerSprite.SetActive(false);
        }

        aktifMusteriIndex++;

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        yield return new WaitForSeconds(sonrakiMusteriBeklemeSuresi);

        if (timeManager != null && timeManager.gunBitti)
            yield break;

        List<MusteriSenaryosu> bugununListesi = AktifGununListesiniGetir();
        if (bugununListesi != null && aktifMusteriIndex < bugununListesi.Count)
        {
            SiradakiMusteriyiCagir();
        }
    }

    private void EvraklariTemizle()
    {
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        RafIlaci.MasadakiIlaclariTemizle();
    }
}