using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_zhaohuan : MonoBehaviour
{
    [Header("¶¯»­Ãû³Æ")]
    public string anim_name = "ÕÙ»½";
    [Header("½©Ê¬ÊÇ·ñ·­×ª(-1·­×ª)")]
    public int zombie_scalex = 1;
    private Animator animator;
    private Vector3 real_pos;
    private Vector3 terrain;
    public Zombie_data zombie_data;
    // Start is called before the first frame update
    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play(anim_name);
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
        p_and_z_script.scr_zombie_create(zombie_data, null, real_pos.x, grass_script.scr_grass_reversal(0, real_pos.y).y,
            action: a => { if (zombie_scalex < 0) a.main_org_pos[1][0] = new Vector3(-1, 1, 1); });
    }
}
