/*using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public TabController tabController; // E�er sekme de�i�tirme scriptin varsa buraya ba�layabilirsin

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

    // Do�rudan Bilgisayara bas�ld���nda �a�r�lacak metot
    public void OpenComputerMenu()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(true);

            // E�er Computer sekmesine otomatik ge�mesini istiyorsan 
            // TabController scriptindeki Computer sekmesini a�an metodu burada �a��rabilirsin.
            // �rn: if (tabController != null) tabController.SelectTab(0);
        }
    }

    // UI �zerindeki 'X' (Kapat) butonuna ba�layabilece�in metot
    public void CloseMenu()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false);
        }
    }
}*/
using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public TabController tabController;

    void Start()
    {
        if (menuCanvas != null) menuCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (menuCanvas != null) menuCanvas.SetActive(!menuCanvas.activeSelf);
    }

    public void OpenComputerMenu()
    {
        if (menuCanvas != null) menuCanvas.SetActive(true);
    }

    public void CloseMenu()
    {
        if (menuCanvas != null) menuCanvas.SetActive(false);
    }
}
