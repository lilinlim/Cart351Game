//script too keep ids for save system //UPDATE ditched
using UnityEngine;

public static class GlobalHelper //accessible by all of the scripts
{
    public static string GenerateUniqueID(GameObject obj){
        return $"{obj.scene.name}_{obj.transform.position.x}_{obj.transform.position.y}"; //chest

        
    }
}
