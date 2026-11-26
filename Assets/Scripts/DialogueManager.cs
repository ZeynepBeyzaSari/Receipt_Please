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

    private Coroutine yazmaMekanigi;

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
        // Tiklandigi an butonlari gizle ki ekranda asili kalmasinlar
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

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        ButonlariGizle();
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
}