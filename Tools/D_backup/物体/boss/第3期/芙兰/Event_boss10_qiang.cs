using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_qiang : MonoBehaviour
{
    private Animator animator;
    private Vector3 real_pos;
    private void Awake()
    {
        real_pos = transform.position;
        var terrain = global.terrian_set(real_pos);
        transform.position += terrain;
    }
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("枪轨迹");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set(int _event)
    {
        switch (_event)
        {
            case 0:
                boss_script.plant_kill(real_pos,real_pos);
                break;
            case 1:
                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx * 2, 0),real_pos - new Vector3(global.grass_dx, 0));
                break;
            case 2:
                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx * 3, 0),real_pos - new Vector3(global.grass_dx * 3, 0));
                break;
            case 3:
                //竖排三格：行号与世界 y 反向，第一个点取上面一格（世界 y 大），否则 y 循环起止颠倒
                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx * 3, -global.grass_dy), real_pos - new Vector3(global.grass_dx * 3, global.grass_dy));
                break;
        }
    }
}
