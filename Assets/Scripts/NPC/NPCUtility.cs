//script for npc utility
//has: choosing activity
using UnityEngine;

public class NPCUtility : MonoBehaviour
{
    //deciding
    public float decisionInterval = 3f;

    //shows us what activity the NPC decided to do
    [Header("currently deciding to")]
    public NPCActivity currentActivity;

    //variables referencing other scripts
    private NPCNeeds needs;
    private NPCController personalityController;
    private NPCActivityDestination activityDestination;

    //timer for decisions
    private float timer;
    
    //tying the references to other scripts
    private void Awake(){
        needs = GetComponent<NPCNeeds>();

        personalityController = GetComponent<NPCController>();

        activityDestination = GetComponent<NPCActivityDestination>();
    }

    private void Start(){
        //calls decision making
        ChooseActivity();
    }

    private void Update(){
        //timer = timer + elapsed time
        timer += Time.deltaTime;

        //when interval has passed
        if(timer >= decisionInterval){
            //resetting timer
            timer = 0f;
            //triggers a decision
            ChooseActivity();
        }
    }

    private void ChooseActivity(){
        //local variable
        NPCPersonality personality = personalityController.personality;

        //calculate how urgent something is based on needs
        float hungerUrgent = 100f - needs.hunger;
        float energyUrgent = 100f - needs.energy;
        float funUrgent = 100f - needs.fun;
        float socialUrgent = 100f - needs.social;

        //scoring needs take into consideration personality traits
        //should it eat? direct hunger
        float eatImportance = hungerUrgent;
        //should it sleep? need to recharge based on energy consummed + more likely if more passive
        float sleepImportance = energyUrgent + personality.passiveness * 0.3f;
        //should it go "have fun"? need for fun based on how playful
        float funImportance = funUrgent * (personality.playfulness / 100f);
        //should it socialize? need for socializing based on how social
        float socialImportance = socialUrgent * (personality.sociability / 100f);

        //wandering
        float wanderImportance = 20f;

        //setting basic activity to letting the NPCs wander
        currentActivity = NPCActivity.Walk;
        float topImportance = wanderImportance;

        //hunger and eat
        if(eatImportance > topImportance){
            topImportance = eatImportance;
            currentActivity = NPCActivity.Eat;
        }

        //energy and sleep
        if(sleepImportance > topImportance){
            topImportance = sleepImportance;
            currentActivity = NPCActivity.Sleep;
        }

        //fun and entertain
        if(funImportance > topImportance){
            topImportance = funImportance;
            currentActivity = NPCActivity.Entertain;
        }

        //social and socialize
        if(socialImportance > topImportance){
            topImportance = socialImportance;
            currentActivity = NPCActivity.Socialize;
        }

        //to verify it works
        Debug.Log("NPC UTILITY" + gameObject.name + currentActivity + topImportance.ToString("F1"));

        activityDestination.GoToDestination(currentActivity);
    }
}
