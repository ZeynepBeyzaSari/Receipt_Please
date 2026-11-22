using UnityEngine;
using TMPro;

public class ReceteKarti : MonoBehaviour
{
    [Header("Recete Uzerinde Yazan Aktif Veri")]
    public string receteKodu;

    [Header("Recete Karti Uzerindeki Yazi Bileseni")]
    public TMP_Text txtKartReceteKodu; // Hem 3D TextMeshPro hem UI TextMeshProUGUI kabul eder

    public void ReceteyiGuncelle(string yeniKod)
    {
        receteKodu = yeniKod;

        if (txtKartReceteKodu != null)
        {
            txtKartReceteKodu.text = receteKodu;
        }
    }
}