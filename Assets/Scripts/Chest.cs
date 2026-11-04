using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool IsOpened{get; private set;}
    public string ChestID{get; private set;} //chest states
    public GameObject itemPrefab; //item that the chest drops
    public Sprite openedSprite; //switching sprite to open chest

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject); //unique id
    }

    public bool CanInteract(){
        return !IsOpened; //if it isn't open you can interact
    }

    public void Interact(){
        if(!CanInteract()) return;
        //open chest
        OpenChest();
    }

    private void OpenChest(){
        //set to opened
        SetOpened(true);

        //drop item
        if(itemPrefab){
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            //droppedItem.GetComponent<BounceEffect>().StartBounce(); //bounce effect
        }
    }

    public void SetOpened(bool opened){
        if(IsOpened = opened){
            GetComponent<SpriteRenderer>().sprite = openedSprite; //changes the sprite
        }
    }
}
