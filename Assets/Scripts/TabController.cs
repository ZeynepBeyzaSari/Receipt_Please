using UnityEngine;

public class TabController : MonoBehaviour
{
    public GameObject computerPage; // Hierarchy'deki ComputerPage objesini buraya baðla

    void Start()
    {
        // Oyun baþladýðýnda doðrudan ComputerPage aktif olsun
        ShowComputerPage();
    }

    public void ShowComputerPage()
    {
        if (computerPage != null)
        {
            computerPage.SetActive(true);
        }
    }
}