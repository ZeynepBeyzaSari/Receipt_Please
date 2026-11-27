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

    [Header("Yazi Efekti Ayarlari")]
    public float yazmaHizi = 0.04f;
    public AudioSource harfSesi;

    [Header("Musteri Konusma Animasyonu")]
    public CustomerAnimasyon customerAnimasyon;
    public bool sadeceYaziAkarkenKonus = false; // Kapali = Balon acik kaldigi surece oynar | Acik = Sadece harfler akarken oynar

    private Coroutine yazmaMekanigi;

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
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode);
    }

    private void DisplayNode(DialogueNode node)
    {
        CancelInvoke("EndDialogue");

        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                CustomerManager cm = FindObjectOfType<CustomerManager>();
                if (cm != null) cm.EvraklariMasayaKoy();
            }
        }

        ButonlariGizle();
        KonusmaAnimasyonunuAyarla(true);

        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        yazmaMekanigi = StartCoroutine(HarfleriYazdir(node));
    }

    private IEnumerator HarfleriYazdir(DialogueNode node)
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

        // Eger sadece harfler akarken konusmasi secildiyse yazi bitince durdur
        if (sadeceYaziAkarkenKonus)
        {
            KonusmaAnimasyonunuAyarla(false);
        }

        if (node.choices == null || node.choices.Length == 0)
        {
            Invoke("EndDialogue", 2.0f);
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
                
                DialogueNode nextNode = node.choices[i].nextNode;
                buttonComponent.onClick.AddListener(() => OnChoiceSelected(nextNode));
            }
        }
    }

    private void OnChoiceSelected(DialogueNode nextNode)
    {
        ButonlariGizle();

        if (nextNode != null) DisplayNode(nextNode);
        else EndDialogue();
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
    }
}*/
using UnityEngine;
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

        if (diyalogSonuMusteriyiGonder)
        {
            diyalogSonuMusteriyiGonder = false;
            CustomerManager cm = FindObjectOfType<CustomerManager>();
            if (cm != null)
            {
                cm.MusteriyiReddetVeGonder();
            }
        }
    }
}