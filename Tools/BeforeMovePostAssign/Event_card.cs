using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Event_card : MonoBehaviour,GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_cardchoose;
    [Header("音效引用")]
    [SerializeField] private AudioClip[] snd_tap;

    public List<Card_data> card_data = new List<Card_data>();
    public int now_page = 0;
    public List<bool> is_unlock = new List<bool>();
    public GameObject sqr;
    private GameObject sqr2;
    private bool can_use = true;
    private string red_str = null;
    public bool is_imitate = false;
    public bool[] isblack;
    private bool is_show = false;
    private MaterialPropertyBlock _propBlock;
    public GameObject imitate_dialog;
    public Event_imitate_card imitate_card;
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
                        global.卡牌信息.Show("模仿者——" + card_data[now_page].植物名字, desc, red_str, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                    else
                        global.卡牌信息.Show(card_data[now_page].植物名字, desc, red_str, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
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
                item.card_data = card_data[now_page];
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
                        item.main2 = imitate_card;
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
                global.卡牌信息.Show("模仿者——" + card_data[now_page].植物名字, desc, red_str, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
            else
                global.卡牌信息.Show(card_data[now_page].植物名字, desc, red_str, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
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
        if (page >= card_data.Count)
        {
            gameObject.SetActive(false);
            return;
        }

        if (!is_unlock[page])
        {
            gameObject.SetActive(false);
            return;
        }
        else
            gameObject.SetActive(true);

        now_page = page;
        _propBlock = new MaterialPropertyBlock();
        sprre.sprite = card_data[page].图案;
        tra.localPosition = card_data[page].卡牌位置 + new Vector3(0.25f, -0.35f, 0);
        tra.localScale = card_data[page].卡牌大小;
        desc = GameWorld.Instance.GetDescription(card_data[page].植物名字);
        t.text = card_data[page].费用.ToString();

        if (is_imitate)
        {
            sprre.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("_Grayscale", card_data[page].模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", card_data[page].模仿灰色倍率.y);
            // 应用修改
            sprre.SetPropertyBlock(_propBlock);
        }
        else
        {
            card_spr.sprite = card_data[page].卡底款式;
        }

        sqr.SetActive(isblack[page]);
        black_set();
    }

    public void main_init()
    {
        fight_data = global.fight_data;
        var carddata = card_data[now_page];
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
        isblack = Enumerable.Repeat(false, card_data.Count).ToArray();

        sprre.sprite = carddata.图案;
        tra.localPosition = carddata.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
        tra.localScale = carddata.卡牌大小;
        desc = GameWorld.Instance.GetDescription(carddata.植物名字);
        t.text = carddata.费用.ToString();
        sqr.SetActive(false);
        black_set();
    }

    public void black_set()
    {
        sqr2.SetActive(sqr.activeSelf);
        red_str = null;
        var carddata = card_data[now_page];
        if (carddata.生产阳光的植物 && global.无限阳光)
        {
            red_str = "无限阳光，禁止使用";
            sqr2.SetActive(true);
            can_use = false;
        }
        else
        {
            can_use = true;
            if (carddata.水上植物 && !fight_data.是否有水地形)
                red_str = "水上植物，本关不存在水地形";
            if(fight_data.是否为夜晚)
            {
                if(carddata.植物名字 == "咖啡豆")
                    red_str = "白天不推荐使用";
            }
            else
            {
                if (carddata.夜间植物 && global.是否选择了咖啡豆 <= 0)
                    red_str = "夜间植物，白天睡觉";
            }
            if (carddata.植物名字 == "花盆" && !fight_data.是否有瓦片地形)
                red_str = "不推荐在此关使用";
            if (carddata.前提更换的植物 == "墓碑" && fight_data.墓碑出现类型 == -2)
                red_str = "本关不存在墓碑";

            if (red_str != null)
            {
                sqr2.SetActive(true);
            }
            else 
            {
                if (carddata.前提更换的植物 != "")
                {
                    red_str = "需要" + carddata.前提更换的植物;
                }
            }
        }
    }
}
