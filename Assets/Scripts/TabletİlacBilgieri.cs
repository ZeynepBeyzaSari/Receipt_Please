
using UnityEngine;
using TMPro;

public class TabletIlacBilgileri : MonoBehaviour
{
    public TMP_Text ilacAdiText;
    public TMP_Text ilacAciklamaText;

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

    public void IlacGoster(int index)
    {
        if (index < 0 || index >= ilaclar.Length)
            return;

        IlacBilgisi ilac = ilaclar[index];

        ilacAdiText.text = ilac.ilacAdi;

        ilacAciklamaText.text =
            "Etken Madde: " + ilac.etkenMadde +
            "\n\nKullaným Amacý: " + ilac.kullanimAmaci +
            "\n\nYan Etkiler: " + ilac.yanEtkiler +
            "\n\nReçete Durumu: " + ilac.receteDurumu;
    }
}
