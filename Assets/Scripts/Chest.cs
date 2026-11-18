//script for chest
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool IsOpened{get; private set;} //true = can't interact, false = can interact
    public string ChestID{get; private set;} //chest states
    public GameObject itemPrefab; //item that the chest drops
    public Sprite openedSprite; //switching sprite to open chest

    //for save system //UPDATE: will ditch
    void Start(){
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject); //unique id
    }

    //checks if you can interact
    public bool CanInteract(){
        return !IsOpened; //if closed --> you can interact
    }

    public void Interact(){
        if(!CanInteract()) return;
        //opens the chest
        OpenChest();
    }

    private void OpenChest(){
        //set to opened
        SetOpened(true);

        //drops item that was in the chest
        if(itemPrefab){
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            //droppedItem.GetComponent<BounceEffect>().StartBounce(); //bounce effect
        }
    }

    //chest now opened so changing sprites for visual indication
    public void SetOpened(bool opened){
        if(IsOpened = opened){
            GetComponent<SpriteRenderer>().sprite = openedSprite; //changes the sprite
        }
    }
}
