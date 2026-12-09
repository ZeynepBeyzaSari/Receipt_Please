/*using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elemanlari")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcTextDisplay;
    
    [Header("Cevap Butonlari")]
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceButtonTexts;

    [Header("Yazi Efekti ve Zamanlama Ayarlari")]
    public float yazmaHizi = 0.04f;
    public float otomatikKapanmaSuresi = 1.5f; // Evrak atildiktan sonra balonun kapanma suresi
    public AudioSource harfSesi;

    [Header("Musteri Konusma Animasyonu")]
    public CustomerAnimasyon customerAnimasyon;
    public bool sadeceYaziAkarkenKonus = false;

    private Coroutine yazmaMekanigi;
    private bool diyalogSonuMusteriyiGonder = false;

    private void Awake()
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();
    }

    public bool DiyalogAcikMi()
    {
        return dialoguePanel != null && dialoguePanel.activeSelf;
    }

    public void StartDialogue(DialogueNode startingNode)
    {
        if (startingNode == null) return;
        diyalogSonuMusteriyiGonder = false;
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode);
    }

    private void DisplayNode(DialogueNode node)
    {
        CancelInvoke("EndDialogue");
        bool evrakAtildi = false;

        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                evrakAtildi = true;
                CustomerManager cm = FindObjectOfType<CustomerManager>();
                if (cm != null) cm.EvraklariMasayaKoy();
            }
            else if (node.actionTrigger == "MusteriyiGonder")
            {
                diyalogSonuMusteriyiGonder = true;
            }
        }

        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(true);

        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        yazmaMekanigi = StartCoroutine(HarfleriYazdir(node, evrakAtildi));
    }

    private IEnumerator HarfleriYazdir(DialogueNode node, bool evrakAtildi)
    {
        npcTextDisplay.text = "";

        foreach (char harf in node.npcText.ToCharArray())
        {
            npcTextDisplay.text += harf;

            if (harfSesi != null && harf != ' ')
            {
                harfSesi.Play();
            }

            yield return new WaitForSeconds(yazmaHizi);
        }

        if (sadeceYaziAkarkenKonus)
        {
            KonusmaAnimasyonunuAyarla(false);
        }

        // Evrak atildiysa veya secenek yoksa buton gosterme, konusma balonunu otomatik kapat
        if (evrakAtildi || node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", otomatikKapanmaSuresi);
        }
        else
        {
            for (int i = 0; i < node.choices.Length; i++)
            {
                if (i >= choiceButtons.Length) break;

                choiceButtons[i].SetActive(true);
                choiceButtonTexts[i].text = node.choices[i].choiceText;

                Button buttonComponent = choiceButtons[i].GetComponent<Button>();
                buttonComponent.onClick.RemoveAllListeners();

                DialogueChoice secilenChoice = node.choices[i];
                buttonComponent.onClick.AddListener(() => OnChoiceSelected(secilenChoice));
            }
        }
    }

    private void OnChoiceSelected(DialogueChoice choice)
    {
        ButonlariGizle();

        if (choice != null && choice.musteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = true;
        }

        if (choice != null && choice.nextNode != null)
        {
            DisplayNode(choice.nextNode);
        }
        else
        {
            EndDialogue();
        }
    }

    private void ButonlariGizle()
    {
        if (choiceButtons == null) return;
        foreach (GameObject btn in choiceButtons)
        {
            if (btn != null) btn.SetActive(false);
        }
    }

    private void KonusmaAnimasyonunuAyarla(bool konusuyor)
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();

        if (customerAnimasyon != null)
            customerAnimasyon.KonusmaDurumunuAyarla(konusuyor);
    }

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        CustomerManager cm = FindObjectOfType<CustomerManager>();

        if (diyalogSonuMusteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = false;
            if (cm != null)
            {
                cm.MusteriyiReddetVeGonder();
            }
        }
        else if (cm != null)
        {
            cm.DiyalogKapandiBildir();
        }
    }
}*/
/*using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elemanlari")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcTextDisplay;
    
    [Header("Cevap Butonlari")]
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceButtonTexts;

    [Header("Yazi Efekti ve Zamanlama Ayarlari")]
    public float yazmaHizi = 0.04f;
    public float otomatikKapanmaSuresi = 1.5f;
    public AudioSource harfSesi;

    [Header("Konusma Balonu Otomatik Boyutlandirma")]
    public bool balonYuksekliginiOtomatikAyarla = true;
    public float minBalonYuksekligi = 110f;     // Kisa cumlelerde balonun inecegi en kucuk yukseklik
    public float maksBalonYuksekligi = 450f;    // Cok uzun metinlerde ekran disina tasmamasi icin sinir
    public float dikeyBoslukPayi = 50f;         // Metnin ust ve alt kenarindaki toplam ic bosluk
    public float secenekVarsaEkYukseklik = 0f;  // Cevap butonlari balonun icindeyse ekstra pay birakir
    public float balonGecisHizi = 15f;          // 0 = Aninda boyutlanir | >0 = Yumusak gecisle buyur/kuculur

    [Header("Musteri Konusma Animasyonu")]
    public CustomerAnimasyon customerAnimasyon;
    public bool sadeceYaziAkarkenKonus = false;

    private Coroutine yazmaMekanigi;
    private bool diyalogSonuMusteriyiGonder = false;
    private float hedefBalonYuksekligi;

    private void Awake()
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();

        if (dialoguePanel != null)
        {
            RectTransform rt = dialoguePanel.GetComponent<RectTransform>();
            if (rt != null) hedefBalonYuksekligi = rt.sizeDelta.y;
        }
    }

    private void Update()
    {
        if (balonYuksekliginiOtomatikAyarla && balonGecisHizi > 0f && dialoguePanel != null && dialoguePanel.activeSelf)
        {
            RectTransform balonRect = dialoguePanel.GetComponent<RectTransform>();
            if (balonRect != null && Mathf.Abs(balonRect.sizeDelta.y - hedefBalonYuksekligi) > 0.5f)
            {
                float yeniY = Mathf.Lerp(balonRect.sizeDelta.y, hedefBalonYuksekligi, Time.deltaTime * balonGecisHizi);
                balonRect.sizeDelta = new Vector2(balonRect.sizeDelta.x, yeniY);
            }
        }
    }

    public bool DiyalogAcikMi()
    {
        return dialoguePanel != null && dialoguePanel.activeSelf;
    }

    public void StartDialogue(DialogueNode startingNode)
    {
        if (startingNode == null) return;
        diyalogSonuMusteriyiGonder = false;
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode, true);
    }

    private void DisplayNode(DialogueNode node, bool ilkAcilisMi = false)
    {
        CancelInvoke("EndDialogue");
        bool evrakAtildi = false;

        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                evrakAtildi = true;
                CustomerManager cm = FindObjectOfType<CustomerManager>();
                if (cm != null) cm.EvraklariMasayaKoy();
            }
            else if (node.actionTrigger == "MusteriyiGonder")
            {
                diyalogSonuMusteriyiGonder = true;
            }
        }

        ButonlariGizle();
        BalonYuksekliginiHesapla(node, evrakAtildi, ilkAcilisMi);
        KonusmaAnimasyonunuAyarla(true);

        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        yazmaMekanigi = StartCoroutine(HarfleriYazdir(node, evrakAtildi));
    }

    private void BalonYuksekliginiHesapla(DialogueNode node, bool evrakAtildi, bool anindaUygula)
    {
        if (!balonYuksekliginiOtomatikAyarla || dialoguePanel == null || npcTextDisplay == null)
            return;

        Canvas.ForceUpdateCanvases();

        RectTransform balonRect = dialoguePanel.GetComponent<RectTransform>();
        RectTransform metinRect = npcTextDisplay.rectTransform;
        if (balonRect == null) return;

        float metinGenisligi = metinRect.rect.width;
        if (metinGenisligi <= 10f)
        {
            metinGenisligi = Mathf.Max(100f, balonRect.rect.width - 40f);
        }

        string olculecekMetin = string.IsNullOrEmpty(node.npcText) ? " " : node.npcText;
        Vector2 tercihEdilenBoyut = npcTextDisplay.GetPreferredValues(olculecekMetin, metinGenisligi, 0f);
        float gerekliYukseklik = tercihEdilenBoyut.y + dikeyBoslukPayi;

        bool secenekVar = !evrakAtildi && node.choices != null && node.choices.Length > 0;
        if (secenekVar)
        {
            gerekliYukseklik += secenekVarsaEkYukseklik;
        }

        hedefBalonYuksekligi = Mathf.Clamp(gerekliYukseklik, minBalonYuksekligi, maksBalonYuksekligi);

        // Eger metin kutusu ust-alt esnemeli (stretch) degilse kendi yuksekligini de guncelle
        if (Mathf.Approximately(metinRect.anchorMin.y, metinRect.anchorMax.y))
        {
            metinRect.sizeDelta = new Vector2(metinRect.sizeDelta.x, tercihEdilenBoyut.y + 10f);
        }

        if (anindaUygula || balonGecisHizi <= 0f)
        {
            balonRect.sizeDelta = new Vector2(balonRect.sizeDelta.x, hedefBalonYuksekligi);
        }
    }

    private IEnumerator HarfleriYazdir(DialogueNode node, bool evrakAtildi)
    {
        npcTextDisplay.text = "";

        foreach (char harf in node.npcText.ToCharArray())
        {
            npcTextDisplay.text += harf;

            if (harfSesi != null && harf != ' ')
            {
                harfSesi.Play();
            }

            yield return new WaitForSeconds(yazmaHizi);
        }

        if (sadeceYaziAkarkenKonus)
        {
            KonusmaAnimasyonunuAyarla(false);
        }

        if (evrakAtildi || node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", otomatikKapanmaSuresi);
        }
        else
        {
            for (int i = 0; i < node.choices.Length; i++)
            {
                if (i >= choiceButtons.Length) break;

                choiceButtons[i].SetActive(true);
                choiceButtonTexts[i].text = node.choices[i].choiceText;

                Button buttonComponent = choiceButtons[i].GetComponent<Button>();
                buttonComponent.onClick.RemoveAllListeners();

                DialogueChoice secilenChoice = node.choices[i];
                buttonComponent.onClick.AddListener(() => OnChoiceSelected(secilenChoice));
            }
        }
    }

    private void OnChoiceSelected(DialogueChoice choice)
    {
        ButonlariGizle();

        if (choice != null && choice.musteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = true;
        }

        if (choice != null && choice.nextNode != null)
        {
            DisplayNode(choice.nextNode, false);
        }
        else
        {
            EndDialogue();
        }
    }

    private void ButonlariGizle()
    {
        if (choiceButtons == null) return;
        foreach (GameObject btn in choiceButtons)
        {
            if (btn != null) btn.SetActive(false);
        }
    }

    private void KonusmaAnimasyonunuAyarla(bool konusuyor)
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();

        if (customerAnimasyon != null)
            customerAnimasyon.KonusmaDurumunuAyarla(konusuyor);
    }

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        CustomerManager cm = FindObjectOfType<CustomerManager>();

        if (diyalogSonuMusteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = false;
            if (cm != null)
            {
                cm.MusteriyiReddetVeGonder();
            }
        }
        else if (cm != null)
        {
            cm.DiyalogKapandiBildir();
        }
    }
}*/
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elemanlari")]
    public GameObject dialoguePanel;        // Buraya DialogueLayout suruklenecek
    public TextMeshProUGUI npcTextDisplay;  // Buraya NPCText suruklenecek
    
    [Header("Cevap Butonlari")]
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceButtonTexts;

    [Header("Yazi Efekti ve Zamanlama Ayarlari")]
    public float yazmaHizi = 0.04f;
    public float otomatikKapanmaSuresi = 1.5f;
    public AudioSource harfSesi;

    [Header("Musteri Konusma Animasyonu")]
    public CustomerAnimasyon customerAnimasyon;
    public bool sadeceYaziAkarkenKonus = false;

    private Coroutine yazmaMekanigi;
    private bool diyalogSonuMusteriyiGonder = false;

    private void Awake()
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();
    }

    public bool DiyalogAcikMi()
    {
        return dialoguePanel != null && dialoguePanel.activeSelf;
    }

    public void StartDialogue(DialogueNode startingNode)
    {
        if (startingNode == null) return;
        diyalogSonuMusteriyiGonder = false;
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode);
    }

    private void DisplayNode(DialogueNode node)
    {
        CancelInvoke("EndDialogue");
        bool evrakAtildi = false;

        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                evrakAtildi = true;
                CustomerManager cm = FindObjectOfType<CustomerManager>();
                if (cm != null) cm.EvraklariMasayaKoy();
            }
            else if (node.actionTrigger == "MusteriyiGonder")
            {
                diyalogSonuMusteriyiGonder = true;
            }
        }

        ButonlariGizle();

        // Metni sifirla ve balon yuksekligini aninda minimum boyuta kucult
        if (npcTextDisplay != null) npcTextDisplay.text = "";
        BalonBoyutunuYenile();

        KonusmaAnimasyonunuAyarla(true);

        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        yazmaMekanigi = StartCoroutine(HarfleriYazdir(node, evrakAtildi));
    }

    private void BalonBoyutunuYenile()
    {
        if (dialoguePanel == null) return;
        RectTransform balonRect = dialoguePanel.GetComponent<RectTransform>();
        if (balonRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(balonRect);
        }
    }

    private IEnumerator HarfleriYazdir(DialogueNode node, bool evrakAtildi)
    {
        npcTextDisplay.text = "";

        foreach (char harf in node.npcText.ToCharArray())
        {
            npcTextDisplay.text += harf;

            if (harfSesi != null && harf != ' ')
            {
                harfSesi.Play();
            }

            yield return new WaitForSeconds(yazmaHizi);
        }

        if (sadeceYaziAkarkenKonus)
        {
            KonusmaAnimasyonunuAyarla(false);
        }

        if (evrakAtildi || node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", otomatikKapanmaSuresi);
        }
        else
        {
            for (int i = 0; i < node.choices.Length; i++)
            {
                if (i >= choiceButtons.Length) break;

                choiceButtons[i].SetActive(true);
                choiceButtonTexts[i].text = node.choices[i].choiceText;

                Button buttonComponent = choiceButtons[i].GetComponent<Button>();
                buttonComponent.onClick.RemoveAllListeners();

                DialogueChoice secilenChoice = node.choices[i];
                buttonComponent.onClick.AddListener(() => OnChoiceSelected(secilenChoice));
            }
        }
    }

    private void OnChoiceSelected(DialogueChoice choice)
    {
        ButonlariGizle();

        if (choice != null && choice.musteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = true;
        }

        if (choice != null && choice.nextNode != null)
        {
            DisplayNode(choice.nextNode);
        }
        else
        {
            EndDialogue();
        }
    }

    private void ButonlariGizle()
    {
        if (choiceButtons == null) return;
        foreach (GameObject btn in choiceButtons)
        {
            if (btn != null) btn.SetActive(false);
        }
    }

    private void KonusmaAnimasyonunuAyarla(bool konusuyor)
    {
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();

        if (customerAnimasyon != null)
            customerAnimasyon.KonusmaDurumunuAyarla(konusuyor);
    }

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        CustomerManager cm = FindObjectOfType<CustomerManager>();

        if (diyalogSonuMusteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = false;
            if (cm != null)
            {
                cm.MusteriyiReddetVeGonder();
            }
        }
        else if (cm != null)
        {
            cm.DiyalogKapandiBildir();
        }
    }
}