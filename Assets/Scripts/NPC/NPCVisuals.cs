using UnityEngine;

public class NPCVisuals : MonoBehaviour
{
    public NPCActivityDestination activityDestination;

    private string activityText = "walking";
    public string npcName = "NPC";

    private void OnGUI(){
        if(activityDestination == null)
            return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1f);

        if(screenPos.z < 0)
            return;
        
        //need to convert screen coor to gui
        screenPos.y = Screen.height - screenPos.y;

        GUI.color = Color.black;

        //text for activity
        GUI.Label(new Rect(screenPos.x - 60, screenPos.y - 30, 120, 25), npcName + " "+  activityText);
        
    }

    public void SetActivityText(string newText){
        activityText = newText;
    }
}
