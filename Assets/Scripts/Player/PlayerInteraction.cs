using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionClose = 2f;

    //npc interaction
    private GameObject[] npcs;
    private GameObject npcNear;

    //calling other references
    private NPCActivityDestination activityDestination;
    private NPCNeeds needs;
    private NPCController personalityController;
    private NPCDialogueShow dialogueNear;

    //for visual indication - empty string to easily change message
    private string message = "";

    private void Start(){
        //finds all npcs with the NPC tag
        npcs = GameObject.FindGameObjectsWithTag("NPC");
    }

    private void Update(){
        checkNPCNearby();

        if (npcNear == null)
            return;

        // if(npcNear != null){
        //     dialogueNear = npcNear.GetComponent<NPCDialogueShow>();
        //     NPCNeeds npcNeeds = npcNear.GetComponent<NPCNeeds>();

        //     if(npcNeeds != null && dialogueNear != null){
                
        //     }
        // }

        if(npcNear != null && Keyboard.current.eKey.wasPressedThisFrame) {
            dialogueNear = npcNear.GetComponent<NPCDialogueShow>();

            if(dialogueNear != null){
                dialogueNear.Speaking(NPCDialogueList.Greeting);
            }
        }
        
        if(activityDestination.isBusy)
            return;

        if (Keyboard.current == null) 
            return;

        //key inputs for suggesting activities H-J-K-L (random keys I picked)
        if(Keyboard.current.hKey.wasPressedThisFrame)
            {Debug.Log("SUGGESTED EAT");
            SuggestActivity(NPCActivity.Eat);}
            
        if(Keyboard.current.jKey.wasPressedThisFrame)
            SuggestActivity(NPCActivity.Sleep);

        if(Keyboard.current.kKey.wasPressedThisFrame)
            SuggestActivity(NPCActivity.Entertain);

        if(Keyboard.current.lKey.wasPressedThisFrame)
            SuggestActivity(NPCActivity.Socialize);

    }

    private void checkNPCNearby(){
        npcNear = null;

        float closestDist = interactionClose;

        foreach(GameObject npc in npcs){
            if(npc == null)
                continue;
            
            //
            float distance = Vector2.Distance(transform.position, npc.transform.position);

            if(distance <= closestDist){
                closestDist = distance;
                npcNear = npc;
            }
        }

        if(npcNear != null){
            activityDestination = npcNear.GetComponent<NPCActivityDestination>();
            needs = npcNear.GetComponent<NPCNeeds>();
            personalityController = npcNear.GetComponent<NPCController>();
        } else{
            activityDestination = null;
            needs = null;
            personalityController = null;
        }
    }

    private void SuggestActivity(NPCActivity activity){
        //
        float acceptChance = AcceptCalculate(activity);

        //randomly decides if npc accepts the suggestion
        if(Random.Range(0f, 100f) <= acceptChance){
            npcNear.GetComponent<NPCDialogueShow>()?.Speaking(NPCDialogueList.SuggestA);
            message = npcNear.name + "suggestion accepted";
            Debug.Log(npcNear.name + activity + "SUGGESTION ACCEPTED");

            //npc going to the accepted activity
            activityDestination.GoToDestination(activity);
        } else {
            npcNear.GetComponent<NPCDialogueShow>()?.Speaking(NPCDialogueList.SuggestD);
            message = npcNear.name + "suggestion declined";
            //suggestion declined
            Debug.Log(npcNear.name + activity + "SUGGESTION DECLINED");
        }
    }

    private float AcceptCalculate(NPCActivity activity){
        float urgency = 0f;
        float personalityPlus = 0f;

        switch(activity){
            case NPCActivity.Eat:
                urgency = 100f - needs.hunger;
                break;

            case NPCActivity.Sleep:
                urgency = 100f - needs.energy;

                //if personality traits suits the needs, more likely to do it
                if(personalityController.personality != null)
                    personalityPlus = personalityController.personality.passiveness * 0.2f;

                    break;

            case NPCActivity.Entertain:
                urgency = 100f - needs.fun;

                if(personalityController.personality != null)
                    personalityPlus = personalityController.personality.playfulness * 0.2f;

                    break;

            case NPCActivity.Socialize:
                urgency = 100f - needs.social;

                if(personalityController.personality != null)
                    personalityPlus = personalityController.personality.sociability * 0.2f;

                    break;
        }

        float chance = 30f + urgency * 0.5f +personalityPlus;

        return Mathf.Clamp(chance, 10f, 95f);
    }

    private void OnGUI(){
        GUI.Label(new Rect(10, 40, 400, 25), message);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionClose
        );
    }

}
