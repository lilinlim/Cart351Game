//script for pausing--> pause controller
using UnityEngine;

public class PauseController : MonoBehaviour
{
    //IMPORTANT makes sure the game doesn't start paused
    public static bool IsGamePaused{get; private set;} = false;

    //pausing the game
    public static void SetPause(bool pause){
        IsGamePaused = pause;
    }
}
