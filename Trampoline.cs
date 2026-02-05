using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float jumpFactor = 50;

    void OnTriggerEnter(Collider other)
    {
         other.GetComponent<MoveBehaviour>().jumpHeight *= jumpFactor;
    }
    void OnTriggerExit(Collider other)
    {
        other.GetComponent<MoveBehaviour>().jumpHeight /= jumpFactor;
    }
    
    
}
