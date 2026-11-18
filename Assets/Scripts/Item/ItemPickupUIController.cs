//script for item UI
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUIController : MonoBehaviour
{
    public static ItemPickupUIController Instance{get; private set;}

    public GameObject popupPrefab;
    public int maxPopups = 5; //maximum of popups it'll show
    public float popupDuration = 3f; //for how long

    //readonly = 
    private readonly Queue<GameObject> activePopups = new();

    private void Awake(){
        //checks to see if instance already exists
        if(Instance == null){
            Instance = this;
        } else {
            //debugging
            Debug.LogError("Multiples");
            //destroy doubles
            Destroy(gameObject);
        }
    }
    
    //show the picked up item
    public void ShowItemPickup(string itemName, Sprite itemIcon){
        GameObject newPopup = Instantiate(popupPrefab, transform);
        newPopup.GetComponentInChildren<TMP_Text>().text = itemName;

        //
        Image itemImage = newPopup.transform.Find("ItemIcon")?.GetComponent<Image>();
        if(itemImage){
            itemImage.sprite = itemIcon;
        }

        //adding new popup to the queue
        activePopups.Enqueue(newPopup);
        //if maximum of popups shows, destroys the oldest ones
        if(activePopups.Count > maxPopups){
            Destroy(activePopups.Dequeue());
        }

        //fade out and destroy the popup
        StartCoroutine(FadeOutAndDestroy(newPopup));
    }

    private IEnumerator FadeOutAndDestroy(GameObject popup){
        yield return new WaitForSeconds(popupDuration);
        if (popup == null) yield break;

        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();
        for(float timePassed = 0f; timePassed < 1f; timePassed += Time.deltaTime){
            if (popup == null) yield break;
            canvasGroup.alpha = 1f - timePassed;
            yield return null;
        }

        //destroys the popup
        Destroy(popup);
    }
    
}
