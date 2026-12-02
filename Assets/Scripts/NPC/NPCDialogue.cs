using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [System.Serializable]
    public class DialogueEntry{
        public NPCDialogueList type;

        [TextArea(2, 4)]
        public string[] lines;
    }

    [Header("NPC Dialogue")]
    public DialogueEntry[] dialogueEntries;

    public string GetDialogue(NPCDialogueList type){
        foreach(DialogueEntry entry in dialogueEntries){
            if(entry.type == type && entry.lines.Length > 0){
                int randomIndex = Random.Range(0, entry.lines.Length);
                return entry.lines[randomIndex];
            }
        }
        return "...";
    }

}