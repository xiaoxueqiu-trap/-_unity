using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8fuhuo : UnitScript
{
    public Zombie_data zombie_Data;
    public Sprite fuhuo_spr;
    public Heterotactic_data hete_data;

    private SpriteRenderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private float is_white = 1;
    private int rank = 0;
    public int layer_num = 1;
    [Header("参数")]
    public float change_big_alltime = 0.5f;
    public float alltime;
    public float white_alltime;
    public float white_time;

    //变大
    protected bool is_big;
    protected float change_big_time;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        _propBlock = new MaterialPropertyBlock();
        _renderer = GetComponent<SpriteRenderer>();
        if(fuhuo_spr != null)
            _renderer.sprite = fuhuo_spr;
        else
            _renderer.sprite = zombie_Data.僵尸卡图;

        transform.localScale = Vector3.one * 0.8f;

        change_big_time = 0;
        is_big = true;
    
    }


    // Update is called once per frame
    void Update()
    {
        if(transform.localScale.y <= 0.5f)
        {
            transform.localScale = Vector3.one * 0.5f;
            alltime -= Time.deltaTime;
            if(alltime <= 0)
            {
                if(white_time <= 0)
                {
                    white_time = white_alltime;
                    if (rank < 2)
                    {
                        if (is_white == 1)
                            is_white = 0;
                        else
                            is_white = 1;
                        rank++;
                    }
                    else
                    {
                        p_and_z_script.scr_zombie_create(zombie_Data, hete_data,transform.position.x,layer_num);
                        Destroy(gameObject);
                    }
                }
                else
                    white_time -= Time.deltaTime;
            }
            
        }
        else
        {
            float t = Mathf.Clamp01(change_big_time / change_big_alltime);
            change_big_time += Time.deltaTime;
            var smoothT = Mathf.SmoothStep(0f, 1f, t);
            transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one * 0.5f, smoothT);
        }

        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat("_IsWhite", is_white);
        _renderer.SetPropertyBlock(_propBlock);
    }

    
}
