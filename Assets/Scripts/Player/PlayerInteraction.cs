using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionClose = 2f;

    private GameObject[] npcs;
    private GameObject npcNear;

    private NPCActivityDestination activityDestination;
    private NPCNeeds needs;
    private NPCController personalityController;

    private void Start(){
        //finds all npcs with the NPC tag
        npcs = GameObject.FindGameObjectsWithTag("NPC");
    }

    private void Update(){
        checkNPCNearby();

        if (npcNear == null)
            return;
        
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
            Debug.Log(npcNear.name + activity + "SUGGESTION ACCEPTED");

            //npc going to the accepted activity
            activityDestination.GoToDestination(activity);
        } else {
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

    private void OnGUI()
    {
        if (npcNear == null)
            return;

        GUI.Label(
            new Rect(10, 10, 400, 25),
            "Suggest: 1 Eat | 2 Sleep | 3 Fun | 4 Socialize"
        );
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
