using UnityEngine;
using UnityEngine.UI;

public class TutorialParlamaEfekti : MonoBehaviour
{
    public Color parlamaRengi = new Color(1f, 0.9f, 0.15f, 1f);
    public float parlamaHizi = 3.5f;

    private Graphic uiImage;
    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk = Color.white;
    private bool bilesenBulundu = false;
    private bool parlamaAktif = false;

    private void BileseniHazirla()
    {
        if (bilesenBulundu) return;

        uiImage = GetComponent<Graphic>();
        if (uiImage == null) spriteRenderer = GetComponent<SpriteRenderer>();

        if (uiImage == null && spriteRenderer == null)
        {
            uiImage = GetComponentInChildren<Image>(true);
            if (uiImage == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        }

        if (uiImage != null) orijinalRenk = uiImage.color;
        else if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;

        bilesenBulundu = true;
    }

    public void ParlamayiBaslat(Color hedefRenk, float hiz)
    {
        BileseniHazirla();
        parlamaRengi = hedefRenk;
        parlamaHizi = hiz;
        parlamaAktif = true;
    }

    public void ParlamayiDurdur()
    {
        parlamaAktif = false;
        if (!bilesenBulundu) return;

        // Secili durumdaki bir raf ilacinin kendi secim rengini ezme
        RafIlaci raf = GetComponent<RafIlaci>();
        if (raf != null && raf.SeciliMi()) return;

        if (uiImage != null) uiImage.color = orijinalRenk;
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }

    private void Update()
    {
        if (!parlamaAktif) return;

        float t = Mathf.PingPong(Time.unscaledTime * parlamaHizi, 1f);
        Color anlikRenk = Color.Lerp(orijinalRenk, parlamaRengi, t);

        if (uiImage != null) uiImage.color = anlikRenk;
        if (spriteRenderer != null) spriteRenderer.color = anlikRenk;
    }

    private void OnDisable()
    {
        ParlamayiDurdur();
    }
}