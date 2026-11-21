using UnityEngine;

public class NPCActivityDestination : MonoBehaviour
{
    public NPCWanderer wanderer;

    //location where the activities are done = destination
    //
    public Transform foodArea;
    public Transform bedArea;
    public Transform funArea;
    public Transform socialArea;

    public void GoToDestination(NPCActivity activity){
        //temporary variable to hold the destination
        Transform destination = null;

        //similar to if statements, but finds which values matches the selected value and runs the correct code
        switch(activity){
            case NPCActivity.Eat:
                destination = foodArea;
                break;
            
            case NPCActivity.Sleep:
                destination = bedArea;
                break;

            case NPCActivity.Entertain:
                destination = funArea;
                break;

            case NPCActivity.Socialize:
                destination = socialArea;
                break;

            case NPCActivity.Walk:
                wanderer.ResumeWandering();
                return;
        }

        Debug.Log("NPC ACTIVITY DESTINATION " + gameObject.name + activity);

        wanderer.MoveTo(destination.position);
    }
}
