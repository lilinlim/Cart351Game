using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static bool IsGamePaused{get; private set;} = false; //game doesn't start paused

    public static void SetPause(bool pause){
        IsGamePaused = pause;
    }
}
