using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUpdate : MonoBehaviour
{
    public GameObject player;
    private Player script;
    private TextMeshProUGUI txt;
    // Start is called before the first frame update
    void Start()
    {
        script = player.GetComponent<Player>();
        txt = GameObject.Find("HUD/Points/Number").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        txt.text = script.score.ToString();
    }
}
