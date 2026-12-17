using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_gameover_ui : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip death_sound;

    private Transform overscreen;
    private Transform overdie;
    private Vector3 ori_pos;
    public float over_time;
    // Start is called before the first frame update
    private void Awake()
    {
        overscreen = transform.GetChild(1);
        overdie = transform.GetChild(0);
        overscreen.GetComponent<SpriteRenderer>().color = new Color(0,0,0,0);
        overdie.localScale = new Vector3(0,0,1) ;
        ori_pos = overdie.position;
        GameWorld.Instance.sound_play(death_sound);
    }

    // Update is called once per frame
    void Update()
    {
        if(overscreen.GetComponent<SpriteRenderer>().color.a < 0.5f)
        {
            overscreen.GetComponent<SpriteRenderer>().color += new Color(0,0,0,Time.unscaledDeltaTime);
        }
        else
        {
            overscreen.GetComponent<SpriteRenderer>().color = new Color (0,0,0,0.5f);
        }
        if(overdie.localScale.x < 1)
        {
            overdie.localScale += new Vector3(1, 1, 0) *Time.unscaledDeltaTime;
        }
        else
        {
            overdie.localScale = Vector3.one;
        }

        //抖动
        var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
        var shake_y = UnityEngine.Random.Range(-0.02f, 0.02f);
        overdie.position = ori_pos + new Vector3(shake_x, shake_y);

        if(over_time <= 0)
        {
            global.ui.death_set();
            Destroy(gameObject);
        }
        else
        {
            over_time -= Time.unscaledDeltaTime;
        }
    }
}
