using UnityEngine;

public class NPCController : MonoBehaviour, IInteractable {
    [Header("Personality")]
    public NPCPersonality personality;

    public bool talking {get; private set;}

    private void Start(){
        Debug.Log(gameObject.name +"personality:" + personality.name);

        Debug.Log("Sociability:" + personality.sociability +
        "| Passiveness: " + personality.passiveness +
        "| Agreeableness: " + personality.playfulness);
    }

    //checks if you can interact
    public bool CanInteract(){
        return !talking; //if not talking --> you can interact
    }

    public void Interact(){
        if(!CanInteract()) return;
        
    }
}