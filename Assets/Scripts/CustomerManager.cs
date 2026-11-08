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

    [Header("Başlangıç Diyaloğu")]
    public DialogueNode ilkDiyalogDosyasi; // Space'e basınca başlayacak ilk diyalog

    private GameObject currentID;
    private GameObject currentRecete;

    void Start()
    {
        // Oyun başladığında müşteri gizli olsun
        if (customerSprite != null)
            customerSprite.SetActive(false);
    }

    void Update()
    {
        // Klavyeden Boşluk (Space) tuşuna basıldığında
        if (Input.GetKeyDown(KeyCode.Space))
        {
            MusteriGeldi();
        }
    }

    public void MusteriGeldi()
    {
        // 1. Varsa eski evrakları temizle
        if (currentID != null) Destroy(currentID);
        if (currentRecete != null) Destroy(currentRecete);
        
        // 2. Müşteriyi görünür yap
        if (customerSprite != null)
            customerSprite.SetActive(true);

        // 3. Konuşmayı başlat
        if (ilkDiyalogDosyasi != null)
        {
            FindObjectOfType<DialogueManager>().StartDialogue(ilkDiyalogDosyasi);
        }
        else
        {
            Debug.LogWarning("İlk diyalog dosyası Inspector'dan atanmamış!");
        }
    }

    // Bu metodu DialogueManager içindeki "EvrakFirlat" trigger'ı çağıracak
    public void EvraklariMasayaKoy()
    {
        currentID = Instantiate(idPrefab, idSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
        currentRecete = Instantiate(recetePrefab, receteSpawnPoint.position, Quaternion.Euler(0, 0, Random.Range(-15f, 15f)));
    }
}