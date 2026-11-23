/*using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [Header("Dilimlenmis Imlec Sprite'i")]
    public Sprite imlecSprite;

    private void Start()
    {
        if (imlecSprite == null) return;

        Rect r = imlecSprite.textureRect;
        Texture2D imlecTex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
        imlecTex.filterMode = FilterMode.Point;

        Color[] pikseller = imlecSprite.texture.GetPixels(
            (int)r.x,
            (int)r.y,
            (int)r.width,
            (int)r.height
        );

        imlecTex.SetPixels(pikseller);
        imlecTex.Apply();

        // Vector2.zero imlecin tam sol ust ucunu tiklama noktasi yapar
        Cursor.SetCursor(imlecTex, Vector2.zero, CursorMode.Auto);
    }
}*/
using UnityEngine;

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
}
