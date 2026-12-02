//script for npc needs
using UnityEngine;

public class NPCNeeds : MonoBehaviour
{
    //base needs
    [Header("NEEDS")]
    [Range(0, 100)]
    public float hunger = 100f; //REMINDER f for float values
    [Range(0, 100)]
    public float energy = 100f;
    [Range(0, 100)]
    public float fun = 100f; //change entertainment to fun
    [Range(0, 100)]
    public float social = 100f;

    public Vector2 hungerRange = new Vector2(0.5f, 10f);
    public Vector2 energyRange = new Vector2(0.5f, 10f);
    public Vector2 funRange = new Vector2(0.5f, 10f);
    public Vector2 socialRange = new Vector2(0.5f, 10f);

    //value of reduction
    private float hungerRed;
    private float energyRed;
    private float funRed;
    private float socialRed;

    private void Start(){
        hungerRed = Random.Range(hungerRange.x, hungerRange.y);
        energyRed = Random.Range(energyRange.x, energyRange.y);
        funRed = Random.Range(funRange.x, funRange.y);
        socialRed = Random.Range(socialRange.x, socialRange.y);
    }

    //updating need values
    public void Update(){
        //needs = needs - reduction *by time
        hunger -= hungerRed * Time.deltaTime;
        energy -= energyRed * Time.deltaTime;
        fun -= funRed * Time.deltaTime;
        social -= socialRed * Time.deltaTime;

        //clamping -> restricting values so they don't go above or below
        ClampingNeeds();
    }

    //putting limits to the needs values
    private void ClampingNeeds(){
        //needs = 0 to 100
        hunger = Mathf.Clamp(hunger, 0f, 100f);
        energy = Mathf.Clamp(energy, 0f, 100f);
        fun = Mathf.Clamp(fun, 0f, 100f);
        social = Mathf.Clamp(social, 0f, 100f);
    }

    //restoration of needs for each one
    //amount is a float, make sure all values are compatible w/ e/o
    public void RestoreHunger(float amount){
        //needs = needs + restored amount
        hunger += amount;
        //calls clamp function to cap
        ClampingNeeds();
    }

    public void RestoreEnergy(float amount){
        energy += amount;
        ClampingNeeds();
    }

    public void RestoreFun(float amount){
        fun += amount;
        ClampingNeeds();
    }

    public void RestoreSocial(float amount){
        social += amount;
        ClampingNeeds();
    }
}
