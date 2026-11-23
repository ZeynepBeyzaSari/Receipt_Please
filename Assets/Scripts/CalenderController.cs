
using UnityEngine;

public class CalenderController : MonoBehaviour
{
    [SerializeField] private GameObject[] takvimGunleri;
    [SerializeField] private int aktifGun = 1;

    void Start()
    {
        GunuGoster(aktifGun);
    }

    public void GunuGoster(int gun)
    {
        if (takvimGunleri == null || takvimGunleri.Length == 0)
        {
            Debug.LogWarning("Takvim günleri henüz atanmadý.");
            return;
        }

        aktifGun = Mathf.Clamp(gun, 1, takvimGunleri.Length);

        for (int i = 0; i < takvimGunleri.Length; i++)
        {
            if (takvimGunleri[i] != null)
            {
                takvimGunleri[i].SetActive(i == aktifGun - 1);
            }
        }
    }

    public void SonrakiGun()
    {
        if (takvimGunleri == null || takvimGunleri.Length == 0)
            return;

        int yeniGun = aktifGun + 1;

        if (yeniGun > takvimGunleri.Length)
            yeniGun = 1;

        GunuGoster(yeniGun);
    }
}
