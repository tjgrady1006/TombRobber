using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    public Transform pivot;
    public AudioSource doorSound;
    public GameObject door;


    public AudioClip clip;
    public float rotation = 0.0f;
    public bool rotationClamped = true;
    public GameObject player;
    private Player script;
    [SerializeField] int scoreReq;
    public bool triggered = false;
    void Start()    
    {
        script = player.GetComponent<Player>(); //Reference Player's Score variable
        doorSound = door.GetComponent<AudioSource>();
        
    }

    void Update()
    {
        if (script.score == scoreReq) //When the score hits X, door opening will be triggered
        {
            triggered = true;
        }
        if (triggered == true) //When door opening triggered, attempt to rotate open
        {
            if (rotation >= 90) //attempt to rotate, but do not exceed 90 degrees (door fully open)
            {
                rotationClamped = true;
            }
            if (rotationClamped == false) //the door will only rotate if not fully open already
            {
                if (rotation == 0)
                {
                    doorSound.PlayOneShot(clip);
                }
                transform.RotateAround(pivot.position, Vector3.up, 20 * Time.deltaTime); //rotate a small distance per frame
                rotation = rotation + (20 * Time.deltaTime); //rotation distance is added to "rotation" variable, so can detect when door is fully open (90 degrees)
            }
        }
    }
}
