using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10paqiuli : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss10_xianzhezhishi;

    private Animator animator;
    private int skill_rank = 0;
    // Start is called before the first frame update
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("出场");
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
        List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1);

        global.instance_create(obj_boss10_xianzhezhishi, pos[0], Quaternion.identity, global.scr_layer_change_update(pos[0], "boss"), 0);
        boss_script.plant_kill(pos[0], pos[0]);
    }
}
