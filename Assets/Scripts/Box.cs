using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{

    public static bool Check = false;


    void Start()
    {
        Check = false; 
    }
    // Update is called once per frame
    void Update()
    {
        RemoveBox();
        DestroyGO();
    }

    void RemoveBox()
    {
        if(transform.position.y < -5.81)
        {
            Destroy(gameObject);
        }
    }

    void DestroyGO()
    {
        if(Check == true)
        {
        Destroy(gameObject);
        }
    }
}
