using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_jinzhitongxing : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip biu;

    private Animator animator;
    private Vector3 real_pos;
    private Vector3 terrain;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("禁止通行");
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
        GameWorld.Instance.sound_play(biu);
        boss_script.plant_kill(real_pos - new Vector3(global.grass_dx, 0), real_pos + new Vector3(global.grass_dx, 0));
    }
}
