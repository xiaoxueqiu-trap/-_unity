using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_mopao : MonoBehaviour
{
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    Animator animator;
    public string anim_name;
    private bool is_kill=false;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(gameObject);
        if(is_kill)
        {
            boss_script.plant_kill(transform.position, transform.position + new Vector3(0,global.grass_dy * global.本关行数));
        }
    }

    public void kill_plant()
    {
        is_kill = true;
    }
}
