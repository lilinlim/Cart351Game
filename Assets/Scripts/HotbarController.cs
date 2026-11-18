//script for hotbar
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int slotCount = 10; //1 to 10 on keyboard

    //private ItemDictionary itemDictionary;

    private Key[] hotbarKeys;
    
    //hotbar keys
    private void Awake(){
        //itemDictionary = Object.FindAnyObjectByType<ItemDictionary>();

        //setting up the keys to the hotbar
        hotbarKeys = new Key[slotCount];
        for(int i = 0; i < slotCount; i++){
            hotbarKeys[i] = i < 9 ? (Key)((int)Key.Digit1 + i) : Key.Digit0;
        }
    }

    //keys pressed
    void Update()
    {
        //checking if key is pressed
        for(int i = 0; i < slotCount; i++){
            if(Keyboard.current[hotbarKeys[i]].wasPressedThisFrame){
                //Use the item
                UseItemInSlot(i);
            }
        }
    }

    //item used
    //int index --> number associated to each slot
    void UseItemInSlot(int index){
        //finding the slot
        Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>();
        //if slot has item so is not empty
        if(slot.currentItem != null){
            //item in that specific slot
            Item item = slot.currentItem.GetComponent<Item>();
            //uses it
            item.UseItem();
        }
    }
}
