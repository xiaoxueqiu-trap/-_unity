using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_part_zhuan : MonoBehaviour
{
    [Header("Ðý×ªËÙ¶È")]
    public float zhuan;
    private float r = 0;
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        r += zhuan * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, 0, r);
    }
}
