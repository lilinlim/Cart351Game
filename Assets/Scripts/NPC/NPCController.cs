using UnityEngine;

public class NPCController : MonoBehaviour {
    [Header("Personality")]
    public NPCPersonality personality;

    private void Start(){
        Debug.Log(gameObject.name +"personality:" + personality.name);

        Debug.Log("Sociability:" + personality.sociability +
        "| Passiveness: " + personality.passiveness +
        "| Agreeableness: " + personality.agreeableness);
    }
}