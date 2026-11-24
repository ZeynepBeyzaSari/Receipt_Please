
using UnityEngine;
using TMPro;
public class TimeManager : MonoBehaviour
{
    public GameObject gunBittiPanel;
    public TMP_Text saatText;
    [Header("Saat Ayarlari")]
    public float gunSuresi = 120f;
    public float kalanSure;
    public bool gunBitti = false;

    void Start()
    {
        kalanSure = gunSuresi;
    }

    void Update()
    {
        if (gunBitti) return;

        kalanSure -= Time.deltaTime;
        kalanSure = Mathf.Max(0, kalanSure);

        int dakika = Mathf.FloorToInt(kalanSure / 60);
        int saniye = Mathf.FloorToInt(kalanSure % 60);

        if (saatText != null)
        {
            saatText.text = $"{dakika:00}:{saniye:00}";
        }
        if (kalanSure <= 0)
        {
            kalanSure = 0;
            gunBitti = true;

            if (gunBittiPanel != null)
            {
                gunBittiPanel.SetActive(true);
            }

            Debug.Log("Gun bitti!");
        }
    }
}
