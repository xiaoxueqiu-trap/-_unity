using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_potato_boom : MonoBehaviour
{
    private Transform font;
    private Transform light_t;
    private SpriteRenderer light_re;
    private SpriteRenderer re;
    private Vector3 temp_pos;
    [Header("总时间")]
    public float alltime = 2f;
    [Header("字体时间")]
    public float font_alltime = 0.5f;

    public int zhanwei_select;
    public int zhanwei_id;
    // Start is called before the first frame update
    void Start()
    {
        font = transform.GetChild(2);
        light_t = transform.GetChild(1);
        light_re = light_t.GetComponent<SpriteRenderer>();
        re = transform.GetChild(0).GetComponent<SpriteRenderer>();
        temp_pos = font.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (light_t != null)
        {
            light_t.localScale += Vector3.one * Time.deltaTime * 5;
            if (light_re.color.a > 0)
            {
                light_re.color -= new Color(0, 0, 0, 1) * Time.deltaTime;
            }
            else
                Destroy(light_t.gameObject);
        }

        if(font != null)
        {
            var des = font.position.x;
            font.position = new Vector3(des + Time.deltaTime * 0.1f, UnityEngine.Random.Range(temp_pos.y - 0.02f, temp_pos.y + 0.02f), 0);
            font_alltime -= Time.deltaTime;
            if(font_alltime <= 0)
                Destroy(font.gameObject);
        }

        alltime -= Time.deltaTime;
        if(alltime <= 0)
        {
            if (re.color.a > 0)
            {
                re.color -= new Color(0, 0, 0, 10) * Time.deltaTime;
            }
            else
                Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
            return;

        global.zhanwei_remove(zhanwei_select, zhanwei_id);
    }
}
