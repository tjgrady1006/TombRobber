/**
 * Script for the keypad on the final door
 * 
 * Sets the passcode, and rotates the door position.
 * 
 * @author Thomas Grady
 *  student number 24452238
 *  
 *  Last updated: 16/12/2021
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleControl : MonoBehaviour
{
    #region Variables

    public GameObject player;
    private Player totalScore;

    // variables for the password
    // sets the value to 10 so that the last door cant open without finding all the treasure
    private int endGameScore = 10;
    public static string keyCode = "423";
    public static string inputCode = "";
    public static int codeLength = 0;

    public Text Display;

    // Located on the left vertex of the door object
    // so that when the doorHinge rotates, the door opens like normal.
    public Transform doorHinge;
    public bool doorOpened = false;
    #endregion

    private void Start()
    {
        totalScore = player.GetComponent<Player>();       
    }

    // Update is called once per frame
    void Update()
    {
        // Displays what the user inputs into the display section of the canvas.
        Display.text = inputCode;

        // If the code entered by the user is equal to 3
        if (codeLength == 3)
        {
            // makes sure the player has found all the treasure before they input the code.
            if (inputCode == keyCode && totalScore.score == endGameScore)
            {
                doorOpened = true;
            }
            else
            {
                if (inputCode != keyCode || totalScore.score != endGameScore)
                // Resets the input code if all the treasure hasnt been found
                codeLength = 0;
                inputCode = "";
            }
            // Code block for rotating the final door. 
            if (doorOpened)
            {
                var newRotation = Quaternion.RotateTowards(doorHinge.rotation, Quaternion.Euler(0.0f, -90.0f, 0.0f), Time.deltaTime * 100);
                doorHinge.rotation = newRotation;
            }
        }
    }
}
