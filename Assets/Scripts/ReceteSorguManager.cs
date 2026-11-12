using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ReceteVerisi
{
    public string receteNo;          // Örn: "RX-104" veya "4829"
    public string doktorAdi;         // Örn: "Dr. Ayþe Kaya"
    [TextArea(2, 4)]
    public string hastaBelirtileri;  // Örn: "Yüksek ateþ, boðaz aðrýsý"
    public string ilacAdi;           // Örn: "Augmentin 1000mg"
    public Sprite ilacGorseli;       // Ýlacýn pixel-art resmi
}

public class ReceteSorguManager : MonoBehaviour
{
    [Header("Girdi ve Tetikleyici UI")]
    public TMP_InputField inputFieldReceteNo;
    public Button btnSorgula;

    [Header("Sonuç Paneli ve Ýçerik")]
    public GameObject sonucPaneli;
    public TextMeshProUGUI txtDrName;
    public TextMeshProUGUI txtIllnessName;
    public TextMeshProUGUI txtMedicineName;
    public Image medicineImage;

    [Header("Hata / Bulunamadý Uyarýsý")]
    public GameObject hataPaneli;      // "Reçete Bulunamadý!" yazan obje
    public TextMeshProUGUI txtHataMesaji; // (Ýsteðe baðlý) Uyarý metni

    [Header("Reçete Veritabaný")]
    public List<ReceteVerisi> receteListesi = new List<ReceteVerisi>();

    private void Start()
    {
        if (inputFieldReceteNo != null)
        {
            inputFieldReceteNo.caretWidth = 0;
            inputFieldReceteNo.selectionColor = new Color(0, 0, 0, 0);

            // Kutuya týklandýðý (odaklanýldýðý) an içindeki eski metni otomatik siler
            inputFieldReceteNo.onSelect.AddListener((string metin) =>
            {
                inputFieldReceteNo.text = "";
            });
        }
    


        // Baþlangýçta hem sonuç panelini hem hata mesajýný gizle
        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);

        if (btnSorgula != null)
        {
            btnSorgula.onClick.RemoveAllListeners();
            btnSorgula.onClick.AddListener(SorgulaRecete);
        }
    }

    public void SorgulaRecete()
    {
        string girilenNo = inputFieldReceteNo != null ? inputFieldReceteNo.text.Trim() : "";

        // Her yeni sorguda önce eski ekranlarý temizle
        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);

        if (string.IsNullOrEmpty(girilenNo))
        {
            HataGoster("Lütfen bir reçete numarasý girin!");
            return;
        }

        // Listede büyük/küçük harf duyarsýz arama yap (rx-101 yazsa da RX-101 bulur)
        ReceteVerisi bulunanRecete = receteListesi.Find(r =>
            r.receteNo.Trim().Equals(girilenNo, System.StringComparison.OrdinalIgnoreCase)
        );

        if (bulunanRecete != null)
        {
            // REÇETE BULUNDU: Bilgileri doldur ve paneli aç
            if (txtDrName != null) txtDrName.text = bulunanRecete.doktorAdi;
            if (txtIllnessName != null) txtIllnessName.text = bulunanRecete.hastaBelirtileri;
            if (txtMedicineName != null) txtMedicineName.text = bulunanRecete.ilacAdi;

            if (medicineImage != null)
            {
                if (bulunanRecete.ilacGorseli != null)
                {
                    medicineImage.sprite = bulunanRecete.ilacGorseli;
                    medicineImage.enabled = true;
                }
                else
                {
                    medicineImage.enabled = false;
                }
            }

            if (sonucPaneli != null) sonucPaneli.SetActive(true);
        }
        else
        {
            // REÇETE BULUNAMADI: Hata uyarýsýný göster
            HataGoster("KAYIT BULUNAMADI!\nGeçersiz reçete numarasý!");
        }
    }

    private void HataGoster(string mesaj)
    {
        if (hataPaneli != null)
        {
            hataPaneli.SetActive(true);
            if (txtHataMesaji != null)
            {
                txtHataMesaji.text = mesaj;
            }
        }
        else
        {
            Debug.LogWarning(mesaj);
        }
    }
}