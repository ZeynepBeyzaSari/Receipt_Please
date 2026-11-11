using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReceteSorguManager : MonoBehaviour
{
    [Header("Girdi ve Tetikleyici UI")]
    public TMP_InputField inputFieldReceteNo; // InputField_ReçeteNo
    public Button btnSorgula;                 // Sorgula

    [Header("Sonuç Paneli ve Ýçerik")]
    public GameObject sonucPaneli;            // SonuçPaneli
    public TextMeshProUGUI txtDrName;         // txt_Dr.Name
    public TextMeshProUGUI txtIllnessName;    // txt_IllnessName
    public TextMeshProUGUI txtMedicineName;   // txt_MedicineName
    public Image medicineImage;               // MedicineImage

    private void Start()
    {
        // World Space Canvas scaling bug'larýný ve kaymalarý koda sýfýrlatýyoruz
        if (inputFieldReceteNo != null)
        {
            inputFieldReceteNo.caretWidth = 0; // Devasa dikey imleç bloðunu tamamen yok eder
            inputFieldReceteNo.selectionColor = new Color(0, 0, 0, 0); // Arka plan seçim alanýný þeffaf yapar

            // Metin yazýlýrken dikeyde zýplamasýný engellemek için dikey hizalamayý sabitler
            if (inputFieldReceteNo.textComponent != null)
            {
                inputFieldReceteNo.textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                inputFieldReceteNo.textComponent.enableAutoSizing = false;
            }
        }

        if (sonucPaneli != null)
        {
            sonucPaneli.SetActive(false);
        }

        if (btnSorgula != null)
        {
            btnSorgula.onClick.AddListener(SorgulaRecete);
        }
    }

    public void SorgulaRecete()
    {
        string girilenNo = inputFieldReceteNo != null ? inputFieldReceteNo.text.Trim() : "";

        if (string.IsNullOrEmpty(girilenNo))
        {
            Debug.LogWarning("Reçete numarasý boþ girildi!");
            return;
        }

        if (sonucPaneli != null)
        {
            sonucPaneli.SetActive(true);
        }

        if (txtDrName != null)
            txtDrName.text = "Doktor: Dr. Ahmet Yýlmaz";

        if (txtIllnessName != null)
            txtIllnessName.text = "Hastalýk/Semptom: Yüksek Ateþ, Öksürük";

        if (txtMedicineName != null)
            txtMedicineName.text = "Ýlaç: Parasetamol (2 Kutu)";

        if (medicineImage != null)
        {
            medicineImage.enabled = true;
        }
    }
}
