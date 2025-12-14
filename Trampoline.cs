using System.Collections;
using System.Collections.Generic;
using static System.Threading.Thread;
using UnityEngine;
using System.Threading;

public class Trampoline : MonoBehaviour
{
    public float jump_up;
    // Start is called before the first frame update
    void OnTriggerEnter(Collider other)
    {
        other.GetComponent<Jump>().jumpStrength *= jump_up;
    }

    // Update is called once per frame
    void OnTriggerExit(Collider other)
    {
        other.GetComponent<Jump>().jumpStrength /= jump_up;
    }
}
