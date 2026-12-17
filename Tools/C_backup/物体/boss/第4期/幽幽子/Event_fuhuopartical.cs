using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8fuhuopartical : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss8fuhuo;

    Animator animator;
    public string anim_name;
    public int layer_num = 1;

    public Zombie_data zombie_Data;
    public Sprite fuhuo_spr;
    public Heterotactic_data hete_data;

    private SpriteRenderer spriterenderer;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriterenderer = GetComponent<SpriteRenderer>();

    }
    void Start()
    {
        animator.Play(anim_name);
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(gameObject);
    }

    public void scr_fuhuo()
    {
        var a=global.instance_create(obj_boss8fuhuo, transform.position, Quaternion.identity, spriterenderer.sortingLayerName, 0).GetComponent<Event_boss8fuhuo>();
        a.zombie_Data = zombie_Data;
        a.fuhuo_spr = fuhuo_spr;
        a.hete_data = hete_data;
        a.layer_num = layer_num;
    }
}
