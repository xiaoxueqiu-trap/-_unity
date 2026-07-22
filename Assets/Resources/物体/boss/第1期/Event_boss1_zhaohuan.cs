using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_zhaohuan : MonoBehaviour
{
    private Animator animator;
    private Vector3 real_pos;
    private Vector3 terrain;
    public Zombie_data zombie_data;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("ÕÙ»½");
        real_pos = transform.position;
        terrain = global.terrian_set(transform.position);
        transform.position += terrain;
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set()
    {
        p_and_z_script.scr_zombie_create(zombie_data, null, real_pos.x, grass_script.scr_grass_reversal(0, real_pos.y).y);
    }
}
