/*using UnityEngine;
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
    private DialogueNode siradakiOtomatikNode;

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
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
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

        // --- EKLENEN KISIM: {isim} yerine oyuncunun adini koyar ---
        string hamMetin = string.IsNullOrEmpty(node.npcText) ? "" : node.npcText;
        string hazirMetin = hamMetin.Replace("{isim}", SozlesmeManager.OyuncuAdiniGetir());
        // ----------------------------------------------------------

        foreach (char harf in hazirMetin.ToCharArray())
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

        // Oncelik 1: Butonsuz otomatik devam node'u varsa ona gec
        if (node.autoNextNode != null)
        {
            siradakiOtomatikNode = node.autoNextNode;
            Invoke("OtomatikDevamEt", otomatikKapanmaSuresi);
        }
        // Oncelik 2: Evrak atildiysa veya secenek yoksa kapat
        else if (evrakAtildi || node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", otomatikKapanmaSuresi);
        }
        // Oncelik 3: Secenek butonlarini goster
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

    private void OtomatikDevamEt()
    {
        if (siradakiOtomatikNode != null)
        {
            DisplayNode(siradakiOtomatikNode);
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
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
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
    private DialogueNode siradakiOtomatikNode;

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
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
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

        string hamMetin = string.IsNullOrEmpty(node.npcText) ? "" : node.npcText;
        string hazirMetin = hamMetin.Replace("{isim}", SozlesmeManager.OyuncuAdiniGetir());

        foreach (char harf in hazirMetin.ToCharArray())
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

        // Oncelik 1: Butonsuz otomatik devam node'u varsa ona gec
        if (node.autoNextNode != null)
        {
            siradakiOtomatikNode = node.autoNextNode;
            Invoke("OtomatikDevamEt", otomatikKapanmaSuresi);
        }
        // Oncelik 2: Evrak atildiysa veya secenek yoksa kapat
        else if (evrakAtildi || node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", otomatikKapanmaSuresi);
        }
        // Oncelik 3: Secenek butonlarini goster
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

    // Tutorial boyunca balonun otomatik kapanmadan acik kalmasini saglar
    public void TutorialMesajiGoster(string metin, string devamButonMetni, System.Action butonaBasinca)
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
        diyalogSonuMusteriyiGonder = false;

        ButonlariGizle();
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (npcTextDisplay != null) npcTextDisplay.text = "";
        BalonBoyutunuYenile();
        KonusmaAnimasyonunuAyarla(true);

        yazmaMekanigi = StartCoroutine(TutorialHarfYazdir(metin, devamButonMetni, butonaBasinca));
    }

    private IEnumerator TutorialHarfYazdir(string metin, string devamButonMetni, System.Action butonaBasinca)
    {
        if (npcTextDisplay != null) npcTextDisplay.text = "";

        string hamMetin = string.IsNullOrEmpty(metin) ? "" : metin;
        string hazirMetin = hamMetin.Replace("{isim}", SozlesmeManager.OyuncuAdiniGetir());

        foreach (char harf in hazirMetin.ToCharArray())
        {
            if (npcTextDisplay != null) npcTextDisplay.text += harf;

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

        if (!string.IsNullOrEmpty(devamButonMetni) && butonaBasinca != null &&
            choiceButtons != null && choiceButtons.Length > 0 && choiceButtons[0] != null)
        {
            choiceButtons[0].SetActive(true);
            if (choiceButtonTexts != null && choiceButtonTexts.Length > 0 && choiceButtonTexts[0] != null)
            {
                choiceButtonTexts[0].text = devamButonMetni;
            }

            Button btn = choiceButtons[0].GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                ButonlariGizle();
                butonaBasinca.Invoke();
            });
        }
    }

    public void TutorialMesajiniKapat()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    private void OtomatikDevamEt()
    {
        if (siradakiOtomatikNode != null)
        {
            DisplayNode(siradakiOtomatikNode);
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
        if (TutorialManager.Instance != null) TutorialManager.Instance.Konusma(konusuyor);
        if (customerAnimasyon == null)
            customerAnimasyon = FindObjectOfType<CustomerAnimasyon>();

        if (customerAnimasyon != null)
            customerAnimasyon.KonusmaDurumunuAyarla(konusuyor);
    }

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        CancelInvoke("OtomatikDevamEt");
        siradakiOtomatikNode = null;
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
