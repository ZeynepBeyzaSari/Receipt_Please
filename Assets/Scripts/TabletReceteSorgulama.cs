using UnityEngine;
using TMPro;

public class TabletReceteSorgulama : MonoBehaviour
{
    public TMP_InputField receteNoInput;
    public TMP_Text receteSonucText;

    public void ReceteSorgula()
    {
        string receteNo = receteNoInput.text.Trim();

        if (string.IsNullOrEmpty(receteNo))
        {
            receteSonucText.text =
                "<color=#FACC15>Lütfen reçete numarasý giriniz.</color>";
            return;
        }

        if (receteNo == "1001")
        {
            receteSonucText.text =
                "Reçete No: 1001\n" +
                "Hasta Adý Soyadý: Ahmet Yýlmaz\n" +
                "Reçetedeki Ýlaçlar: Test Ýlaç 1\n" +
                "Reçete Tarihi: 20.12.2026\n" +
                "Reçete Durumu: <color=#4ADE80><b>GEÇERLÝ</b></color>";
        }
        else if (receteNo == "1002")
        {
            receteSonucText.text =
                "Reçete No: 1002\n" +
                "Hasta Adý Soyadý: Ayþe Demir\n" +
                "Reçetedeki Ýlaçlar: Test Ýlaç 2\n" +
                "Reçete Tarihi: 20.12.2026\n" +
                "Reçete Durumu: <color=#FACC15><b>KULLANILMIÞ</b></color>";
        }
        else
        {
            receteSonucText.text =
                "<color=#F87171><b>REÇETE BULUNAMADI!</b></color>\n\n" +
                "Lütfen reçete numarasýný kontrol ediniz.";
        }
    }
}