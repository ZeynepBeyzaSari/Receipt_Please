using UnityEngine;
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
}