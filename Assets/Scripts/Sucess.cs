using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sucess : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Debug.Log("Success");
        }
    }
}
