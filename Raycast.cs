using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raycast : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * 10.0f);

        RaycastHit hitInfo = new RaycastHit();
        if (Physics.Raycast(transform.position, transform.forward, out hitInfo, 10.0f))
        {
            print("hit something:" + hitInfo.transform.name);
        }
        else
        {
            print("did not hit anything");
        }
    }
}
