using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;

    //virtual means they can be used, in different manners (eg: weapon, consummable, etc)
    public virtual void UseItem(){
        Debug.Log("Using item" + Name); //letting us know it's used
        //TODO destroy
        
    }

    //picking up an item
    public virtual void PickUp(){
        Sprite itemIcon = GetComponent<Image>().sprite;
        if(ItemPickupUIController.Instance != null){ //making sure you can pick it up
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon); //displaying the notif
        }
    }
}
