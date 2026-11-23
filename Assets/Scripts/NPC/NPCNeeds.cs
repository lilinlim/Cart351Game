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

    //value of reduction.. random values to change after testing
    [Header("REDUCTION")]
    public float hungerRed = 10f; //Random.Range(2f, 10f);
    public float energyRed = 10f;
    public float funRed = 10f;
    public float socialRed = 10f;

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

// private void OnGUI()
// {
//     if (GUI.Button(new Rect(10, 10, 150, 30), "Test Eat"))
//     {
//         Debug.Log("TEST eat");
//         RestoreHunger(25f);
//         Debug.Log("hunger: " + hunger);
//     }
// }
}
