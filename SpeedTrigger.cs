using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedTrigger : MonoBehaviour
{
    public float speedFactor = 2.5f;

    void OnTriggerEnter(Collider other) 
    {
      other.GetComponent<MoveBehaviour>().runSpeed *= speedFactor;
      other.GetComponent<MoveBehaviour>().jumpHeight *= speedFactor;
    }

      void OnTriggerExit(Collider other) 
    {
      other.GetComponent<MoveBehaviour>().runSpeed /= speedFactor;
      other.GetComponent<MoveBehaviour>().jumpHeight /= speedFactor;
    }
}