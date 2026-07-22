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

    // Start is called before the first frame update
    void Start()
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
        var sun = global.instance_create(obj_sun, transform.position, Quaternion.identity, "layer_sun", 0).GetComponent<Event_sun>();
        sun.sun_count = 75;
        sun.self_transform.localScale = Vector3.one * 1.1f;
        sun.sun_is_click = true;
        sun.suntime = 5;
    }
}
