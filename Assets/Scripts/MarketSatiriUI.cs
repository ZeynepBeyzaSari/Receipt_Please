using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarketSatiriUI : MonoBehaviour
{
    public Image imgIlac;
    public TextMeshProUGUI txtIlacAdi;
    public TextMeshProUGUI txtMevcutStok;
    public TextMeshProUGUI txtAlisFiyati;
    public Button btnSatinAl;

    private string hedefIlacAdi;
    private ParaVeIlacManager paraManager;
    private GunSonuManager gunSonuManager;

    public void KurulumYap(IlacFiyatBilgisi bilgi, ParaVeIlacManager pManager, GunSonuManager gManager)
    {
        hedefIlacAdi = bilgi.ilacAdi;
        paraManager = pManager;
        gunSonuManager = gManager;

        if (imgIlac != null && bilgi.ilacGorseli != null)
            imgIlac.sprite = bilgi.ilacGorseli;

        if (txtIlacAdi != null)
            txtIlacAdi.text = bilgi.ilacAdi;

        if (txtAlisFiyati != null)
            txtAlisFiyati.text = bilgi.alisFiyati + " TL";

        StokBilgisiniGuncelle();

        if (btnSatinAl != null)
        {
            btnSatinAl.onClick.RemoveAllListeners();
            btnSatinAl.onClick.AddListener(SatinAlTiklandi);
        }
    }

    public void StokBilgisiniGuncelle()
    {
        if (paraManager == null) return;
        int stok = paraManager.RafStoguGetir(hedefIlacAdi);
        if (txtMevcutStok != null)
            txtMevcutStok.text = "Stock: " + stok;
    }

    private void SatinAlTiklandi()
    {
        if (paraManager == null) return;

        if (paraManager.StokSatinAl(hedefIlacAdi, 1))
        {
            StokBilgisiniGuncelle();
            if (gunSonuManager != null)
                gunSonuManager.MarketParasiniGuncelle();
        }
    }
}