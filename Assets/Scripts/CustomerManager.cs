using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [Header("Müşteri Görseli")]
    public GameObject customerSprite; 

    [Header("Masaya Konacak Evrak Şablonları")]
    public GameObject idPrefab;       
    public GameObject recetePrefab;   

    [Header("Masadaki Doğma Noktaları")]
    public Transform idSpawnPoint;    
    public Transform receteSpawnPoint;

    // Masadaki mevcut evrakları takip etmek için
    private GameObject currentID;
    private GameObject currentRecete;

    void Start()
    {
        // Oyun başladığında müşteri gizli olsun
        customerSprite.SetActive(false);
    }

    void Update()
    {
        // Simülasyonu test etmek için BOŞLUK (Space) tuşunu kullanıyoruz
        if (Input.GetKeyDown(KeyCode.Space))
        {
            MusteriyiCagir();
        }
    }

    public void MusteriyiCagir()
    {
        // 1. Masada eski müşteriden kalan evraklar varsa onları yok et
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);

        // 2. Müşteri görselini aktif et (geldiğini simüle et)
        customerSprite.SetActive(true);

        // 3. Masaya yeni evrakları oluştur (Instantiate)
        // İpucu: Quaternion.Euler ile kağıtların masaya dümdüz değil, -15 ile 15 derece arası rastgele hafif yamuk açılarla düşmesini sağlıyoruz. Bu çok daha doğal hissettirir.
        
        currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
        currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
    }
}