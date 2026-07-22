using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_ciligu_fangju : MonoBehaviour
{
    public gongyuan_parent main;
    private Vector3 offset;
    //ÒÆ¶¯
    protected Vector3 start_pos;
    protected bool is_change_pos;
    protected float change_pos_time;
    protected float change_pos_alltime;
    public float change_pos_speed = 2;
    public int zhanwei_nowid;

    private SpriteRenderer SpriteRenderer;

    void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }
    // Start is called before the first frame update
    void Start()
    {
        start_pos = transform.position;
        offset = new Vector3(UnityEngine.Random.Range(0.2f, 0.3f), 0.4f);
    }

    // Update is called once per frame
    void Update()
    {
        var end_pos = main.main.position + offset;
        var now_pos = transform.position;
        if (end_pos != now_pos)
        {
            SpriteRenderer.sortingLayerName = global.scr_layer_change_update(transform.position, "zombie");
            SpriteRenderer.sortingOrder = zhanwei_nowid;
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = now_pos;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, now_pos) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                change_pos_time += Time.deltaTime;
                transform.position = Vector3.Lerp(start_pos, end_pos, smoothT);
            }
        }
        else
        {
            SpriteRenderer.sortingLayerName = global.scr_layer_change_update(transform.position, "plant");
            SpriteRenderer.sortingOrder = main.zhanwei_nowid;
            is_change_pos = false;
        }
    }
}
