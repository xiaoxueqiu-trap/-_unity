using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plant_kill : MonoBehaviour
{
    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯

    // Update is called once per frame
    void Update()
    {
        boss_script.plant_kill(transform.position, transform.position);
    }
}
