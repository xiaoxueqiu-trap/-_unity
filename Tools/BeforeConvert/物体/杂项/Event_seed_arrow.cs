using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_seed_arrow : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    public bool is_right = true;
    public int is_imitate = 0;
    public Event_seedchooser_Background seedbac;
    private int page = 0;
    private int all_page;
    private bool is_use = true;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 2;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;

    // Update is called once per frame
    void Update()
    {
        if (is_use)
        {
            is_use = false;
            if(is_imitate == 1)
                all_page = seedbac.imitate_all_page;
            else if (is_imitate == 2)
                all_page = seedbac.imitate_zombie_all_page;
            else
                all_page = seedbac.all_page;
            if (!is_right || all_page == 0)
                gameObject.SetActive(false);
        }

        if (global.process < 2)
        {
            if (global.imitate_choose && is_imitate != 0)
            {
                is_click = true;
            }
            else if(!global.imitate_choose && is_imitate == 0)
            {
                is_click = true;
            }
            else
            {
                is_click = false;
            }
        }
    }
    public void OnClick()
    {
        if (is_right) 
        {
            page++;
        }
        else
        {
            page--;
        }
        
        if (is_imitate == 1)
        {
            seedbac.imitate_card_page_set(page);
        }
        else if (is_imitate == 2)
        {
            seedbac.imitate_zombiecard_page_set(page);
        }
        else
        {
            seedbac.card_page_set(page);
        }
    }
    public void OnHoverEnter()
    {
        if (!global.卡牌信息 && global.process < 2)
            return;

        if (is_right)
            global.卡牌信息.Show("下一页", null, null, transform, new Vector3(0, -0.1f), new Vector3(0, -0.1f));
        else
            global.卡牌信息.Show("上一页", null, null, transform, new Vector3(0, -0.1f), new Vector3(0, -0.1f));
    }
    public void OnHoverExit()
    {
        if (!global.卡牌信息)
            return;

        global.卡牌信息.Hide();
    }

    public void page_set(int _page)
    {
        page = _page;
        if (is_right)
        {
            gameObject.SetActive(page < all_page);
        }
        else
        {
            gameObject.SetActive(page > 0);
        }
    }
}
