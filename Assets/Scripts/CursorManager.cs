/*using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    [Header("Imlec Gorselleri")]
    public Sprite pcMouseSprite;     // PC icinde gorunecek ok imleci
    public Sprite elImleciSprite;    // PC disinda gorunecek el imleci

    [Header("Tiklama Noktasi Ayari (Opsiyonel)")]
    public Vector2 pcTiklamaNoktasi = Vector2.zero;
    public Vector2 elTiklamaNoktasi = Vector2.zero;

    private Texture2D pcTex;
    private Texture2D elTex;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        pcTex = SpriteToTexture(pcMouseSprite);
        elTex = SpriteToTexture(elImleciSprite);

        // Oyun basladiginda disarida oldugumuz icin el imleciyle basla
        ElImlecineGec();
    }

    public void PcImlecineGec()
    {
        if (pcTex != null)
            Cursor.SetCursor(pcTex, pcTiklamaNoktasi, CursorMode.Auto);
    }

    public void ElImlecineGec()
    {
        if (elTex != null)
            Cursor.SetCursor(elTex, elTiklamaNoktasi, CursorMode.Auto);
    }

    private Texture2D SpriteToTexture(Sprite sprite)
    {
        if (sprite == null) return null;

        Rect r = sprite.textureRect;
        Texture2D tex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color[] pikseller = sprite.texture.GetPixels(
            (int)r.x,
            (int)r.y,
            (int)r.width,
            (int)r.height
        );

        tex.SetPixels(pikseller);
        tex.Apply();
        return tex;
    }
}*/
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    [Header("Imlec Gorselleri")]
    public Sprite pcMouseSprite;     // PC icinde gorunecek ok imleci
    public Sprite elImleciSprite;    // PC disinda gorunecek el imleci

    [Header("Imlec Boyut Olcegi (0.1 = Kucuk, 1 = Orijinal)")]
    [Range(0.1f, 3f)] public float pcMouseBoyutu = 0.5f;
    [Range(0.1f, 3f)] public float elImleciBoyutu = 0.5f;

    [Header("Tiklama Noktasi Ayari (Ham Piksel)")]
    public Vector2 pcTiklamaNoktasi = Vector2.zero;
    public Vector2 elTiklamaNoktasi = Vector2.zero;

    private Texture2D pcTex;
    private Texture2D elTex;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        pcTex = SpriteToTexture(pcMouseSprite, pcMouseBoyutu);
        elTex = SpriteToTexture(elImleciSprite, elImleciBoyutu);

        ElImlecineGec();
    }

    public void PcImlecineGec()
    {
        if (pcTex != null)
            Cursor.SetCursor(pcTex, pcTiklamaNoktasi * pcMouseBoyutu, CursorMode.ForceSoftware);
    }

    public void ElImlecineGec()
    {
        if (elTex != null)
            Cursor.SetCursor(elTex, elTiklamaNoktasi * elImleciBoyutu, CursorMode.ForceSoftware);
    }

    private Texture2D SpriteToTexture(Sprite sprite, float olcek)
    {
        if (sprite == null) return null;

        olcek = Mathf.Max(0.05f, olcek);
        Rect r = sprite.textureRect;
        int w = (int)r.width;
        int h = (int)r.height;

        Color[] pikseller = sprite.texture.GetPixels((int)r.x, (int)r.y, w, h);

        int yeniW = Mathf.Max(1, Mathf.RoundToInt(w * olcek));
        int yeniH = Mathf.Max(1, Mathf.RoundToInt(h * olcek));

        Texture2D tex = new Texture2D(yeniW, yeniH, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color[] olcekliPikseller = new Color[yeniW * yeniH];

        for (int y = 0; y < yeniH; y++)
        {
            int kaynakY = Mathf.Clamp(Mathf.FloorToInt(y / olcek), 0, h - 1);
            for (int x = 0; x < yeniW; x++)
            {
                int kaynakX = Mathf.Clamp(Mathf.FloorToInt(x / olcek), 0, w - 1);
                olcekliPikseller[y * yeniW + x] = pikseller[kaynakY * w + kaynakX];
            }
        }

        tex.SetPixels(olcekliPikseller);
        tex.Apply();
        return tex;
    }
}
