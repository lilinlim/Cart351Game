using UnityEngine;

public class NPCDialogueShow : MonoBehaviour
{
    public NPCDialogue dialogue;
    private string currentLine = "";

    public void Speaking(NPCDialogueList type){
        currentLine = dialogue.GetDialogue(type);
        Debug.Log(gameObject.name + currentLine);
    }

    private void OnGUI(){
        GUI.Box(new Rect(10, Screen.height - 100, 350, 70),
        gameObject.name + currentLine);
    }
}
