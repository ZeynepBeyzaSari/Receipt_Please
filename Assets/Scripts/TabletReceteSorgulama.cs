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
                "<color=#FACC15>Enter a prescription number.</color>";
            return;
        }

        if (receteNo == "1001")
        {
            receteSonucText.text =
                "Prescription No: 1001\n" +
                "Patient: Ahmet Yýlmaz\n" +
                "Medicines: Test Ýlaç 1\n" +
                "Production Date: 20.12.2026\n" +
                "Status: <color=#4ADE80><b>VALID</b></color>";
        }
        else if (receteNo == "1002")
        {
            receteSonucText.text =
                "Prescription No: 1002\n" +
                "Patient: Ayþe Demir\n" +
                "Medicines: Test Ýlaç 2\n" +
                "Production Date: 20.12.2026\n" +
                "Status: <color=#FACC15><b>USED</b></color>";
        }
        else
        {
            receteSonucText.text =
                "<color=#F87171><b>PRESCRIPTION NOT FOUND!</b></color>\n\n" +
                "Check the prescription number.";
        }
    }
}