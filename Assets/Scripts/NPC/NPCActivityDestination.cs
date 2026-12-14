//script for activity destinations and designated areas
using UnityEngine;
using System.Collections; //REMINDER don't forget to call

public class NPCActivityDestination : MonoBehaviour
{
    public NPCWanderer wanderer;
    public NPCNeeds needs;

    //location where the activities are done = destination
    public Transform foodArea;
    public Transform sleepArea;
    public Transform funArea;
    public Transform socialArea;

    //about activities
    //TODO create unique values for each activity
    public float activityLength = 3f; //how long it is
    public float restoration = 20f; //how much the need is restored


    //what npc is currently doing
    private NPCActivity currentActivity;
    private bool isMoving;
    private bool isDoing;

    public bool isBusy { get; private set; }

    //check to see if npc is at destination
    private void Update(){
        if(isMoving && wanderer.atDestination){
            isMoving = false;
            StartCoroutine(DoActivity());
        }
    }

    public void GoToDestination(NPCActivity activity){
        if(isBusy)
            return;

        currentActivity = activity;

        //update npc ui for activity
        GetComponent<NPCVisuals>()?.SetActivityText(activity.ToString());

        if(activity == NPCActivity.Walk){
            GetComponent<NPCVisuals>()?.SetActivityText("walking");
            wanderer.ResumeWandering();
            return;
        }
        //temporary variable to hold the destination
        Transform destination = null;

        //similar to if statements, but finds which values matches the selected value and runs the correct code
        switch(activity){
            case NPCActivity.Eat:
                destination = foodArea;
                break;
            
            case NPCActivity.Sleep:
                destination = sleepArea;
                break;

            case NPCActivity.Entertain:
                destination = funArea;
                break;

            case NPCActivity.Socialize:
                destination = socialArea;
                break;
        }

        isBusy = true;
        isMoving = true;

        Debug.Log("NPC ACTIVITY DESTINATION " + gameObject.name + activity + "MOVING");

        wanderer.MoveTo(destination.position);
    }

    //linked to coroutines
    private IEnumerator DoActivity(){
        isDoing = true;

        Debug.Log("NPC ACTIVITY DESTINATION" + gameObject.name + currentActivity + "DOING");

        //pauses the coroutine
        yield return new WaitForSeconds(activityLength);

        //restoration to each need when activity is done
        switch(currentActivity){
            case NPCActivity.Eat:
                needs.RestoreHunger(restoration);
                break;

            case NPCActivity.Sleep:
                needs.RestoreEnergy(restoration);
                break;

            case NPCActivity.Entertain:
                needs.RestoreFun(restoration);
                break;

            case NPCActivity.Socialize:
                //commenting it out so it can see other NPCs for social need
                //needs.RestoreSocial(restoration);
                AttemptSocialize();
                break;
        }

        Debug.Log("NPC ACTIVITY DESTINATION" + gameObject.name + currentActivity + "FINISHED");

        isDoing = false;
        isBusy = false;

        //continue default activity = wandering
        GetComponent<NPCVisuals>()?.SetActivityText("walking");
        wanderer.ResumeWandering();
    }

    //NPCs try to find each other to fill out socializing need
    private void AttemptSocialize(){
    NPCActivityDestination[] npcs = FindObjectsByType<NPCActivityDestination>(FindObjectsSortMode.None);

    foreach (NPCActivityDestination other in npcs){
        //making sure it doesn't "interact" with itself
        if(other == this)
            continue;

        //
        float distance = Vector2.Distance(transform.position, other.transform.position);

        if(distance <= 1.5f){
            Debug.Log(gameObject.name + "socializing with" + other.gameObject.name);

            //restoration of both needs
            needs.RestoreSocial(restoration);
            other.needs.RestoreSocial(restoration);
        }
    }

    Debug.Log("no one to socialize with" + gameObject.name);

    //if finds no one nearby, still has to restore it
    needs.RestoreSocial(restoration);
    }
    
}
