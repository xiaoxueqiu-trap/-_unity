using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10hongmeiling : MonoBehaviour
{
    [SerializeField] private GameObject obj_boss10bianfu;
    private Animator animator;
    public string _animation;
    private int rank = 0;
    private float _time;
    [Header("飞踢时间")]
    public float tick_time = 0f;
    [Header("飞踢次数")]
    public int all_rank = 3;
    private Transform main;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip ti;
    [SerializeField] private AudioClip qi;
    [SerializeField] private AudioClip bianfu;
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        _time = tick_time;
        main = transform.GetChild(0);
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;
        animator = main.GetComponent<Animator>();
        animator.Play(_animation);
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;
        
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            switch (_animation) 
            {
                case "普攻":
                    _time -= Time.deltaTime;
                    if (_time <= 0)
                    {
                        rank += 1;
                        if (rank >= all_rank)
                            Destroy(gameObject);
                        else
                        {
                            animator.Play(_animation,0,0);
                        }
                            

                        _time = tick_time;
                        transform.localScale = new Vector3(transform.localScale.x * -1, 1);
                        List<Vector3> pos;
                        if (transform.localScale.x > 0)
                            pos = boss_script.boss_grass_get(new Vector2Int(2, 1), new Vector2Int(9, global.本关行数), 1);
                        else
                            pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(8, global.本关行数), 1);
                        transform.position = pos[0];

                    }
                    break;
                default:
                    Destroy(gameObject);
                    break;
            }
        }
    }
    //指定格子被清空后，在该格生成一只蝙蝠
    void kill_cell_spawn_bat(Vector3Int cell)
    {
        var cell_pos = grass_script.scr_grass(cell.x, cell.y);
        var _layer_id = global.scr_layer_change_update(cell_pos, "bullet");
        global.instance_create(obj_boss10bianfu, cell_pos, Quaternion.identity, _layer_id, 0);
    }

    public void anim_event(int _event)
    {
        var _layer_id = global.scr_layer_change_update(transform.position, "bullet");
        var is_plant = false;
        switch (_event)
        {
            case 0:
                GameWorld.Instance.sound_play(ti);
                if(boss_script.plant_kill(transform.position, transform.position))
                {
                    GameWorld.Instance.sound_play(bui);
                    GameWorld.Instance.sound_play(bianfu);
                    global.instance_create(obj_boss10bianfu, transform.position, Quaternion.identity, _layer_id, 0);
                }
                break;
            case 1:
                GameWorld.Instance.sound_play(qi);
                var part = global.instance_create(global.obj_partical, transform.position, Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
                part.Play("气");
                part.transform.localScale = new Vector3(-1,1, 1);

                //每个有植物的格子：清掉该格植物后生成一只蝙蝠（一格一只，不管格子里有几棵植物）
                if(boss_script.plant_kill_cell(transform.position, transform.position, kill_cell_spawn_bat))
                    is_plant = true;
                if(boss_script.plant_kill_cell(transform.position + new Vector3(-global.grass_dx,global.grass_dy), transform.position + new Vector3(-global.grass_dx, -global.grass_dy), kill_cell_spawn_bat))
                    is_plant = true;
                if (is_plant)
                {
                    GameWorld.Instance.sound_play(bui);
                    GameWorld.Instance.sound_play(bianfu);
                }
                break;
            case 2:
                GameWorld.Instance.sound_play(ti);
                if(boss_script.plant_kill_cell(transform.position + new Vector3(global.grass_dx, 0), transform.position + new Vector3(global.grass_dx, 0), kill_cell_spawn_bat))
                    is_plant = true;
                if(boss_script.plant_kill_cell(transform.position + new Vector3(-global.grass_dx, 0), transform.position + new Vector3(-global.grass_dx, 0), kill_cell_spawn_bat))
                    is_plant = true;
                if(boss_script.plant_kill_cell(transform.position + new Vector3(0, global.grass_dy), transform.position + new Vector3(0, -global.grass_dy), kill_cell_spawn_bat))
                    is_plant = true;
                if (is_plant)
                {
                    GameWorld.Instance.sound_play(bui);
                    GameWorld.Instance.sound_play(bianfu);
                }
                break;
        }
    }
}
