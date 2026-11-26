using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CustomerAnimasyon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Gelis (Yurume) Animasyonu")]
    public float gelisSuresi = 0.9f;          // Kenardan yerine ulasma suresi
    public float baslangicXOfset = -3.5f;     // Soldan gelecekse eksi (-), sagdan gelecekse arti (+) deger
    public int adimSayisi = 4;                // Yururken kac kere yukari-asagi sekme yapacagi
    public float ziplamaYuksekligi = 0.15f;   // Yukari-asagi hareket miktari
    public Color siluetRengi = new Color(0.3f, 0.3f, 0.3f, 1f); // Baslangictaki koyu gri ton

    [Header("Fare Uzerine Gelince (Idle)")]
    public float idleNefesHizi = 4.5f;        // Nefes alma / esneme hizi
    public float idleEsnemeMiktari = 0.04f;   // Boyut degisim orani

    [Header("Ozel Karakter Animasyonu (El Kaldirma vb.)")]
    public float ozelHareketAraligi = 4.0f; // Kac saniyede bir hareketi tekrarlasin
    private float hareketSayaci = 0f;
    private Animator karakterAnimator;

    private Vector3 hedefLocalPos;
    private Vector3 orijinalScale;
    private SpriteRenderer spriteRenderer;
    private Image uiImage;

    private Coroutine aktifGelisCoroutine;
    private bool yuruyorMu = false;
    private bool fareUzerindeMi = false;
    private bool baslangicKaydedildi = false;

    private void Awake()
    {
        BaslangicDegerleriniKaydet();
    }

    private void BaslangicDegerleriniKaydet()
    {
        if (baslangicKaydedildi) return;

        hedefLocalPos = transform.localPosition;
        orijinalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();
        baslangicKaydedildi = true;
        karakterAnimator = GetComponent<Animator>();
    }

    public void GelisAnimasyonunuBaslat(Action varisTamamlandi = null)
    {
        BaslangicDegerleriniKaydet();

        if (aktifGelisCoroutine != null)
            StopCoroutine(aktifGelisCoroutine);

        aktifGelisCoroutine = StartCoroutine(YurumeSureci(varisTamamlandi));
    }

    private IEnumerator YurumeSureci(Action varisTamamlandi)
    {
        yuruyorMu = true;
        transform.localScale = orijinalScale;

        Vector3 baslangicPos = hedefLocalPos + new Vector3(baslangicXOfset, 0f, 0f);
        transform.localPosition = baslangicPos;
        RengiAyarla(siluetRengi);

        float gecenSure = 0f;

        while (gecenSure < gelisSuresi)
        {
            gecenSure += Time.deltaTime;
            float t = Mathf.Clamp01(gecenSure / gelisSuresi);

            // Yatayda yumusak sekilde hedef noktaya ilerle
            float yatayIlerleme = Mathf.SmoothStep(0f, 1f, t);
            float mevcutX = Mathf.Lerp(baslangicPos.x, hedefLocalPos.x, yatayIlerleme);

            // Adim atar gibi yukari-asagi sekme hareketi
            float dikeySekme = Mathf.Abs(Mathf.Sin(t * Mathf.PI * adimSayisi)) * ziplamaYuksekligi;
            float mevcutY = hedefLocalPos.y + dikeySekme;

            transform.localPosition = new Vector3(mevcutX, mevcutY, hedefLocalPos.z);

            // Koyu gri siluetten kendi orijinal rengine (Color.white) gecis
            Color anlikRenk = Color.Lerp(siluetRengi, Color.white, yatayIlerleme);
            RengiAyarla(anlikRenk);

            yield return null;
        }

        // Tam yerine ve kendi rengine sabitle
        transform.localPosition = hedefLocalPos;
        RengiAyarla(Color.white);
        yuruyorMu = false;

        // Musteri yerine ulastiginda konusma balonunu baslat
        varisTamamlandi?.Invoke();
    }

    private void Update()
    {
        if (yuruyorMu) return;

        // Karakterin ozel Animator'u aktifse belirli araliklarla "Hareket" trigger'ini calistir
        if (karakterAnimator != null && karakterAnimator.enabled && karakterAnimator.runtimeAnimatorController != null)
        {
            hareketSayaci += Time.deltaTime;
            if (hareketSayaci >= ozelHareketAraligi)
            {
                hareketSayaci = 0f;
                foreach (AnimatorControllerParameter param in karakterAnimator.parameters)
                {
                    if (param.name == "Hareket" && param.type == AnimatorControllerParameterType.Trigger)
                    {
                        karakterAnimator.SetTrigger("Hareket");
                        break;
                    }
                }
            }
        }

        if (fareUzerindeMi)
        {
            // Fare uzerindeyken hafif nefes alma / esneme (idle) efekti
            float dalga = Mathf.Sin(Time.time * idleNefesHizi) * idleEsnemeMiktari;
            transform.localScale = new Vector3(
                orijinalScale.x * (1f - dalga * 0.5f),
                orijinalScale.y * (1f + dalga),
                orijinalScale.z
            );
        }
        else if (transform.localScale != orijinalScale)
        {
            // Fare cekilince yumusak sekilde normal boyutuna don
            transform.localScale = Vector3.Lerp(transform.localScale, orijinalScale, Time.deltaTime * 10f);
        }
    }

    private void RengiAyarla(Color renk)
    {
        if (spriteRenderer != null) spriteRenderer.color = renk;
        if (uiImage != null) uiImage.color = renk;
    }

    private void OnDisable()
    {
        fareUzerindeMi = false;
        yuruyorMu = false;
        if (baslangicKaydedildi)
        {
            transform.localPosition = hedefLocalPos;
            transform.localScale = orijinalScale;
            RengiAyarla(Color.white);
        }
    }

    // 2D Sprite (Collider2D ile) uzerine fare gelince
    private void OnMouseEnter()
    {
        fareUzerindeMi = true;
    }

    private void OnMouseExit()
    {
        fareUzerindeMi = false;
    }

    // UI Image olarak kullaniliyorsa uzerine fare gelince
    public void OnPointerEnter(PointerEventData eventData)
    {
        fareUzerindeMi = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        fareUzerindeMi = false;
    }
}