using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_cardchoose : UnitScript, GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_cardfight;
    [Header("音效引用")]
    [SerializeField] private AudioClip[] snd_tap;

    [Header("待设置")]
    public float alltime = 0.25f;

    [Header("默认值")]
    public Vector3 startpos;
    public Vector3 endpos;
    public Card_data card_data;
    public Zombie_data zombie_data;
    private Vector3 nowpos;
    private int choose_rank = 0;
    private bool cafeidou_chossover = false;
    private bool ischoose = false;
    public int serial_choose_num = 0;
    private float time = 0;
    private float alpha = 0;
    private bool isblack = false;
    public float totalTime;
    private bool is_show = false;
    private GameObject sqr;
    public Event_card main;
    public Event_imitate_card main2;
    public Event_imitate_zombie_card main3;
    public bool is_imitate = false;
    private MaterialPropertyBlock _propBlock;
    private string desc;
    public Event_seedchooser_Background seed_bac;
    public int now_page;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        _propBlock = new MaterialPropertyBlock();
        var t = transform.GetChild(1).GetComponent<TMP_Text>();
        var tra = transform.GetChild(0);
        var sprre = tra.GetComponent<SpriteRenderer>();
        if (card_data != null)
        {
            sprre.sprite = card_data.图案;
            tra.localPosition = card_data.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
            tra.localScale = card_data.卡牌大小;
            desc = GameWorld.Instance.GetDescription(card_data.植物名字);
            t.text = card_data.费用.ToString();

            if (is_imitate)
            {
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
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = card_data.卡底款式;
            }
        }
        else if(zombie_data != null)
        {
            sprre.sprite = zombie_data.僵尸卡图;
            tra.localPosition = zombie_data.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
            tra.localScale = zombie_data.卡牌大小;
            desc = GameWorld.Instance.GetDescription(zombie_data.僵尸名称);
            t.text = zombie_data.费用.ToString();

            if (is_imitate)
            {
                sprre.GetPropertyBlock(_propBlock);
                _propBlock.SetFloat("_isGray", 1);
                _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _propBlock.SetFloat("_Grayscale", zombie_data.模仿灰色倍率.x);
                _propBlock.SetFloat("GrayIntensity", zombie_data.模仿灰色倍率.y);
                _propBlock.SetFloat("_RValue", 0.7f);
                _propBlock.SetFloat("_GValue", 0.7f);
                _propBlock.SetFloat("_BValue", 0.2f);
                // 应用修改
                sprre.SetPropertyBlock(_propBlock);
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = zombie_data.卡底款式;
            }
        }
        sqr = transform.GetChild(2).gameObject;
        sqr.GetComponent<SpriteRenderer>().color = new Vector4(0, 0, 0, alpha);
    
    }

    // Update is called once per frame
    void Update()
    {
        if (global.process == 1)
        {
            if (transform.position != endpos)
            {
                if (!ischoose)
                {
                    global.ischoose = true;
                    ischoose = true;
                    time = 0f;
                    nowpos = transform.position;
                }

                float t = Mathf.Clamp01(time / alltime);

                time += Time.deltaTime;
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                transform.position = Vector3.Lerp(nowpos, endpos, smoothT);
            }
            else if(ischoose)
            {
                ischoose = false;
                global.ischoose = false;
                switch (choose_rank)
                {
                    case 0:
                        choose_rank = 1;
                        if (!cafeidou_chossover && card_data)
                        {
                            if (card_data.植物名字 == "咖啡豆")
                            {
                                global.是否选择了咖啡豆++;
                                seed_bac.all_black_card_set();
                            }
                        }
                        cafeidou_chossover = true;
                        break;
                    case 2:
                        if(main != null)
                        {
                            main.isblack[now_page] = false;
                            main.sqr.SetActive(false);
                            main.black_set();
                        }
                        if (main2 != null)
                        {
                            main2.isblack = false;
                            main2.sqr.SetActive(false);
                        }
                        if (main3 != null)
                        {
                            main3.isblack = false;
                            main3.sqr.SetActive(false);
                        }
                        if (card_data)
                        {
                            if (card_data.植物名字 == "咖啡豆")
                            {
                                global.是否选择了咖啡豆--;
                                seed_bac.all_black_card_set();
                            }
                        }
                        Destroy(gameObject);
                        break;
                }
            }
        }

        if(global.process == 2 && global.longcard)
        {
            transform.SetParent(global.longcard.transform);
        }

        if(global.process == 3)
        {
            isblack = true;
        }

        if(isblack)
        {
            float t = Mathf.Clamp01(alpha / totalTime);
            alpha += Time.deltaTime;
            var alpha1 = Mathf.SmoothStep(0f, 1f, t);
            sqr.GetComponent<SpriteRenderer>().color = new Vector4(0,0,0, 0.5f * alpha1);
        }

        if (global.process == 6 && global.longcard)
        {
            global.instance_create<Event_cardfight>(obj_cardfight, transform.position, Quaternion.identity, item =>
            {
                item.card_data = card_data;
                item.zombie_data = zombie_data;
                item.zombie_data = zombie_data;
                item.is_imitate = is_imitate;
                item.serial_choose_num = serial_choose_num;
                item.is_longcard_card = true;
            }, o => { o.transform.SetParent(global.longcard.transform); global.sorting_set(o, "layer_card", 0); });
            Destroy(gameObject);
        }

        if (is_show)
        {
            if (choose_rank == 1 && global.process < 2)
            {
                is_show = false;
                if (is_imitate)
                {
                    if (card_data != null)
                        global.卡牌信息.Show("模仿者——" + card_data.植物名字, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                    else if (zombie_data != null)
                        global.卡牌信息.Show("模仿者——" + zombie_data.僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                }
                else
                {
                    if (card_data != null)
                        global.卡牌信息.Show(card_data.植物名字, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                    else if (zombie_data != null)
                        global.卡牌信息.Show(zombie_data.僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                }
            }
        }
    }
    public void OnClick()
    {
        if (!global.ischoose && choose_rank == 1 && global.process == 1)
        {
            if(is_imitate)
            {
                if(card_data != null)
                    seed_bac.card_page_set(0);
                else if (zombie_data != null)
                    seed_bac.card_page_set(1);
            }
            else
            {
                if (seed_bac.now_page != now_page)
                    seed_bac.card_page_set(now_page);
            }
			Event_cardchoose[] allcardchoose = FindObjectsOfType<Event_cardchoose>();
            for(var i=0;i<allcardchoose.Length;i++)
            {
                if (allcardchoose[i].serial_choose_num > serial_choose_num)
                {
					allcardchoose[i].endpos = allcardchoose[i].transform.position - new Vector3(global.choose_space, 0);
					allcardchoose[i].choose_rank = 0;
                    allcardchoose[i].serial_choose_num -= 1;
				}
            }
            global.卡牌信息.Hide();
            endpos = startpos;
            choose_rank = 2;
			global.choose_nownum -= 1;
            GameWorld.Instance.sound_play(snd_tap[UnityEngine.Random.Range(0, snd_tap.Length)]);
        }
    }
    public void OnHoverEnter()
    {
        if (!global.卡牌信息)
            return;

        if (choose_rank == 1 && global.process < 2)
        {
            if (is_imitate)
            {
                if (card_data != null)
                    global.卡牌信息.Show("模仿者——" + card_data.植物名字, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                else if (zombie_data != null)
                    global.卡牌信息.Show("模仿者——" + zombie_data.僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
            }
            else
            {
                if (card_data != null)
                    global.卡牌信息.Show(card_data.植物名字, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
                else if (zombie_data != null)
                    global.卡牌信息.Show(zombie_data.僵尸名称, desc, null, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
            }
        }
        else
            is_show = true;
    }
    public void OnHoverExit()
    {
        is_show = false;
        if (!global.卡牌信息)
            return;

        if (choose_rank == 1 && global.process < 2)
            global.卡牌信息.Hide();
    }
}
