using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform teleportPoint;
    void OnTriggerEnter(Collider other)
    {
        other.GetComponent<FirstPersonMovement>().transform.position = teleportPoint.position;
    }
}
