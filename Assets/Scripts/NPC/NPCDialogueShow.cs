using UnityEngine;

public class NPCDialogueShow : MonoBehaviour
{
    public NPCDialogue dialogue;
    private static string currentName = "";
    private static string currentLine = "";
    //added to fix issue of npc dialogue pilling on top of each other
    private static float dialogueTimer = 0f;
    public float dialogueLength = 5f;

    public void Speaking(NPCDialogueList type){
        //get warning if no null is put
        if(dialogue == null){
            Debug.LogWarning(gameObject.name + "empty");
            return;
        }

        //which npc is currently speaking
        currentName = gameObject.name;
        //that specifics npc line
        currentLine = dialogue.GetDialogue(type);
        //setting timer to be current duration of dialogue
        dialogueTimer = dialogueLength;

        Debug.Log(gameObject.name + currentLine);
    }

    private void Update(){
        if(dialogueTimer > 0){
            dialogueTimer -= Time.deltaTime;
        } else {
            //resetting value to be empty so nothing shows
            currentName = "";
            currentLine = "";
        }
    }

    private void OnGUI(){
        //if not dialogue don't show box
        if(string.IsNullOrEmpty(currentLine))
            return;
        
        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.background = MakeTexture(new Color(1f, 0.75f, 0.82f));

        GUIStyle textStyle = new GUIStyle(GUI.skin.label);
        textStyle.normal.textColor = Color.black;

        GUI.Box(new Rect(Screen.width/2 - 200, Screen.height - 120, 400, 90), "", boxStyle);

        GUI.Label(new Rect(Screen.width/2 - 185, Screen.height - 110, 370, 25), currentName, textStyle);

        GUI.Label(new Rect(Screen.width/2 - 185, Screen.height - 85, 370, 25), currentLine, textStyle);
    }

    private Texture2D MakeTexture(Color color){
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
