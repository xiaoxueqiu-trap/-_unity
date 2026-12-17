using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10paqiuli : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss10_xianzhezhishi;
    [SerializeField] private GameObject obj_boss10bianfu;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip chuxian;
    [SerializeField] private AudioClip bianfu;
    private Animator animator;
    private int skill_rank = 0;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("出场");
        GameWorld.Instance.sound_play(chuxian);
    }

    // Update is called once per frame
    void Update()
    {
        switch (skill_rank)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("召唤贤者石");
                    skill_rank = 1;
                }
                break;
            case 1:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("退场");
                    skill_rank = 2;
                }
                break;
            case 2:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >=1)
                    Destroy(gameObject);
                break;
        }
    }

    public void anim_event()
    {
        List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 1);

        global.instance_create<Event_boss10_xianzhezhishi>(obj_boss10_xianzhezhishi, pos[0], Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos[0], "boss"), 0); });
        if(boss_script.plant_kill(pos[0], pos[0]))
        {
            GameWorld.Instance.sound_play(bui);
            GameWorld.Instance.sound_play(bianfu);
            var _layer_id = global.scr_layer_change_update(pos[0], "bullet");
            global.instance_create<UnitScript>(obj_boss10bianfu, pos[0], Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, 0); });
        }
    }
}
