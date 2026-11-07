using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public TabController tabController; // Eðer sekme deðiþtirme scriptin varsa buraya baðlayabilirsin

    void Start()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(!menuCanvas.activeSelf);
        }
    } // <-- UNUTULAN PARANTEZ BURADAYDI

    // Doðrudan Bilgisayara basýldýðýnda çaðrýlacak metot
    public void OpenComputerMenu()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(true);

            // Eðer Computer sekmesine otomatik geçmesini istiyorsan 
            // TabController scriptindeki Computer sekmesini açan metodu burada çaðýrabilirsin.
            // Örn: if (tabController != null) tabController.SelectTab(0);
        }
    }

    // UI üzerindeki 'X' (Kapat) butonuna baðlayabileceðin metot
    public void CloseMenu()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false);
        }
    }
}
