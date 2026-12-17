using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_whitescreen : MonoBehaviour
{
    public float d_alpha = 0;
    public bool white_is_ok = false;
    public Color color;
    public SpriteRenderer re;
    private void Awake()
    {
        re.color = new Color(color.r, color.g, color.b,0);
    }
    // Update is called once per frame
    void Update()
    {
        if (re.color.a >= 1)
        {
            re.color = new Color(color.r, color.g, color.b,1);
            white_is_ok = true;
        }
        else
        {
            re.color += new Color(0, 0, 0,d_alpha) * Time.deltaTime;
        }
    }
}
