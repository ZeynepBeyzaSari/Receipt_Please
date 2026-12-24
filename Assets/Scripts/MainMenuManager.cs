using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Oyun Sahnesi Adi")]
    public string oyunSahneAdi = "SampleScene";

    [Header("Sozlesme Paneli")]
    public GameObject panelSozlesme; // <-- Eksik olan satir bu

    public void StartOyunuBaslat()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(oyunSahneAdi);
    }

    public void RestartOyunuSifirla()
    {
        Time.timeScale = 1f;
        SaveManager.KaydiSil();
        SceneManager.LoadScene(oyunSahneAdi);
    }

    public void RestartIcinSozlesmeAc()
    {
        Time.timeScale = 1f;
        SaveManager.KaydiSil();

        PlayerPrefs.DeleteKey("SozlesmeImzalandi");
        PlayerPrefs.DeleteKey("OyuncuIsmi");
        PlayerPrefs.Save();

        if (panelSozlesme != null)
            panelSozlesme.SetActive(true);
    }

    public void OptionsAc()
    {
        Debug.Log("Options butonuna basildi.");
    }

    public void QuitOyundanCik()
    {
        Debug.Log("Oyundan cikiliyor...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
