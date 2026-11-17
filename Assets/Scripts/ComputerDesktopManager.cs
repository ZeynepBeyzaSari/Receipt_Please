/*using UnityEngine;

public class ComputerDesktopManager : MonoBehaviour
{
    [Header("Monit�r ��i Pencereler")]
    public GameObject inventoryPage; // Hierarchy'deki InventoryPage
    public GameObject settingsPage;  // Hierarchy'deki SettingsPage

    void Start()
    {
        // Bilgisayar ilk a��ld���nda pencereler kapal� dursun, sadece masa�st� g�r�ns�n
        CloseAllWindows();
    }

    // InventoryButton bas�l�nca �al��acak
    public void OpenInventory()
    {
        CloseAllWindows();
        if (inventoryPage != null)
        {
            inventoryPage.SetActive(true);
        }
    }

    // SettingsButton bas�l�nca �al��acak
    public void OpenSettings()
    {
        CloseAllWindows();
        if (settingsPage != null)
        {
            settingsPage.SetActive(true);
        }
    }

    // PlayerButton ve MedicineButton i�in �imdilik bo� metotlar (ileride doldurabilirsin)
    public void OpenPlayerFile()
    {
        Debug.Log("Player dosyas� hen�z haz�rlanmad�.");
    }

    public void OpenMedicineFile()
    {
        Debug.Log("Medicine dosyas� hen�z haz�rlanmad�.");
    }

    // Pencerelerin i�indeki BackButton / Kapat butonlar�na ve s�f�rlamalara ba�lanacak
    public void CloseAllWindows()
    {
        if (inventoryPage != null) inventoryPage.SetActive(false);
        if (settingsPage != null) settingsPage.SetActive(false);
    }
}*/
/*using UnityEngine;

public class ComputerDesktopManager : MonoBehaviour
{
    [Header("Monit�r ��i Pencereler")]
    public GameObject inventoryPage;
    public GameObject settingsPage;

    void OnEnable()
    {
        // Ekran (ComputerPage) her a��ld���nda pencereler kapal� olarak ba�las�n
        CloseAllWindows();
    }

    void Start()
    {
        CloseAllWindows();
    }

    public void OpenInventory()
    {
        CloseAllWindows();
        if (inventoryPage != null) inventoryPage.SetActive(true);
    }

    public void OpenSettings()
    {
        CloseAllWindows();
        if (settingsPage != null) settingsPage.SetActive(true);
    }

    public void CloseAllWindows()
    {
        if (inventoryPage != null) inventoryPage.SetActive(false);
        if (settingsPage != null) settingsPage.SetActive(false);
    }
}*/
using UnityEngine;

public class ComputerDesktopManager : MonoBehaviour
{
    [Header("Monitor Ici Pencereler")]
    public GameObject inventoryPage;
    public GameObject settingsPage;

    void OnEnable() { CloseAllWindows(); }
    void Start() { CloseAllWindows(); }

    public void OpenInventory()
    {
        CloseAllWindows();
        if (inventoryPage != null) inventoryPage.SetActive(true);
    }

    public void OpenSettings()
    {
        CloseAllWindows();
        if (settingsPage != null) settingsPage.SetActive(true);
    }

    public void CloseAllWindows()
    {
        if (inventoryPage != null) inventoryPage.SetActive(false);
        if (settingsPage != null) settingsPage.SetActive(false);
    }
}