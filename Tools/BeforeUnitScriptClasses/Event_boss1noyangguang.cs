using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1noyangguang : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss1throwsun;
    [SerializeField] private AudioClip mirror;

    public int num;
    private Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("抢阳光");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            GameWorld.Instance.sound_play(mirror);
            Destroy(gameObject);
            for (int i = 0; i < num; i++)
            {
                global.instance_create<UnitScript>(obj_boss1throwsun, global.main_camera_pos + new Vector3(Random.Range(-3f, 3f), Random.Range(-2f, 2f),10), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_startcard", 0); });
            }
        }
    }
}
