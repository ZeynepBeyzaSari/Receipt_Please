/*using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcTextDisplay;
    
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceButtonTexts;

    public void StartDialogue(DialogueNode startingNode)
    {
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode);
    }

    private void DisplayNode(DialogueNode node)
    {
        npcTextDisplay.text = node.npcText;

        // YENİ EKLENEN KISIM: Eğer bu dosyada bir olay kelimesi yazıyorsa, onu çalıştır
        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                // Sahnedeki CustomerManager'ı bul ve evrak koyma kodunu çalıştır
                FindObjectOfType<CustomerManager>().EvraklariMasayaKoy();
            }
        }

        foreach (GameObject btn in choiceButtons)
        {
            btn.SetActive(false);
        }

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

    private void OnChoiceSelected(DialogueNode nextNode)
    {
        if (nextNode != null) DisplayNode(nextNode);
        else EndDialogue();
    }

    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}*/
/*using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections; // Coroutine (harfleri tek tek yazdırmak) için gerekli

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elemanlari")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcTextDisplay;
    
    [Header("Cevap Butonlari")]
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceButtonTexts;

    [Header("Yazi Efekti Ayarlari")]
    public float yazmaHizi = 0.04f; // Inspector'da gorunecek hiz ayari
    public AudioSource harfSesi;    // Her harfte calinacak ses kaynagi

    private Coroutine yazmaMekanigi;

    public void StartDialogue(DialogueNode startingNode)
    {
        dialoguePanel.SetActive(true);
        DisplayNode(startingNode);
    }

    private void DisplayNode(DialogueNode node)
    {
        CancelInvoke("EndDialogue");

        // Olay kelimesi kontrolu
        if (!string.IsNullOrEmpty(node.actionTrigger))
        {
            if (node.actionTrigger == "EvrakFirlat")
            {
                FindObjectOfType<CustomerManager>().EvraklariMasayaKoy();
            }
        }

        // Yazi bitene kadar butonlari gizle
        foreach (GameObject btn in choiceButtons)
        {
            btn.SetActive(false);
        }

        // Onceki yazi hala akiyorsa durdur ve yenisini baslat
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        yazmaMekanigi = StartCoroutine(HarfleriYazdir(node));
    }

    private IEnumerator HarfleriYazdir(DialogueNode node)
    {
        npcTextDisplay.text = "";

        foreach (char harf in node.npcText.ToCharArray())
        {
            npcTextDisplay.text += harf;

            // Bosluk haric her harfte sesi cal
            if (harfSesi != null && harf != ' ')
            {
                harfSesi.Play();
            }

            yield return new WaitForSeconds(yazmaHizi);
        }

        // Yazi bittikten sonra secenek yoksa 2 saniye bekleyip balonu kapat
        if (node.choices.Length == 0)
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
        if (nextNode != null) DisplayNode(nextNode);
        else EndDialogue();
    }

    public void EndDialogue()
    {
        if (yazmaMekanigi != null) StopCoroutine(yazmaMekanigi);
        CancelInvoke("EndDialogue");
        dialoguePanel.SetActive(false);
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
}