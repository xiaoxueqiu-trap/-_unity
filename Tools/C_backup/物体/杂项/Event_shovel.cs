using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_shovel : MonoBehaviour, GameWorld.IClickable
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip snd_seedlift;

    private GameObject shovel;
    public Sprite shovel_spr;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = -1;
    public bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;

    private void Awake()
    {
        shovel = transform.GetChild(0).gameObject;
        shovel_spr = shovel.GetComponent<SpriteRenderer>().sprite;
    }
    private void Start()
    {
        shovel.SetActive(is_click);
    }
    // Update is called once per frame
    void Update()
    {
        shovel.SetActive(is_click);
    }
    public void OnClick()
    {
        // 卡槽被 BOSS 锁住时铲子也不可响应
        if (global.boss_7_3_bancard > 0)
            return;

        if (global.is_click == 0 && is_click)
        {
            is_click = false;
            global.is_click = 1;
            global.plantwillset.main2 = this;
            global.plantwillset.gameObject.SetActive(true);
            GameWorld.Instance.sound_play(snd_seedlift);
        }
    }
}
