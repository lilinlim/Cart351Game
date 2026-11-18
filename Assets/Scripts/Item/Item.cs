//script for items
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    //for item identification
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
        //making sure you can pick it up
        if(ItemPickupUIController.Instance != null){ 
            //displaying the pickup notif
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon); 
        }
    }
}
