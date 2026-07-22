using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_whitescreen : MonoBehaviour
{
    public float d_alpha = 0;
    public bool white_is_ok = false;
    public Color color;
    private void Awake()
    {
        transform.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b,0);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.GetComponent<SpriteRenderer>().color += new Color(0, 0, 0,d_alpha) * Time.deltaTime;
        if (transform.GetComponent<SpriteRenderer>().color.a >= 1)
        {
            white_is_ok = true;
        }
    }
}
