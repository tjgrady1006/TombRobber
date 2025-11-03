using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinDestroy : MonoBehaviour
{
    // Gets the coin object
    public GameObject coin;    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Destorys object
        Destroy(coin);
        //changed from Destroy(player);" to Destrooy(coin); because we want to destroy the coin not the player.
    }
}
