/*using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea(3, 5)]
    public string npcText;

    // Orn: "EvrakFirlat" veya "MusteriyiGonder"
    public string actionTrigger;

    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 2)]
    public string choiceText;
    public DialogueNode nextNode;
    public bool musteriyiGonder; // Tiklenirse bu secenek secildiginde musteri gider ve siradaki gelir
}*/
using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea(3, 5)]
    public string npcText;

    // Orn: "EvrakFirlat" veya "MusteriyiGonder"
    public string actionTrigger;

    public DialogueChoice[] choices;

    [Header("Butonsuz Otomatik Devam")]
    public DialogueNode autoNextNode; // Doluysa yazi bitince otomatik bu node'a gecer
}

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 2)]
    public string choiceText;
    public DialogueNode nextNode;
    public bool musteriyiGonder; // Tiklenirse bu secenek secildiginde musteri gider ve siradaki gelir
}