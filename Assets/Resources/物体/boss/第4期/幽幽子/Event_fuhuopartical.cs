using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8fuhuopartical : UnitScript
{
    [Header("预制体引用")]
    public GameObject obj_boss8fuhuo;

    public string anim_name;
    public int layer_num = 1;

    public Zombie_data zombie_Data;
    public Sprite fuhuo_spr;
    public Heterotactic_data hete_data;

    // Start is called before the first frame update
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (spriterenderer == null)
            spriterenderer = GetComponent<SpriteRenderer>();

    }
        [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriterenderer;

    protected override void On_Start_Init()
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
        global.instance_create<Event_boss8fuhuo>(obj_boss8fuhuo, transform.position, Quaternion.identity, item =>
        {
            item.zombie_Data = zombie_Data;
            item.fuhuo_spr = fuhuo_spr;
            item.hete_data = hete_data;
            item.layer_num = layer_num;
        }, o => { global.sorting_set(o, spriterenderer.sortingLayerName, 0); });
    }
}
