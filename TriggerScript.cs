/**
 * Activate the message on screen while collision is detected
 * 
 * @Hint messages, Tips messages, Win message.
 * 
 *  
 * @author Carlos Dos Ramos Gouveia
 *  student 24676845
 *  
 *  Last updated: 09/12/2021
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TriggerScript : MonoBehaviour
{
    public GameObject UiObject;

    void Start()
    {
        // WARNING: THE FOLLOWING CODE IS ONLY TESTED ON THE DESKTOP
        // IT MIGHT NOT WORK IN VR!
        // GameObject go = GameObject.Find("HeadNode");
        // Rigidbody r = go.AddComponent<Rigidbody>();
        // r.isKinematic = true;
        // go.AddComponent<BoxCollider>();

        //object set to false at the start of the game, so the message
        //wont show while there is not collisions.
        UiObject.SetActive(false);

    }

    void OnTriggerEnter(Collider other)
    {
        //"PlayerTorch" is the object that activate the trigger
        if (other.tag == "PlayerTorch")
        {
            //it will became true when the object detect a collision with the PlayerTorch
            //and the message will be display.
            UiObject.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        //when the object is not longer colliding with the trigger zone the message will desapear.
        UiObject.SetActive(false);
    }

    
}
