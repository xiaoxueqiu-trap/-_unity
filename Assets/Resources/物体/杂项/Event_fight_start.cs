using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_fight_start : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_fightcontrol;
    public GameObject obj_shovel_back;
    public AudioClip snd_readysetplant;

    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        GameWorld.Instance.sound_play( snd_readysetplant);
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
            global.process = 6;
            var a = global.instance_create(obj_fightcontrol, global.main_camera_pos + new Vector3(4, -3, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_fightcontrol>();
            global.ui.fightcontrol = a;
            global.instance_create(obj_shovel_back, global.main_camera_pos + new Vector3(4 - 0.948f,  3-0.36f, 10), Quaternion.identity, "layer_menu", 0);
        }
    }
}
