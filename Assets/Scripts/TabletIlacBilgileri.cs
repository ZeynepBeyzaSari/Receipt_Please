
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TabletIlacBilgileri : MonoBehaviour
{
    public TMP_Text ilacAdiText;
    public TMP_Text ilacAciklamaText;

    public Transform listeContent;
    public Button ilacButtonPrefab;

    [System.Serializable]
    public class IlacBilgisi
    {
        public string ilacAdi;
        public string etkenMadde;
        public string kullanimAmaci;
        public string yanEtkiler;
        public string receteDurumu;
    }

    public IlacBilgisi[] ilaclar;

    private string[] urunKodlari =
    {
        "ilac1", "ilac2", "ilac3", "ilac4",
        "ilac5", "ilac6", "ilac7", "ilac8",
        "ilac9", "ilac10", "ilac11", "ilac12",
        "ilac19", "ilac20", "ilac21", "ilac22",
        "ilac23", "ilac24", "ilac25", "ilac26",
        "ilac27"
    };

    private string[] urunAdlari =
    {
        "Painkiller",
        "Muscle Relaxant",
        "Eye Drops",
        "Antiseptic",
        "Bandage",
        "Antibiotic",
        "Blue Cream",
        "Yellow Cream",
        "Pill Tablet",
        "Pill Box",
        "Diabetes Medicine",
        "Rheumatism Medicine",
        "Omega-3",
        "Vitamin D3",
        "Calcium",
        "Magnesium",
        "Biotin",
        "Creatine",
        "Collagen",
        "Multivitamin",
        "Vitamin B12"
    };

    private string[] kullanimAmaclari =
    {
        "Used to relieve pain.",
        "Used to relieve muscle spasms and tension.",
        "Used for eye-related conditions.",
        "Used to disinfect the skin.",
        "Used to protect and cover wounds.",
        "Used to treat bacterial infections.",
        "Antibiotic cream for bacterial skin infections.",
        "Used to promote hair and fur growth.",
        "Tablet medication. Specific use not yet defined.",
        "Packaged pills. Specific use not yet defined.",
        "Used to help manage blood sugar levels.",
        "Used to manage rheumatic conditions.",
        "Supports heart and brain health.",
        "Supports calcium absorption and bone health.",
        "Supports bone and teeth health.",
        "Supports normal muscle and nerve function.",
        "Supports normal nutrient metabolism.",
        "Supports short-duration, high-intensity exercise.",
        "Supports skin and connective tissue health.",
        "Provides a combination of vitamins.",
        "Supports nerve function and red blood cell formation."
    };

    void Start()
    {
        if (listeContent == null || ilacButtonPrefab == null)
            return;

        ListeOlustur();
    }

    void ListeOlustur()
    {
        for (int i = 0; i < urunAdlari.Length; i++)
        {
            int index = i;

            Button yeniButon = Instantiate(
                ilacButtonPrefab, listeContent
            );

            yeniButon.name = urunKodlari[i] + "_Button";

            TMP_Text butonText =
                yeniButon.GetComponentInChildren<TMP_Text>(true);

            if (butonText != null)
                butonText.text = urunAdlari[i];

            yeniButon.onClick = new Button.ButtonClickedEvent();

            yeniButon.onClick.AddListener(
                () => IlacGoster(index)
            );

            yeniButon.gameObject.SetActive(true);
        }

        IlacGoster(0);
    }

    public void IlacGoster(int index)
    {
        if (index < 0 || index >= urunAdlari.Length)
            return;

        bool takviye = index >= 12;

        bool kirmiziRecete =
            index == 6 ||
            index == 7 ||
            index == 10 ||
            index == 11;

        string receteDurumu = kirmiziRecete
            ? "<color=#F87171>RED PRESCRIPTION</color>"
            : "Not specified";

        ilacAdiText.text = urunAdlari[index];

        ilacAciklamaText.text =
            "Product Code: " + urunKodlari[index] +
            "\n\nCategory: " +
            (takviye ? "Supplement" : "Medicine") +
            "\n\nUsage: " + kullanimAmaclari[index] +
            "\n\nPrescription: " + receteDurumu;
    }
}
