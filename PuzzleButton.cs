/**
 * Script for the keypad on the final door
 * 
 * Sets want function each button does
 * 
 * @author Thomas Grady
 *  student number 24452238
 *  
 *  Last updated: 16/12/2021
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleButton : MonoBehaviour
{
    public GameObject player;  

    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed1()
    {
        // Each button has its own method. 
        if (PuzzleControl.inputCode.EndsWith("1"))
        {
            // Had to leave this section blank as a bug was found
            // The input is registered by how long the user holds down the trigger for
            // This means its very hard just to input one number at a time
            // the .EndsWith only lets the user input one number 
            // This means the code could not have double numbers in e.g. '112' or '992'
        }
        else
        {
            // Increase the codeLength by 1 so players can only input a 3 digit code
            // Appends the number 1 into the input code.
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "1";
        }

    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    }
    public void Pressed2()
    {
        if (PuzzleControl.inputCode.EndsWith("2"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "2";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed3()
    {
        if (PuzzleControl.inputCode.EndsWith("3"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "3";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed4()
    {
        if (PuzzleControl.inputCode.EndsWith("4"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "4";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed5()
    {
        if (PuzzleControl.inputCode.EndsWith("5"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "5";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed6()
    {
        if (PuzzleControl.inputCode.EndsWith("6"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "6";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed7()
    {
        if (PuzzleControl.inputCode.EndsWith("7"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "7";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed8()
    {
        if (PuzzleControl.inputCode.EndsWith("8"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "8";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed9()
    {
        if (PuzzleControl.inputCode.EndsWith("9"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "9";
        }
    }
    /// <summary>
    ///     Each button has its own function, with is called in the button section of the inspector.
    /// </summary>
    public void Pressed0()
    {
        if (PuzzleControl.inputCode.EndsWith("0"))
        {

        }
        else
        {
            Debug.Log("Hit");
            PuzzleControl.codeLength++;
            PuzzleControl.inputCode += "0";
        }
    }
}