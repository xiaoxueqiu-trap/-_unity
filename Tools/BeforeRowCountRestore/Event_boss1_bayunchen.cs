using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1_bayunchen : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip biu;

    private Animator animator;
    public string _animation;
    private int rank = 0;
    private Vector3 terrain;
    private Vector3 real_pos;
    private float _time;
    [Header("飞踢时间")]
    public float tick_time = 0f;
    [Header("飞踢次数")]
    public int all_rank = 3;
    public Event_boss1_bayunlan main;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        animator = GetComponent<Animator>();
        animator.Play(_animation);
        _time = tick_time;
        real_pos = transform.position;
        terrain = global.terrian_set(real_pos);
        transform.position += terrain;
    
    }


    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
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
                transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y);
                List<Vector3> pos;
                pos = boss_script.boss_grass_get(new Vector2Int(2, 1), new Vector2Int(8, global.fight_data.行数), 1);
                transform.position = pos[0];
                real_pos = transform.position;
                terrain = global.terrian_set(real_pos);
                transform.position += terrain;
            }
        }
    }
    public void anim_event()
    {
        GameWorld.Instance.sound_play(biu);
        boss_script.plant_kill(real_pos, real_pos);
    }
    private void OnDestroy()
    {
        if(main)
            main.end = true;
    }
}
