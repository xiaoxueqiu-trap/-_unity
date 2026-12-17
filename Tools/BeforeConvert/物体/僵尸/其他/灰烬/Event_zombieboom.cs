using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_zombieboom : UnitScript
{
    public int zhanwei_select;
    public int zhanwei_id;

    public string anim_name;
    // Start is called before the first frame update
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

    }
    [Header("预制体引用")]
    [SerializeField] private Animator animator;

    protected override void On_Start_Init()
    {

        animator.Play(anim_name);
    
    }


    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
            return;

        global.zhanwei_remove(zhanwei_select, zhanwei_id);
    }

    public void draw_event(bool is_mask, float mask_y)
    {
        if (!is_mask)
            return;

        var _propBlock = new MaterialPropertyBlock();
        var _renderer = GetComponent<SpriteRenderer>();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            //半边绘制
            _propBlock.SetFloat("_EnableClip", 1);
            _propBlock.SetFloat("_ClipBottomY", mask_y);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}
