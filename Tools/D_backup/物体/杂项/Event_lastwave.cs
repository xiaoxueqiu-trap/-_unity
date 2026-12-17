using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_lastwave : MonoBehaviour
{
    private float image_xscale = 6;
    private float image_yscale = 6;
    private float image_alpha = 1;
    private float time = 7.5f - 0.85f;
    private bool die = false;
    // Start is called before the first frame update
    void Start()
    {
        //scr_sound_play(sou_hugewave, 10, false);
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if (time < 0)
            die = true;
        if (image_xscale > 1)
            image_xscale -= 12f * Time.deltaTime;
        else
            image_xscale = 1;
        if (image_yscale > 1)
            image_yscale -= 12f * Time.deltaTime;
        else
            image_yscale = 1;
        if (!die)
        {
            if (image_alpha < 1)
                image_alpha += 0.1f;
            else
                image_alpha = 1;
        }
        else
        {
            if (image_alpha > 0)
                image_alpha -= 6f * Time.deltaTime;
            else
                Destroy(gameObject);
        }
        transform.localScale = new Vector3(image_xscale, image_yscale, 1);
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, image_alpha);
    }
}
