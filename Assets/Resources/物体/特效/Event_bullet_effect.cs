using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Event_bullet_effect : MonoBehaviour
{
    public float time = 0.25f;
    public float d_time = 0.25f;
    public Sprite[] the_d;
    // Start is called before the first frame update
    void Start()
    {
        transform.GetComponent<SpriteRenderer>().sprite = the_d[UnityEngine.Random.Range(0,the_d.Length)];
        Destroy(gameObject, time);
    }

    // Update is called once per frame
    void Update()
    {
        d_time -= Time.deltaTime;
        if (d_time <= 0 && transform.GetComponent<SpriteRenderer>().enabled)
        {
            transform.GetComponent<SpriteRenderer>().enabled = false;
        }
    }
}
