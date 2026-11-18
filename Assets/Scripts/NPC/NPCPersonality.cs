//script for npc personality
using UnityEngine;

//to show in inspector
[CreateAssetMenu(fileName = "NPC Personality", menuName = "NPC/Personality")]

public class NPCPersonality : ScriptableObject
{
    //range first
    [Range(0, 10)]
    //personality trait
    public int sociability = 0;

    //range first
    [Range(0, 10)]
    //personality trait
    public int passiveness = 0;

    //range first
    [Range(0, 10)]
    //personality trait
    public int agreeableness = 0; //to change
}
