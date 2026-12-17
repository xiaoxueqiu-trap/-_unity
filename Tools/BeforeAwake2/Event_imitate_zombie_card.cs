using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Event_imitate_zombie_card : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    [SerializeField]
    [Header("点击音效")]
    private AudioClip[] click_sound;

    private SpriteRenderer sprre;
    private Transform tra;
    public Card_data card_data;
    public GameObject sqr;
    public bool isblack;
    public bool is_unlock;
    public GameObject imitate_zombie_dialog;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    private string desc;

    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        sqr = transform.GetChild(0).gameObject;
        isblack = false;
        tra = transform.GetChild(1);
        sprre = tra.GetComponent<SpriteRenderer>();
        sprre.sprite = card_data.图案;
        tra.localPosition = card_data.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
        tra.localScale = card_data.卡牌大小;

        var _propBlock = new MaterialPropertyBlock();
        sprre.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat("_isGray", 1);
        _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
        _propBlock.SetFloat("_Grayscale", card_data.模仿灰色倍率.x);
        _propBlock.SetFloat("GrayIntensity", card_data.模仿灰色倍率.y);
        _propBlock.SetFloat("_RValue", 0.7f);
        _propBlock.SetFloat("_GValue", 0.7f);
        _propBlock.SetFloat("_BValue", 0.2f);
        // 应用修改
        sprre.SetPropertyBlock(_propBlock);

        sqr.SetActive(false);
        desc = GameWorld.Instance.GetDescription(card_data.植物名字);
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        if(global.process < 2)
        {
            if (global.imitate_choose)
            {
                is_click = false;
            }
            else
            {
                is_click = true;
            }
        }
    }
    public void OnClick()
    {
        if (!global.ischoose && global.process == 1 && !isblack && global.choose_nownum < global.fight_data.可选择卡片的最大数 && !global.imitate_choose && imitate_zombie_dialog)
        {
            global.imitate_choose = true;
            global.卡牌信息.Hide();
            imitate_zombie_dialog.SetActive(true);
            imitate_zombie_dialog.transform.position = global.main_camera_pos + new Vector3(-5.05f/2,5.79f/2,10);
            var _sound = click_sound;
            GameWorld.Instance.sound_play( _sound[Random.Range(0,_sound.Length)]);
        }
    }
    public void OnHoverEnter()
    {
        if (!global.卡牌信息)
            return;

        if (!isblack && global.process < 2)
            global.卡牌信息.Show(card_data.植物名字, desc,null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
    }
    public void OnHoverExit()
    {
        if (!global.卡牌信息)
            return;

        if (!isblack)
            global.卡牌信息.Hide();
    }
}
