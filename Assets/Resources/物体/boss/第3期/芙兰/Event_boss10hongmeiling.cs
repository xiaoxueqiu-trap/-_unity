using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10hongmeiling : MonoBehaviour
{
    private Animator animator;
    public string _animation;
    private int rank = 0;
    private float _time;
    [Header("飞踢时间")]
    public float tick_time = 0f;
    [Header("飞踢次数")]
    public int all_rank = 3;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play(_animation);
        _time = tick_time;
    }

    // Update is called once per frame
    void Update()
    {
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
    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                boss_script.plant_kill(transform.position, transform.position);
                break;
            case 1:
                var part = global.instance_create(global.obj_partical, transform.position, Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
                part.anim_name = "气";
                part.transform.localScale = new Vector3(-1,1, 1);

                boss_script.plant_kill(transform.position, transform.position);
                boss_script.plant_kill(transform.position + new Vector3(-global.grass_dx,global.grass_dy), transform.position + new Vector3(-global.grass_dx, -global.grass_dy));
                break;
            case 2:
                boss_script.plant_kill(transform.position + new Vector3(global.grass_dx, 0), transform.position + new Vector3(global.grass_dx, 0));
                boss_script.plant_kill(transform.position + new Vector3(-global.grass_dx, 0), transform.position + new Vector3(-global.grass_dx, 0));
                boss_script.plant_kill(transform.position + new Vector3(0, global.grass_dy), transform.position + new Vector3(0, -global.grass_dy));
                break;
        }
    }
}
