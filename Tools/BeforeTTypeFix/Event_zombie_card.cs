using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Event_zombie_card : MonoBehaviour,GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_cardchoose;
    [Header("音效引用")]
    [SerializeField] private AudioClip[] snd_tap;

    public List<Zombie_data> zombie_data = new List<Zombie_data>();
    public int now_page = 0;
    public GameObject sqr;
    private GameObject sqr2;
    private bool can_use = true;
    public bool is_imitate = false;
    public bool[] isblack;
    private bool is_show = false;
    private MaterialPropertyBlock _propBlock;
    public GameObject imitate_dialog;
    public Event_imitate_zombie_card imitate_card;
    private string desc;
    private SpriteRenderer sprre;
    private SpriteRenderer card_spr;
    private TMP_Text t;
    private Transform tra;
    public Transform seed_bank;
    public Event_seedchooser_Background seed_bac;
    private Fight_data fight_data;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Update is called once per frame
    void Update()
    {
        if (global.process < 2)
        {
            if (global.imitate_choose == is_imitate)
            {
                is_click = true;
            }
            else
            {
                is_click = false;
            }

            if (is_show)
            {
                if (!isblack[now_page])
                {
                    is_show = false;
                    if (is_imitate)
                        global.卡牌信息.Show("模仿者——" + zombie_data[now_page].僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                    else
                        global.卡牌信息.Show(zombie_data[now_page].僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                }
            }
        }
    }

    public void OnClick()
    {
        if (!global.ischoose && global.process == 1 && !isblack[now_page] && global.choose_nownum < global.fight_data.可选择卡片的最大数 && is_click && can_use)
        { 
            global.instance_create<Event_cardchoose>(obj_cardchoose, transform.position, Quaternion.identity, item =>
            {
                item.endpos = seed_bank.position + new Vector3( 0.8f + global.choose_space * global.choose_nownum, -0.075f,0);
                item.zombie_data = zombie_data[now_page];
                item.seed_bank = seed_bank;
                item.is_imitate = is_imitate;
                item.seed_bac = seed_bac;
                item.now_page = now_page;

                global.卡牌信息.Hide();

                global.ischoose = true;
                item.serial_choose_num = global.choose_nownum;
                global.choose_nownum += 1;
                if(imitate_dialog != null)
                {
                    imitate_dialog.SetActive(false);
                    global.imitate_choose = false;
                    if(imitate_card != null)
                    {
                        imitate_card.isblack = true;
                        imitate_card.sqr.SetActive(true);
                        item.main3 = imitate_card;
                        item.startpos = imitate_card.transform.position;
                    }
                }
                else
                {
                    isblack[now_page] = true;
                    sqr.SetActive(true);
                    sqr2.SetActive(true);
                    item.main = transform.GetComponent<Event_card>();
                    item.startpos = transform.position;
                }
            }, o => { global.sorting_set(o, "layer_startcard", 0); });
            GameWorld.Instance.sound_play(snd_tap[UnityEngine.Random.Range(0, snd_tap.Length)]);
        }
    }
    public void OnHoverEnter()
    {
        if (!global.卡牌信息)
            return;

        if (!isblack[now_page] && global.process < 2)
        {
            if (is_imitate)
                global.卡牌信息.Show("模仿者——" + zombie_data[now_page].僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
            else
                global.卡牌信息.Show(zombie_data[now_page].僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
        }
        else
            is_show = true;
    }
    public void OnHoverExit()
    {
        is_show = false;
        if (!global.卡牌信息)
            return;

        if (!isblack[now_page])
        {
            global.卡牌信息.Hide();
        }
            
    }

    public void Init(int page)
    {
        if (page >= zombie_data.Count)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        now_page = page;
        _propBlock = new MaterialPropertyBlock();
        sprre.sprite = zombie_data[page].僵尸卡图;
        tra.localPosition = zombie_data[page].卡牌位置 + new Vector3(0.25f, -0.35f, 0);
        tra.localScale = zombie_data[page].卡牌大小;
        desc = GameWorld.Instance.GetDescription(zombie_data[page].僵尸名称);
        t.text = zombie_data[page].费用.ToString();

        if (is_imitate)
        {
            sprre.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("_Grayscale", zombie_data[page].模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", zombie_data[page].模仿灰色倍率.y);
            // 应用修改
            sprre.SetPropertyBlock(_propBlock);
        }
        else
        {
            card_spr.sprite = zombie_data[page].卡底款式;
        }

        sqr.SetActive(isblack[page]);
        sqr2.SetActive(sqr.activeSelf);
    }

    public void main_init()
    {
        fight_data = global.fight_data;
        var carddata = zombie_data[now_page];
        _propBlock = new MaterialPropertyBlock();
        t = transform.GetChild(1).GetComponent<TMP_Text>();
        tra = transform.GetChild(0);
        sprre = tra.GetComponent<SpriteRenderer>();
        card_spr = GetComponent<SpriteRenderer>();

        if (is_imitate)
        {
            sprre.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", carddata.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", carddata.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
            // 应用修改
            sprre.SetPropertyBlock(_propBlock);
        }
        else
        {
            card_spr.sprite = carddata.卡底款式;
        }
        sqr = transform.GetChild(2).gameObject;
        sqr2 = transform.GetChild(3).gameObject;
        isblack = Enumerable.Repeat(false, zombie_data.Count).ToArray();

        sprre.sprite = carddata.僵尸卡图;
        tra.localPosition = carddata.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
        tra.localScale = carddata.卡牌大小;
        desc = GameWorld.Instance.GetDescription(carddata.僵尸名称);
        t.text = carddata.费用.ToString();
        sqr.SetActive(false);
        sqr2.SetActive(sqr.activeSelf);
    }
}
