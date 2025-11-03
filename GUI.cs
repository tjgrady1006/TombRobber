using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUI : MonoBehaviour
{
    public GameObject canvas;
    public GameObject GUIBlock;
    public GameObject play;
    public GameObject info;
    public GameObject quit;
    public GameObject infoInfo;
    public GameObject back;


    public void ClickedPlay()
    {
        GUIBlock.SetActive(false);
    }

    public void ClickedInfo()
    {
        // Removes three buttons
        play.SetActive(false);
        info.SetActive(false);
        quit.SetActive(false);
        back.SetActive(true);
        infoInfo.SetActive(true);
    }

    public void ClickedQuit()
    {
        print("Exit game");
        Application.Quit();
    }

    public void Back()
    {
        play.SetActive(true);
        info.SetActive(true);
        quit.SetActive(true);
        back.SetActive(false);
        infoInfo.SetActive(false);
    }
}
