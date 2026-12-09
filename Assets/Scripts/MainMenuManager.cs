using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Oyun Sahnesi Adi")]
    public string oyunSahneAdi = "SampleScene"; // Kendi oyun sahnenin tam adini buraya yaz

    // START TUSU: Kayit varsa kaldigi gunden devam eder, yoksa 1. gunden baslar
    public void StartOyunuBaslat()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(oyunSahneAdi);
    }

    // RESTART TUSU: JSON kayit dosyasini siler ve 1. gunden sifirdan baslatir
    public void RestartOyunuSifirla()
    {
        Time.timeScale = 1f;
        SaveManager.KaydiSil();
        SceneManager.LoadScene(oyunSahneAdi);
    }

    // OPTIONS TUSU: Simdilik bos, ileride ses/ayar paneli eklenebilir
    public void OptionsAc()
    {
        Debug.Log("Options butonuna basildi.");
    }

    // QUIT TUSU: Oyundan cikar
    public void QuitOyundanCik()
    {
        Debug.Log("Oyundan cikiliyor...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}