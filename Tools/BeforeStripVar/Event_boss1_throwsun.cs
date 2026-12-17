using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_throwsun : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_sun;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("appear");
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
        var sun = global.instance_create_t<Event_sun>(obj_sun, transform.position, Quaternion.identity, "layer_sun", 0, item =>
        {
            item.sun_count = 75;
            item.self_transform.localScale = Vector3.one * 1.1f;
            item.sun_is_click = true;
            item.suntime = 5;
        });
    }
}
