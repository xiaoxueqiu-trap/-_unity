using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Event_seedchooser_Background : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_seedbank;

    private float time;
    private float alltime = 0.25f;
    public GameObject imitate_dialog;
    public GameObject ex_card_bac;
    public Event_seed_arrow left_arrow;
    public Event_seed_arrow right_arrow;
    public Event_seed_arrow imitate_left_arrow;
    public Event_seed_arrow imitate_right_arrow;
    private Transform seed_bank;
    public int all_page = 0;
    public int now_page = 0;
    public int imitate_all_page = 0;

    private Event_card[] normal_card_all;
    private Event_card[] pink_card_all;
    private Event_card white_card;
    private Event_imitate_card imitate_card;
    private Event_card[] imitate_card_all;

    private Transform normal_card_child;
    private Transform pink_card_child;
    private Transform imitate_card_child;

    public Global_data carddata;
    // Start is called before the first frame update
    void Awake()
    {
        seed_bank = global.instance_create(obj_seedbank, new Vector3(6, 0.87f, 0), Quaternion.identity, "layer_longcard", 0).transform;
        time = alltime;
        var all_card = transform.Find("page");
        normal_card_child = all_card.Find("normal_card");
        pink_card_child = all_card.Find("purple_card");
        imitate_card_child = imitate_dialog.transform.Find("normal_card");
        var button = transform.Find("obj_SeedChooser_Button").GetComponent<Event_seedchooser_button>();
        button.seedbank = seed_bank.gameObject;

        var all_use = global.fight_data.所有卡牌是否可用;
        var card = carddata.normal_card;
        var allnum = card.Length;
        var nownum = normal_card_child.childCount;
        normal_card_all = new Event_card[nownum];
        imitate_card_all = new Event_card[nownum];
        var ii = 0;
        var is_over = false;
        var this_page = 0;

        var card2 = carddata.pink_card;
        var allnum2 = card2.Length;
        var nownum2 = pink_card_child.childCount;
        pink_card_all = new Event_card[nownum2];
        var ii2 = 0;
        var is_over2 = false;
        var this_page2 = 0;

        var card3 = carddata.white_card;
        var allnum3 = card3.Length;
        white_card = ex_card_bac.transform.GetChild(1).GetComponent<Event_card>();
        imitate_card = ex_card_bac.transform.GetChild(0).GetComponent<Event_imitate_card>();
        var ii3 = 0;
        var is_over3 = false;
        var this_page3 = 0;

        while (true)
        {
            if (!is_over)
            {
                for (var i = 0; i < nownum; i++)
                {
                    if (!normal_card_all[i])
                        normal_card_all[i] = normal_card_child.GetChild(i).GetComponent<Event_card>();
                    var c = normal_card_all[i];

                    var unlock = SaveLoad.IsPlantUnlocked(card[ii].植物名字);
                    if (unlock || all_use)
                    {
                        if (all_page > this_page)
                            this_page = all_page;
                    }
                    else if (all_page == 0)
                    {
                        c.gameObject.SetActive(false);
                    }
                    c.card_data.Add(card[ii]);
                    c.is_unlock.Add(unlock || all_use);
                    c.seed_bank = seed_bank;
                    c.seed_bac = this;
                    c.main_init();

                    if (!imitate_card_all[i])
                        imitate_card_all[i] = imitate_card_child.GetChild(i).GetComponent<Event_card>();

                    c = imitate_card_all[i];
                    c.card_data.Add(card[ii]);
                    c.is_unlock.Add(unlock || all_use);
                    c.seed_bank = seed_bank;
                    c.is_imitate = true;
                    c.seed_bac = this;
                    c.imitate_dialog = imitate_dialog;
                    c.imitate_card = imitate_card;
                    c.main_init();

                    ii++;
                    if (ii >= allnum)
                    {
                        is_over = true;
                        imitate_all_page = this_page;
                        break;
                    } 
                }
            }

            if (!is_over2)
            {
                for (var i = 0; i < nownum2; i++)
                {
                    if (!pink_card_all[i])
                        pink_card_all[i] = pink_card_child.GetChild(i).GetComponent<Event_card>();
                    var c = pink_card_all[i];

                    var unlock = SaveLoad.IsPlantUnlocked(card2[ii2].植物名字);
                    if (unlock || all_use)
                    {
                        if (all_page > this_page2)
                            this_page2 = all_page;
                    }
                    else if(all_page == 0)
                    {
                        c.gameObject.SetActive(false);
                    }

                    c.card_data.Add(card2[ii2]);
                    c.is_unlock.Add(unlock || all_use);
                    c.seed_bank = seed_bank;
                    c.seed_bac = this;
                    c.main_init();

                    ii2++;
                    if (ii2 >= allnum2)
                    {
                        is_over2 = true;
                        break;
                    }
                }
            }
            if (!is_over3)
            {
                var unlock = SaveLoad.IsPlantUnlocked(card3[ii3].植物名字);
                if (unlock || all_use && all_page > this_page3)
                    this_page3 = all_page;
                if (all_page > 0)
                {
                    var c = white_card;
                    c.card_data.Add(card3[ii3]);
                    c.is_unlock.Add(unlock || all_use);
                    c.seed_bank = seed_bank;
                    c.seed_bac = this;
                    c.main_init();
                }
                else
                {
                    var c = imitate_card;
                    c.is_unlock = unlock || all_use;
                    c.gameObject.SetActive(unlock || all_use);
                    ex_card_bac.SetActive(unlock || all_use);
                    white_card.gameObject.SetActive(false);
                }
                ii3++;
                if (ii3 >= allnum3)
                {
                    is_over3 = true;
                }
            }

            if (is_over && is_over2 && is_over3)
            {
                all_page = Mathf.Max(this_page, this_page2,this_page3);
                break;
            }
            else
                all_page++;
        }
        imitate_dialog.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (global.process == 0)
        {
            if (time > Time.deltaTime)
            {
                transform.position += new Vector3(0, Time.deltaTime * (6 - 0.87f) / alltime);
                time -= Time.deltaTime;
            }
            else
            {
                transform.position = new Vector3(6, -0.87f,0);
                global.ischoose = false;
                global.process = 1;
            }
        }

        if (global.process == 2)
        {
            transform.position -= new Vector3(0, Time.deltaTime * (6 - 0.87f) / alltime);
            if (transform.position.y < -6)
            {
                global.process = 3;
                Destroy(gameObject);
            }
        }
            
    }
    public void card_page_set(int page)
    {
        now_page = page;
        var nownum = normal_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            normal_card_all[i].Init(page);
        }
        nownum = pink_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            pink_card_all[i].Init(page);
        }
        if (page == 0)
        {
            var b = imitate_card.is_unlock;
            imitate_card.gameObject.SetActive(b);
            ex_card_bac.SetActive(b);
        }
        else
        {
            white_card.Init(page);
            ex_card_bac.SetActive(white_card.gameObject.activeSelf);
        }
        left_arrow.page_set(page);
        right_arrow.page_set(page);
    }
    public void imitate_card_page_set(int page)
    {
        var nownum = imitate_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            imitate_card_all[i].Init(page);
        }
        imitate_left_arrow.page_set(page);
        imitate_right_arrow.page_set(page);
    }
    public void all_black_card_set()
    {
        var nownum = normal_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            normal_card_all[i].black_set();
        }
        nownum = pink_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            pink_card_all[i].black_set();
        }
        nownum = imitate_card_child.childCount;
        for (var i = 0; i < nownum; i++)
        {
            imitate_card_all[i].black_set();
        }
    }
}
