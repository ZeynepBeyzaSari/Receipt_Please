/*using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ReceteVerisi
{
    public string receteNo;          // �rn: "RX-104" veya "4829"
    public string doktorAdi;         // �rn: "Dr. Ay�e Kaya"
    [TextArea(2, 4)]
    public string hastaBelirtileri;  // �rn: "Y�ksek ate�, bo�az a�r�s�"
    public string ilacAdi;           // �rn: "Augmentin 1000mg"
    public Sprite ilacGorseli;       // �lac�n pixel-art resmi
}

public class ReceteSorguManager : MonoBehaviour
{
    [Header("Girdi ve Tetikleyici UI")]
    public TMP_InputField inputFieldReceteNo;
    public Button btnSorgula;

    [Header("Sonu� Paneli ve ��erik")]
    public GameObject sonucPaneli;
    public TextMeshProUGUI txtDrName;
    public TextMeshProUGUI txtIllnessName;
    public TextMeshProUGUI txtMedicineName;
    public Image medicineImage;

    [Header("Hata / Bulunamad� Uyar�s�")]
    public GameObject hataPaneli;      // "Re�ete Bulunamad�!" yazan obje
    public TextMeshProUGUI txtHataMesaji; // (�ste�e ba�l�) Uyar� metni

    [Header("Re�ete Veritaban�")]
    public List<ReceteVerisi> receteListesi = new List<ReceteVerisi>();

    private void Start()
    {
        if (inputFieldReceteNo != null)
        {
            inputFieldReceteNo.caretWidth = 0;
            inputFieldReceteNo.selectionColor = new Color(0, 0, 0, 0);

            // Kutuya t�kland��� (odaklan�ld���) an i�indeki eski metni otomatik siler
            inputFieldReceteNo.onSelect.AddListener((string metin) =>
            {
                inputFieldReceteNo.text = "";
            });
        }
    


        // Ba�lang��ta hem sonu� panelini hem hata mesaj�n� gizle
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

        // Her yeni sorguda �nce eski ekranlar� temizle
        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);

        if (string.IsNullOrEmpty(girilenNo))
        {
            HataGoster("L�tfen bir re�ete numaras� girin!");
            return;
        }

        // Listede b�y�k/k���k harf duyars�z arama yap (rx-101 yazsa da RX-101 bulur)
        ReceteVerisi bulunanRecete = receteListesi.Find(r =>
            r.receteNo.Trim().Equals(girilenNo, System.StringComparison.OrdinalIgnoreCase)
        );

        if (bulunanRecete != null)
        {
            // RE�ETE BULUNDU: Bilgileri doldur ve paneli a�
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
            // RE�ETE BULUNAMADI: Hata uyar�s�n� g�ster
            HataGoster("KAYIT BULUNAMADI!\nGe�ersiz re�ete numaras�!");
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
}*/
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ReceteVerisi
{
    public string receteNo;
    public string doktorAdi;
    [TextArea(2, 4)]
    public string hastaBelirtileri;
    public string ilacAdi;
    public Sprite ilacGorseli;
}

public class ReceteSorguManager : MonoBehaviour
{
    [Header("Girdi ve Tetikleyici UI")]
    public TMP_InputField inputFieldReceteNo;
    public Button btnSorgula;

    [Header("Sonuc Paneli ve Icerik")]
    public GameObject sonucPaneli;
    public TextMeshProUGUI txtDrName;
    public TextMeshProUGUI txtIllnessName;
    public TextMeshProUGUI txtMedicineName;
    public Image medicineImage;

    [Header("Hata / Bulunamadi Uyarisi")]
    public GameObject hataPaneli;
    public TextMeshProUGUI txtHataMesaji;

    [Header("Recete Veritabani")]
    public List<ReceteVerisi> receteListesi = new List<ReceteVerisi>();

    private void Start()
    {
        if (inputFieldReceteNo != null)
        {
            inputFieldReceteNo.caretWidth = 0;
            inputFieldReceteNo.selectionColor = new Color(0, 0, 0, 0);

            inputFieldReceteNo.onSelect.AddListener((string metin) =>
            {
                inputFieldReceteNo.text = "";
            });
        }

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

        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);

        if (string.IsNullOrEmpty(girilenNo))
        {
            HataGoster("Lutfen bir recete numarasi girin!");
            return;
        }

        ReceteVerisi bulunanRecete = receteListesi.Find(r =>
            r.receteNo.Trim().Equals(girilenNo, System.StringComparison.OrdinalIgnoreCase)
        );

        if (bulunanRecete != null)
        {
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
            HataGoster("KAYIT BULUNAMADI!\nGecersiz recete numarasi!");
        }
    }

    private void HataGoster(string mesaj)
    {
        if (hataPaneli != null)
        {
            hataPaneli.SetActive(true);
            if (txtHataMesaji != null) txtHataMesaji.text = mesaj;
        }
        else
        {
            Debug.LogWarning(mesaj);
        }
    }
}