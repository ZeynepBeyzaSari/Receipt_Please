using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class IlacFiyatBilgisi
{
    public string ilacAdi;      // RafIlaci ve Recete listesiyle birebir ayni isim (Orn: "Parol")
    public int satisFiyati = 25; // Dogru satista kazanilacak tutar
    public int alisFiyati = 15;  // Gun sonu stok alimi icin hazir alan
}

public class ParaVeIlacManager : MonoBehaviour
{
    [Header("Para ve Ceza Ayarlari")]
    public int mevcutPara = 100;
    public int yanlisSatisCezasi = 30;

    [Header("Ekran Para Gostergeleri")]
    public TextMeshProUGUI txtMevcutPara;
    public TextMeshProUGUI txtParaDegisimBildirimi; // "+45$" veya "-30$ Ceza" yazacak alan

    [Header("Tum Ilaclarin Fiyat Listesi")]
    public List<IlacFiyatBilgisi> ilacFiyatListesi = new List<IlacFiyatBilgisi>();

    private Coroutine bildirimCoroutine;

    private void Start()
    {
        ParaArayuzunuGuncelle();
        if (txtParaDegisimBildirimi != null)
            txtParaDegisimBildirimi.gameObject.SetActive(false);
    }

    public int IlacSatisFiyatiGetir(string ilacAdi)
    {
        if (string.IsNullOrEmpty(ilacAdi)) return 0;

        IlacFiyatBilgisi kayit = ilacFiyatListesi.Find(x =>
            x.ilacAdi.Trim().Equals(ilacAdi.Trim(), System.StringComparison.OrdinalIgnoreCase)
        );

        return kayit != null ? kayit.satisFiyati : 0;
    }

    public void ParaKazan(int miktar)
    {
        mevcutPara += miktar;
        ParaArayuzunuGuncelle();
        BildirimGoster("+" + miktar + " TL", new Color(0.1f, 0.75f, 0.2f));
    }

    public void CezaUygula()
    {
        mevcutPara -= yanlisSatisCezasi;
        ParaArayuzunuGuncelle();
        BildirimGoster("-" + yanlisSatisCezasi + " TL (Yanlis Satis Cezasi!)", Color.red);
    }

    private void ParaArayuzunuGuncelle()
    {
        if (txtMevcutPara != null)
            txtMevcutPara.text = mevcutPara + " TL";
    }

    private void BildirimGoster(string mesaj, Color renk)
    {
        if (txtParaDegisimBildirimi == null) return;

        if (bildirimCoroutine != null) StopCoroutine(bildirimCoroutine);
        bildirimCoroutine = StartCoroutine(BildirimAnimasyonu(mesaj, renk));
    }

    private IEnumerator BildirimAnimasyonu(string mesaj, Color renk)
    {
        txtParaDegisimBildirimi.gameObject.SetActive(true);
        txtParaDegisimBildirimi.text = mesaj;
        txtParaDegisimBildirimi.color = renk;

        yield return new WaitForSeconds(2.5f);

        txtParaDegisimBildirimi.gameObject.SetActive(false);
    }
}