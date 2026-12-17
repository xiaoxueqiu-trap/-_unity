using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss7_1wave : MonoBehaviour
{
    [Header("特效预制体")]
    public GameObject obj_texiao;

    [Header("子弹向上偏移高度")]
    public float dy = 0.01f;

    public GameObject all;
    public Event_boss7_1ball the_main;
    private int times;
    private Vector3 part_pos;
    private Transform main;
    private Vector3 vspeed;
    private Animator animator;
    private bool is_ok = false;
    private bool is_destroy = false;
    private SpriteRenderer spr;
    private Color c;
    private float scale;
    private float elapsedTime = 0;
    private Vector3 startPoint;
    public int move;

    [HideInInspector] public string layer_id;
    protected SortingGroup sorting_group;
    private void Awake()
    {
        main = transform.GetChild(0);
        animator = main.GetComponent<Animator>();

        sorting_group = GetComponent<SortingGroup>();
        var now_pos = transform.position - the_main.terrain;
        layer_id = global.scr_layer_change_update(now_pos, "bullet");
        sorting_group.sortingLayerName = layer_id;
        spr = main.GetComponent<SpriteRenderer>();
        c = new Color(0, 0, 0, 3);
    }
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        animator.Play("音浪启动");
        var move2 = Vector3.zero;
        switch (move)
        {
            case 0:
                move2 = new Vector3(1, 0, 0);
                break;
            case 90:
                move2 = new Vector3(0, 1, 0);
                break;
            case 180:
                move2 = new Vector3(-1, 0, 0);
                break;
            case 270:
                move2 = new Vector3(0, -1, 0);
                break;
        }

        vspeed = move2 * 3.6f;
        times = UnityEngine.Random.Range(1, 4);
        if (vspeed.y == 0)
        {
            main.localEulerAngles = new Vector3(0, 0, 0);
            scale = vspeed.x > 0 ?  -1 : 1;
        }
        else if (vspeed.x == 0)
        {
            main.localEulerAngles = new Vector3(0, 0, 90);
            scale = vspeed.y > 0 ?  -1 : 1;
        }
        startPoint = main.localScale;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        var now_pos = transform.position - the_main.terrain;
        var ter = global.terrian_set(now_pos);

        if (is_destroy)
        {
            spr.color -= c * Time.deltaTime;
            if (spr.color.a <= 0)
            {
                destroy(false);
            }
        }
        else
        {
            layer_id = global.scr_layer_change_update(now_pos, "bullet");
            sorting_group.sortingLayerName = layer_id;

            if (!is_ok)
            {
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("音浪");
                    is_ok = true;
                }
            }

            var pos = grass_script.scr_grass_setup(now_pos.x, now_pos.y,false);
            var pos1 = grass_script.scr_grass(0, 0,false);
            var pos2 = grass_script.scr_grass(10, global.本关行数+1,false);

            if (ter.y - dy > the_main.terrain.y)
            {
                vspeed *= -1;
                if (times <= 0)
                {
                    destroy(true);
                }
                else
                    times -= 1;
            }

            if (part_pos != pos)
            {
                if (boss_script.plant_kill(pos, pos,dy,the_main.terrain.y))
                {
                    part_pos = pos;
                    var part = global.instance_create_t<Event_partical>(obj_texiao, pos + global.terrian_set(pos), Quaternion.identity, "layer_partical", 0, item =>
                    {
                        item.Play("击中");
                    });
                    vspeed *= -1;
                    if (times <= 0)
                    {
                        destroy(false);
                    }
                    else
                        times -= 1;
                }

                if (now_pos.x >= pos2.x || now_pos.x <= pos1.x || now_pos.y >= pos1.y || now_pos.y <= pos2.y)
                {
                    part_pos = pos;
                    vspeed *= -1;
                    if (times <= 0)
                    {
                        is_destroy = true;
                    }
                    else
                        times -= 1;
                }
            }

            transform.position += vspeed * Time.deltaTime;
            if (vspeed.y == 0)
            {
                main.localEulerAngles = new Vector3(0, 0, 0);
                scale = vspeed.x > 0 ?  -1 : 1;
            }
            else if (vspeed.x == 0)
            {
                main.localEulerAngles = new Vector3(0, 0, 90);
                scale = vspeed.y > 0 ?  -1 : 1;
            }
            if(scale != main.localScale.x)
            {
                float t = Mathf.Clamp01(elapsedTime / 0.2f);
                elapsedTime += Time.deltaTime;
                main.localScale = Vector3.Lerp(startPoint, new Vector3( scale,1,1), t);
            }
            else
            {
                elapsedTime = 0;
                startPoint = main.localScale;
            }
        }
    }
    private void destroy(bool is_texiao)
    {
        Destroy(all);
        if(is_texiao)
        {
            var part = global.instance_create_t<Event_partical>(obj_texiao, transform.position, Quaternion.identity, "layer_partical", 0, item =>
            {
                item.Play("击中");
            });
        }
    }
}