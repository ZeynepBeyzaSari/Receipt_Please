/*using System.Collections.Generic;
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
            HataGoster("Please enter a recipe number!");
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
            HataGoster("NO RECORD FOUND!\nInvalid recipe number!");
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
}*/
/*using System.Collections.Generic;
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
    public List<string> gerekliIlaclar = new List<string>(); // 1 veya daha fazla ilac eklenebilir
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

    public ReceteVerisi ReceteGetir(string receteKodu)
    {
        if (string.IsNullOrEmpty(receteKodu)) return null;

        return receteListesi.Find(r =>
            r.receteNo.Trim().Equals(receteKodu.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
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

        ReceteVerisi bulunanRecete = ReceteGetir(girilenNo);

        if (bulunanRecete != null)
        {
            if (txtDrName != null) txtDrName.text = bulunanRecete.doktorAdi;
            if (txtIllnessName != null) txtIllnessName.text = bulunanRecete.hastaBelirtileri;

            // Birden fazla ilac varsa alt alta listeler
            if (txtMedicineName != null)
            {
                if (bulunanRecete.gerekliIlaclar != null && bulunanRecete.gerekliIlaclar.Count > 0)
                    txtMedicineName.text = string.Join("\n", bulunanRecete.gerekliIlaclar);
                else
                    txtMedicineName.text = "Ilac kaydi yok";
            }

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
}*/
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ReceteIlacKalemi
{
    public string ilacAdi;      // Arka planda dogrulama icin (RafIlaci.ilacAdi ile birebir ayni)
    public Sprite ilacGorseli;  // PC ekraninda gorunecek ilac fotografi
}

[System.Serializable]
public class ReceteVerisi
{
    public string receteNo;
    public string doktorAdi;
    [TextArea(2, 4)]
    public string hastaBelirtileri;
    public List<ReceteIlacKalemi> gerekliIlaclar = new List<ReceteIlacKalemi>(); // 1 veya 2 ilac eklenebilir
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

    [Header("Ilac Gorsel Alanlari (1 veya 2 Slot)")]
    public Image[] medicineImages; // Inspector'da boyutunu 2 yapip 2 adet Image sloti bagla

    [Header("Hata / Bulunamadi Uyarisi")]
    public GameObject hataPaneli;
    public TextMeshProUGUI txtHataMesaji;

    [Header("Recete Veritabani")]
    public List<ReceteVerisi> receteListesi = new List<ReceteVerisi>();

    private void Start()
    {
        if (inputFieldReceteNo != null)
        {
            // İmleç ve metin ölçüleri TMP imleci oluşmadan önce sahnede tanımlıdır.
            inputFieldReceteNo.selectionColor = new Color(0, 0, 0, 0);

            inputFieldReceteNo.onSelect.AddListener((string metin) =>
            {
                inputFieldReceteNo.text = "";
            });
        }

        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);
        IlacGorselleriniTemizle();

        if (btnSorgula != null)
        {
            btnSorgula.onClick.RemoveAllListeners();
            btnSorgula.onClick.AddListener(SorgulaRecete);
        }
    }

    public ReceteVerisi ReceteGetir(string receteKodu)
    {
        if (string.IsNullOrEmpty(receteKodu)) return null;

        return receteListesi.Find(r =>
            r.receteNo.Trim().Equals(receteKodu.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );
    }

    public void DenemeyiTemizle(ReceteVerisi kayit)
    {
        receteListesi.Remove(kayit);
        inputFieldReceteNo.text = "";
        sonucPaneli.SetActive(false);
        hataPaneli.SetActive(false);
        IlacGorselleriniTemizle();
    }

    public void SorgulaRecete()
    {
        string girilenNo = inputFieldReceteNo != null ? inputFieldReceteNo.text.Trim() : "";

        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (hataPaneli != null) hataPaneli.SetActive(false);
        IlacGorselleriniTemizle();

        var tutorial = TutorialManager.Instance;
        if (tutorial != null && tutorial.tutorialAktif &&
            ReceteGetir(girilenNo) != tutorial.denemeRecetesi)
        {
            HataGoster("Check the code on my prescription and try again.");
            return;
        }

        if (string.IsNullOrEmpty(girilenNo))
        {
            HataGoster("Enter a prescription number!");
            return;
        }

        ReceteVerisi bulunanRecete = ReceteGetir(girilenNo);

        if (bulunanRecete != null)
        {
            if (txtDrName != null) txtDrName.text = (bulunanRecete.doktorAdi ?? "").Replace("Doktor ismi:", "Doctor:");
            if (txtIllnessName != null) txtIllnessName.text = (bulunanRecete.hastaBelirtileri ?? "").Replace("Belirtiler:", "Symptoms:");

            // Recetede kac ilac varsa (1 veya 2) o kadar gorsel slotunu ac ve fotografini koy
            if (medicineImages != null && bulunanRecete.gerekliIlaclar != null)
            {
                for (int i = 0; i < bulunanRecete.gerekliIlaclar.Count; i++)
                {
                    if (i >= medicineImages.Length) break;

                    if (medicineImages[i] != null && bulunanRecete.gerekliIlaclar[i].ilacGorseli != null)
                    {
                        medicineImages[i].sprite = bulunanRecete.gerekliIlaclar[i].ilacGorseli;
                        medicineImages[i].gameObject.SetActive(true);
                    }
                }
            }

            if (sonucPaneli != null) sonucPaneli.SetActive(true);
            if (tutorial != null) tutorial.OlayBildir(TutorialBeklenenEylem.ReceteSorgula);
        }
        else
        {
            HataGoster("NOT FOUND!\nInvalid prescription number!");
        }
    }

    private void IlacGorselleriniTemizle()
    {
        if (medicineImages == null) return;
        foreach (Image img in medicineImages)
        {
            if (img != null)
            {
                img.sprite = null;
                img.gameObject.SetActive(false);
            }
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