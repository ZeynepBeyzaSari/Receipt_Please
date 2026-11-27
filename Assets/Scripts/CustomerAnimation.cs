/*using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CustomerAnimasyon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Gelis (Yurume) Animasyonu")]
    public float gelisSuresi = 0.9f;
    public float baslangicXOfset = -3.5f;
    public int adimSayisi = 4;
    public float ziplamaYuksekligi = 0.15f;
    public Color siluetRengi = new Color(0.3f, 0.3f, 0.3f, 1f);

    [Header("Fare Uzerine Gelince (Idle)")]
    public float idleNefesHizi = 4.5f;
    public float idleEsnemeMiktari = 0.04f;

    [Header("Ozel Karakter Animasyonlari (Coklu Hareket)")]
    public float ozelHareketAraligi = 3.0f; // Kac saniyede bir rastgele hareket tetiklensin

    private Vector3 hedefLocalPos;
    private Vector3 orijinalScale;
    private SpriteRenderer spriteRenderer;
    private Image uiImage;
    private Animator karakterAnimator;

    private Coroutine aktifGelisCoroutine;
    private bool yuruyorMu = false;
    private bool fareUzerindeMi = false;
    private bool konusuyorMu = false;
    private bool baslangicKaydedildi = false;
    private float hareketSayaci = 0f;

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
        karakterAnimator = GetComponent<Animator>();
        baslangicKaydedildi = true;
    }

    public void GelisAnimasyonunuBaslat(Action varisTamamlandi = null)
    {
        BaslangicDegerleriniKaydet();
        hareketSayaci = 0f;
        KonusmaDurumunuAyarla(false);

        if (aktifGelisCoroutine != null)
            StopCoroutine(aktifGelisCoroutine);

        aktifGelisCoroutine = StartCoroutine(YurumeSureci(varisTamamlandi));
    }

    public void KonusmaDurumunuAyarla(bool durum)
    {
        BaslangicDegerleriniKaydet();
        konusuyorMu = durum;

        if (karakterAnimator != null && karakterAnimator.enabled && karakterAnimator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in karakterAnimator.parameters)
            {
                if (param.name == "Konusuyor" && param.type == AnimatorControllerParameterType.Bool)
                {
                    karakterAnimator.SetBool("Konusuyor", durum);
                }
                else if (durum && param.type == AnimatorControllerParameterType.Trigger)
                {
                    // Konusma baslarken bekleyen jest tetikleyicilerini temizle
                    karakterAnimator.ResetTrigger(param.name);
                }
            }
        }
    }

    private void RastgeleOzelHareketTetikle()
    {
        if (karakterAnimator == null || !karakterAnimator.enabled || karakterAnimator.runtimeAnimatorController == null)
            return;

        // Animator icindeki tum Trigger parametrelerini (Hareket1, Hareket2, vb.) topla
        List<string> mevcutTriggerlar = new List<string>();
        foreach (AnimatorControllerParameter param in karakterAnimator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger)
            {
                mevcutTriggerlar.Add(param.name);
            }
        }

        if (mevcutTriggerlar.Count > 0)
        {
            int rastgeleIndex = UnityEngine.Random.Range(0, mevcutTriggerlar.Count);
            karakterAnimator.SetTrigger(mevcutTriggerlar[rastgeleIndex]);
        }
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

            float yatayIlerleme = Mathf.SmoothStep(0f, 1f, t);
            float mevcutX = Mathf.Lerp(baslangicPos.x, hedefLocalPos.x, yatayIlerleme);

            float dikeySekme = Mathf.Abs(Mathf.Sin(t * Mathf.PI * adimSayisi)) * ziplamaYuksekligi;
            float mevcutY = hedefLocalPos.y + dikeySekme;

            transform.localPosition = new Vector3(mevcutX, mevcutY, hedefLocalPos.z);

            Color anlikRenk = Color.Lerp(siluetRengi, Color.white, yatayIlerleme);
            RengiAyarla(anlikRenk);

            yield return null;
        }

        transform.localPosition = hedefLocalPos;
        RengiAyarla(Color.white);
        yuruyorMu = false;

        varisTamamlandi?.Invoke();
    }

    private void Update()
    {
        if (yuruyorMu) return;

        // Musteri konusmuyorken belirlenen araliklarla rastgele bir ozel hareket oynat
        if (!konusuyorMu && karakterAnimator != null && karakterAnimator.enabled && karakterAnimator.runtimeAnimatorController != null)
        {
            hareketSayaci += Time.deltaTime;
            if (hareketSayaci >= ozelHareketAraligi)
            {
                hareketSayaci = 0f;
                RastgeleOzelHareketTetikle();
            }
        }

        // Fare uzerindeyken nefes alma (idle) efekti
        if (fareUzerindeMi)
        {
            float dalga = Mathf.Sin(Time.time * idleNefesHizi) * idleEsnemeMiktari;
            transform.localScale = new Vector3(
                orijinalScale.x * (1f - dalga * 0.5f),
                orijinalScale.y * (1f + dalga),
                orijinalScale.z
            );
        }
        else if (transform.localScale != orijinalScale)
        {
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
        konusuyorMu = false;
        hareketSayaci = 0f;
        if (baslangicKaydedildi)
        {
            transform.localPosition = hedefLocalPos;
            transform.localScale = orijinalScale;
            RengiAyarla(Color.white);
        }
    }

    private void OnMouseEnter() { fareUzerindeMi = true; }
    private void OnMouseExit() { fareUzerindeMi = false; }
    public void OnPointerEnter(PointerEventData eventData) { fareUzerindeMi = true; }
    public void OnPointerExit(PointerEventData eventData) { fareUzerindeMi = false; }
}*/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CustomerAnimasyon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Gelis ve Gidis (Yurume) Animasyonu")]
    public float gelisSuresi = 0.9f;
    public float gidisSuresi = 0.9f;
    public float baslangicXOfset = -3.5f;
    public int adimSayisi = 4;
    public float ziplamaYuksekligi = 0.15f;
    public Color siluetRengi = new Color(0.3f, 0.3f, 0.3f, 1f);

    [Header("Fare Uzerine Gelince (Idle)")]
    public float idleNefesHizi = 4.5f;
    public float idleEsnemeMiktari = 0.04f;

    [Header("Ozel Karakter Animasyonlari (Coklu Hareket)")]
    public float ozelHareketAraligi = 3.0f;

    private Vector3 hedefLocalPos;
    private Vector3 orijinalScale;
    private SpriteRenderer spriteRenderer;
    private Image uiImage;
    private Animator karakterAnimator;

    private Coroutine aktifHareketCoroutine;
    private bool yuruyorMu = false;
    private bool fareUzerindeMi = false;
    private bool konusuyorMu = false;
    private bool baslangicKaydedildi = false;
    private float hareketSayaci = 0f;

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
        karakterAnimator = GetComponent<Animator>();
        baslangicKaydedildi = true;
    }

    public void GelisAnimasyonunuBaslat(Action varisTamamlandi = null)
    {
        BaslangicDegerleriniKaydet();
        hareketSayaci = 0f;
        KonusmaDurumunuAyarla(false);

        if (aktifHareketCoroutine != null)
            StopCoroutine(aktifHareketCoroutine);

        aktifHareketCoroutine = StartCoroutine(YurumeSureci(varisTamamlandi));
    }

    public void GidisAnimasyonunuBaslat(Action gidisTamamlandi = null)
    {
        BaslangicDegerleriniKaydet();
        hareketSayaci = 0f;
        fareUzerindeMi = false;
        KonusmaDurumunuAyarla(false);

        if (aktifHareketCoroutine != null)
            StopCoroutine(aktifHareketCoroutine);

        aktifHareketCoroutine = StartCoroutine(GidisSureci(gidisTamamlandi));
    }

    public void KonusmaDurumunuAyarla(bool durum)
    {
        BaslangicDegerleriniKaydet();
        konusuyorMu = durum;

        if (karakterAnimator != null && karakterAnimator.enabled && karakterAnimator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in karakterAnimator.parameters)
            {
                if (param.name == "Konusuyor" && param.type == AnimatorControllerParameterType.Bool)
                {
                    karakterAnimator.SetBool("Konusuyor", durum);
                }
                else if (durum && param.type == AnimatorControllerParameterType.Trigger)
                {
                    karakterAnimator.ResetTrigger(param.name);
                }
            }
        }
    }

    private void RastgeleOzelHareketTetikle()
    {
        if (karakterAnimator == null || !karakterAnimator.enabled || karakterAnimator.runtimeAnimatorController == null)
            return;

        List<string> mevcutTriggerlar = new List<string>();
        foreach (AnimatorControllerParameter param in karakterAnimator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger)
            {
                mevcutTriggerlar.Add(param.name);
            }
        }

        if (mevcutTriggerlar.Count > 0)
        {
            int rastgeleIndex = UnityEngine.Random.Range(0, mevcutTriggerlar.Count);
            karakterAnimator.SetTrigger(mevcutTriggerlar[rastgeleIndex]);
        }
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

            float yatayIlerleme = Mathf.SmoothStep(0f, 1f, t);
            float mevcutX = Mathf.Lerp(baslangicPos.x, hedefLocalPos.x, yatayIlerleme);

            float dikeySekme = Mathf.Abs(Mathf.Sin(t * Mathf.PI * adimSayisi)) * ziplamaYuksekligi;
            float mevcutY = hedefLocalPos.y + dikeySekme;

            transform.localPosition = new Vector3(mevcutX, mevcutY, hedefLocalPos.z);

            Color anlikRenk = Color.Lerp(siluetRengi, Color.white, yatayIlerleme);
            RengiAyarla(anlikRenk);

            yield return null;
        }

        transform.localPosition = hedefLocalPos;
        RengiAyarla(Color.white);
        yuruyorMu = false;

        varisTamamlandi?.Invoke();
    }

    private IEnumerator GidisSureci(Action gidisTamamlandi)
    {
        yuruyorMu = true;
        transform.localScale = orijinalScale;

        Vector3 baslangicPos = hedefLocalPos;
        Vector3 bitisPos = hedefLocalPos + new Vector3(baslangicXOfset, 0f, 0f);
        RengiAyarla(Color.white);

        float gecenSure = 0f;

        while (gecenSure < gidisSuresi)
        {
            gecenSure += Time.deltaTime;
            float t = Mathf.Clamp01(gecenSure / gidisSuresi);

            float yatayIlerleme = Mathf.SmoothStep(0f, 1f, t);
            float mevcutX = Mathf.Lerp(baslangicPos.x, bitisPos.x, yatayIlerleme);

            float dikeySekme = Mathf.Abs(Mathf.Sin(t * Mathf.PI * adimSayisi)) * ziplamaYuksekligi;
            float mevcutY = hedefLocalPos.y + dikeySekme;

            transform.localPosition = new Vector3(mevcutX, mevcutY, hedefLocalPos.z);

            Color anlikRenk = Color.Lerp(Color.white, siluetRengi, yatayIlerleme);
            RengiAyarla(anlikRenk);

            yield return null;
        }

        transform.localPosition = bitisPos;
        RengiAyarla(siluetRengi);
        yuruyorMu = false;

        gidisTamamlandi?.Invoke();
    }

    private void Update()
    {
        if (yuruyorMu) return;

        if (!konusuyorMu && karakterAnimator != null && karakterAnimator.enabled && karakterAnimator.runtimeAnimatorController != null)
        {
            hareketSayaci += Time.deltaTime;
            if (hareketSayaci >= ozelHareketAraligi)
            {
                hareketSayaci = 0f;
                RastgeleOzelHareketTetikle();
            }
        }

        if (fareUzerindeMi)
        {
            float dalga = Mathf.Sin(Time.time * idleNefesHizi) * idleEsnemeMiktari;
            transform.localScale = new Vector3(
                orijinalScale.x * (1f - dalga * 0.5f),
                orijinalScale.y * (1f + dalga),
                orijinalScale.z
            );
        }
        else if (transform.localScale != orijinalScale)
        {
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
        konusuyorMu = false;
        hareketSayaci = 0f;
        if (baslangicKaydedildi)
        {
            transform.localPosition = hedefLocalPos;
            transform.localScale = orijinalScale;
            RengiAyarla(Color.white);
        }
    }

    private void OnMouseEnter() { fareUzerindeMi = true; }
    private void OnMouseExit() { fareUzerindeMi = false; }
    public void OnPointerEnter(PointerEventData eventData) { fareUzerindeMi = true; }
    public void OnPointerExit(PointerEventData eventData) { fareUzerindeMi = false; }
}