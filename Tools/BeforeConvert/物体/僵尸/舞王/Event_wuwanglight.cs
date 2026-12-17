using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_wuwang_light : MonoBehaviour
{
    public Color[] _light;
    private List<Color> new_light = new List<Color>();
    private SpriteRenderer SpriteRenderer;
    private SpriteRenderer SpriteRenderer2;
    private Transform main;
    public Event_wuwang event_wuwang;
    private SortingGroup sorting_group;
    public float change_alltime = 2;
    public float change_time = 0;
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        main = transform.GetChild(0);
        main.localPosition = event_wuwang.view_pos;
        
        SpriteRenderer = main.GetChild(0).GetComponent<SpriteRenderer>();
        SpriteRenderer2 = main.GetChild(1).GetComponent<SpriteRenderer>();
        SpriteRenderer.color = _light[UnityEngine.Random.Range(0, _light.Length)];
        SpriteRenderer2.color = SpriteRenderer.color;
        for (int i = 0; i < _light.Length; i++)
        {
            if (_light[i] != SpriteRenderer.color)
            {
                new_light.Add(_light[i]);
            }
        }
        SpriteRenderer.sortingLayerName = event_wuwang.layer_id;
        SpriteRenderer.sortingOrder = event_wuwang.zhanwei_nowid + 1;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        main.position = event_wuwang.view_pos;
        change_time -= Time.deltaTime;
        if (change_time <= 0)
        {
            change_time = change_alltime;
            SpriteRenderer.color = new_light[UnityEngine.Random.Range(0, new_light.Count)];
            SpriteRenderer2.color = SpriteRenderer.color;
            for (int i = 0; i < _light.Length; i++)
            {
                if (_light[i] != SpriteRenderer.color)
                {
                    new_light.Add(_light[i]);
                }
            }
        }
    }
}
