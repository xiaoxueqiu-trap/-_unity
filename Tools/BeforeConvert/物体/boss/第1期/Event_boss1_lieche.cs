using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_lieche : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip dinnnn;

    private Animator animator;
    private Animator animator2;
    private Vector3 real_pos;
    private Vector3 terrain;
    public int des;
    private float real_des;
    private float temp_real_des;
    private Transform jianxi;
    private Transform other_jianxi;
    private Transform lieche;
    private Transform mask;
    private int rank = 0;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        jianxi = transform.Find("obj_boss1_lieche");
        animator = jianxi.GetComponent<Animator>();
        animator.Play("出现");
        other_jianxi = transform.Find("obj_boss1_lieche2");
        animator2 = other_jianxi.GetComponent<Animator>();
        animator2.Play("出现");
        lieche = transform.Find("main");
        mask = transform.Find("mask");

        real_pos = transform.position;
        terrain = global.terrian_set(transform.position);
        transform.position += terrain;
        temp_real_des = (des - 1) * global.grass_dx;
        real_des = des * global.grass_dx;
        jianxi.localPosition = new Vector3(-global.grass_dx/2, 0);
        lieche.localPosition = jianxi.localPosition - new Vector3(0.1f,0);
        mask.localPosition = new Vector3(-global.grass_dx / 2 -0.12f, 0.41f);
        other_jianxi.localPosition = new Vector3(temp_real_des + global.grass_dx / 2, 0);
        mask.localScale = new Vector3((real_des - 0.016f) / 0.32f, 5,1);
        
        transform.rotation = Quaternion.AngleAxis( global.terrian_rot_get(real_pos) ,Vector3.forward);
    
    }


    // Update is called once per frame
    void Update()
    {
        switch (rank)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("进行");
                    animator2.Play("进行");
                    rank = 1;
                    GameWorld.Instance.sound_play(dinnnn);
                }
                break;
            case 1:
                if (lieche.localPosition.x > real_des + 110)
                {
                    animator.Play("列车结束");
                    animator2.Play("列车结束");
                    rank = 2;
                }
                else
                {
                    lieche.localPosition += new Vector3(42f, 0) * Time.deltaTime;
                    global.main_camera.shake_camera(0.1f, new Vector4(0.04f, 0.07f, 0.04f, 0.07f));
                    var temp_pos = real_pos + new Vector3(temp_real_des, 0);
                    if(lieche.position.x > real_pos.x)
                        boss_script.plant_kill(real_pos,new Vector3( Mathf.Min(lieche.position.x, temp_pos.x),temp_pos.y));
                }
                break;
            case 2:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
                break;
        }
    }
}
