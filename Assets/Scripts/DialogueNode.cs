using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea(3, 5)]
    public string npcText;

    // YENİ EKLENEN SATIR: Bu diyalog açıldığında bir olay tetiklenecekse buraya adını yazacağız (Örn: "EvrakFirlat")
    public string actionTrigger; 

    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 2)]
    public string choiceText;
    public DialogueNode nextNode;
}