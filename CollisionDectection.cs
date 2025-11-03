using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDectection : MonoBehaviour
{
    // Player object
    public GameObject playerObject;
    // Coin object
    public GameObject coinObject;
    // Player script component
    private Player player;
    // Coin script component
    private Coin coin;
    // Start is called before the first frame update
    void Start()
    {
        // Access the player object and gets the 'Player' script
        player = playerObject.GetComponent<Player>();
        // Access the coin object and gets the 'Coin' script
        coin = coinObject.GetComponent<Coin>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        // If object is a coin
        if (coin.coin == "Coin")
        {
            // Increment player score by 1
            player.score +=1;
            print("Score: " + player.score);
        }
    }
}
