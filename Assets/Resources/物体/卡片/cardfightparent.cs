using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class cardfightparent : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip snd_seedlift;

    public static List<cardfightparent> card_all = new List<cardfightparent>();

    protected List<Card_data> cards = new List<Card_data>();
    protected List<Zombie_data> zombie_cards = new List<Zombie_data>();
    [HideInInspector] public Card_data card_data;
    [HideInInspector] public Zombie_data zombie_data;
    private Card_data normal_card_data;
    private Zombie_data normal_zombie_data;
    public bool is_longcard_card = false;
    protected Transform sqr;
    protected Transform sqr2;
    protected Vector3 startpos;
    protected Vector3 endpos;
    protected Transform card_image;
    protected TMP_Text count_text;
    protected bool is_can_plant;
    protected bool is_xianshi;
    protected string warning_text;
    protected string temp_warning_text;
    public int serial_choose_num = 0;
    [HideInInspector] public bool is_click = false;
    protected bool is_black = false;
    [HideInInspector] public bool is_imitate = false;
    private MaterialPropertyBlock _propBlock;
    private SpriteRenderer sprre;
    public SortingGroup sorting_group;

    [HideInInspector] public float firstcd;
    [HideInInspector] public float cd;
    protected GameObject objplant;
    [HideInInspector] public int cost;

    protected float end_pos;
    [Header("无费用")]
    public bool is_no_count = false;
    [Header("无cd")]
    public bool is_no_cd = false;
    [Header("一次性")]
    public bool is_once = false;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool _is_click = true;
    public int priority => _priority;
    public bool isClickable => _is_click;
    // Start is called before the first frame update
    protected virtual void Awake()
    {
        card_all.Add(this);
        sorting_group = GetComponent<SortingGroup>();
    }
    protected virtual void Start()
    {
        _propBlock = new MaterialPropertyBlock();
        count_text = transform.GetChild(1).GetComponent<TMP_Text>();
        card_image = transform.GetChild(0);
        sprre = card_image.GetComponent<SpriteRenderer>();

        setting(is_no_count, is_no_cd);

        sqr = transform.Find("Square");
        sqr2 = transform.Find("Square2");
        startpos = sqr.position;
        endpos = sqr.position + new Vector3(0, 0.35f);
        default_carddata(card_data,zombie_data);
        if (card_data != null)
        {
            normal_card_data = card_data;
            normal_zombie_data = zombie_data;
            firstcd = card_data.初始冷却时间;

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
        }
        else if(zombie_data != null)
        {
            normal_zombie_data = zombie_data;

            firstcd = zombie_data.初始冷却时间;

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
        }
        float tt = 0;
        if (cd > 0)
            tt = Mathf.Clamp01(firstcd / cd);
        sqr.position = Vector3.Lerp(endpos, startpos, tt);
        sqr.localScale = Vector3.Lerp(new Vector3(0.5f, 0f, 1f), new Vector3(0.5f, 0.7f, 1f), tt);
        sqr2.gameObject.SetActive(true);
    }
    // Update is called once per frame
    protected virtual void Update()
    {
        is_black = true;
        if(global.无冷却)
            firstcd = 0;
        else  
            firstcd -= Time.deltaTime;
        warning_text = null;
        var temp_plant = firstcd <= 0 && (global.总阳光 >= cost || global.无限阳光);
        if (temp_plant)
        {
            if (card_data)
            {
                if (card_data.前提更换的类型 != Card_data.plant_zhonglei.无 && card_data.前提更换的类型 != Card_data.plant_zhonglei.障碍物)
                {
                    foreach (var p in plantparent.plant_all)
                    {
                        if (!p.tuopan_xuwu)
                        {
                            var is_huan = false;
                            if (p.longqiujun_skill)
                            {
                                if (p.carddata.植物名字 == card_data.植物名字)
                                    is_huan = true;
                            }
                            else
                            {
                                if (p.carddata.植物名字 == card_data.前提更换的植物 || p.carddata.植物类型 == card_data.前提更换的类型)
                                    is_huan = true;
                            }

                            if(is_huan)
                            {
                                if (p is Event_yumitoushou y)
                                {
                                    if (y.other_yumi)
                                    {
                                        is_black = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    is_black = false;
                                    break;
                                }
                            }
                        }
                    }
                    if (is_black)
                    {
                        warning_text = "需要" + card_data.前提更换的植物;
                    }
                }
                else
                    is_black = false;
            }
            else
                is_black = false;
        }
        else
        {
            if (firstcd > 0)
                warning_text = "正在装填中... " + firstcd.ToString("F1") + "s";
            else if (global.总阳光 < cost && !global.无限阳光)
                warning_text = "没有足够的阳光";
        }

        float t = 0;
        if (cd > 0)
            t = Mathf.Clamp01(firstcd / cd);
        if (sqr != null)
        {
            sqr.position = Vector3.Lerp(endpos, startpos, t);
            sqr.localScale = Vector3.Lerp(new Vector3(0.5f, 0f, 1f), new Vector3(0.5f, 0.7f, 1f), t);
        }
        var temp_no_plant2 = is_click || is_black;
        is_can_plant = temp_no_plant2 || global.is_click != 0;
        if (sqr2 != null)
            sqr2.gameObject.SetActive(temp_no_plant2);

        if (warning_text != temp_warning_text)
        {
            xianshi();
        }
    }
    public void OnClick()
    {
        // 卡槽被 BOSS 锁住时不可响应
        if (is_longcard_card && global.boss_7_3_bancard > 0)
            return;

        if (!is_can_plant)
        {
            is_click = true;
            global.is_click = 1;
            global.plantwillset.card_data = card_data;
            global.plantwillset.zombie_data = zombie_data;
            global.plantwillset.main = this;
            global.plantwillset.is_imitate = is_imitate;
            global.plantwillset.gameObject.SetActive(true);
            GameWorld.Instance.sound_play(snd_seedlift);
        }
    }
    public void OnHoverEnter()
    {
        if ((is_longcard_card && global.boss_7_3_bancard > 0) || !global.卡牌信息)
            return;

        is_xianshi = true;
        if(card_data != null)
            global.卡牌信息.Show(card_data.植物名字, null, warning_text, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
        else if (zombie_data != null)
            global.卡牌信息.Show(zombie_data.僵尸名称, null, warning_text, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
    }
    public void OnHoverExit()
    {
        is_xianshi = false;
        if (!global.卡牌信息)
            return;

        global.卡牌信息.Hide();
    }

    public void default_carddata(Card_data _card_data,Zombie_data _zombie_data)
    {
        if (_card_data != null)
        {
            card_data = _card_data;
            zombie_data = null;
            sprre.sprite = card_data.图案;
            card_image.localPosition = card_data.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
            card_image.localScale = card_data.卡牌大小;
            if (!is_imitate)
                GetComponent<SpriteRenderer>().sprite = card_data.卡底款式;
            if (!is_no_count && count_text != null)
                count_text.text = cost.ToString();
            objplant = card_data.对应实例;
        }
        else if (_zombie_data != null)
        {
            zombie_data = _zombie_data;
            card_data = null;
            sprre.sprite = zombie_data.僵尸卡图;
            card_image.localPosition = zombie_data.卡牌位置 + new Vector3(0.25f, -0.35f, 0);
            card_image.localScale = zombie_data.卡牌大小;
            if (!is_imitate)
                GetComponent<SpriteRenderer>().sprite = zombie_data.卡底款式;
            if (!is_no_count && count_text != null)
                count_text.text = cost.ToString();
            objplant = zombie_data.僵尸实例;
        }
    }

    public void setting(bool _is_no_count = false,bool _is_no_cd = false)
    {
        if (card_data != null)
        {
            if (!_is_no_count)
            {
                cost = card_data.费用;
                count_text.enabled = true;
                count_text.text = card_data.费用.ToString();
            }
            else
            {
                cost = 0;
                count_text.enabled = false;
            }

            if (!_is_no_cd)
            {
                cd = card_data.总冷却时间;
                if (firstcd > cd)
                    firstcd = cd;
            }
            else
            {
                firstcd = 0;
                cd = 0;
            }
        }
        else if (zombie_data != null)
        {
            if (!_is_no_count)
            {
                cost = zombie_data.费用;
                count_text.enabled = true;
                count_text.text = zombie_data.费用.ToString();
            }
            else
            {
                cost = 0;
                count_text.enabled = false;
            }

            if (!_is_no_cd)
            {
                cd = zombie_data.总冷却时间;
                if (firstcd > cd)
                    firstcd = cd;
            }
            else
            {
                firstcd = 0;
                cd = 0;
            }
        }
    }
    protected virtual void OnDestroy()
    {
        card_all.Remove(this);
    }
    public void random_card_set(bool chongzhi_card_data = true)
    {
        if (card_data != null)
        {
            for (var i = 0; i < global.random_card.Length; i++)
            {
                if (global.random_card[i] != card_data)
                    cards.Add(global.random_card[i]);
            }
            var _card_data = cards[Random.Range(0, cards.Count)];
            cards.Clear();
            default_carddata(_card_data,null);
            if (chongzhi_card_data)
            {
                setting(is_no_count, is_no_cd);
                normal_card_data = _card_data;
                normal_zombie_data = null;
            }
            if (global.plantwillset.main == this)
            {
                if (firstcd > 0 || (global.总阳光 < cost && !global.无限阳光))
                {
                    global.plantwillset.sr.enabled = false;
                    global.plantwillset.gameObject.SetActive(false);
                }
                else
                {
                    global.plantwillset.card_data = card_data;
                    global.plantwillset.zombie_data = null;
                    global.plantwillset.sppr.sprite = card_data.图案;
                    global.plantwillset.sr.sprite = card_data.图案;
                }
            }
        }
        else if (zombie_data != null)
        {
            for (var i = 0; i < global.random_zombie_card.Length; i++)
            {
                if (global.random_zombie_card[i] != zombie_data)
                    zombie_cards.Add(global.random_zombie_card[i]);
            }
            var _zombie_data = zombie_cards[Random.Range(0, zombie_cards.Count)];
            zombie_cards.Clear();
            default_carddata(null,_zombie_data);
            if (chongzhi_card_data)
            {
                setting(is_no_count, is_no_cd);
                normal_zombie_data = _zombie_data;
                normal_card_data = null;
            }
            if (global.plantwillset.main == this)
            {
                if (firstcd > 0 || (global.总阳光 < cost && !global.无限阳光))
                {
                    global.plantwillset.sr.enabled = false;
                    global.plantwillset.gameObject.SetActive(false);
                }
                else
                {
                    global.plantwillset.zombie_data = zombie_data;
                    global.plantwillset.card_data = null;
                    global.plantwillset.sppr.sprite = zombie_data.僵尸卡图;
                    global.plantwillset.sr.sprite = zombie_data.僵尸卡图;
                }
            }
        }
        xianshi();
    }
    public void return_normal_card()
    {
        default_carddata(normal_card_data, normal_zombie_data);
        if (global.plantwillset.main == this)
        {
            if (firstcd > 0 || (global.总阳光 < cost && !global.无限阳光))
            {
                global.plantwillset.sr.enabled = false;
                global.plantwillset.gameObject.SetActive(false);
            }
            else
            {
                if (card_data != null)
                {
                    global.plantwillset.card_data = card_data;
                    global.plantwillset.zombie_data = null;
                    global.plantwillset.sppr.sprite = card_data.图案;
                    global.plantwillset.sr.sprite = card_data.图案;
                }
                else if(zombie_data != null)
                {
                    global.plantwillset.zombie_data = zombie_data;
                    global.plantwillset.card_data = null;
                    global.plantwillset.sppr.sprite = zombie_data.僵尸卡图;
                    global.plantwillset.sr.sprite = zombie_data.僵尸卡图;
                }
            }
        }
    }
    protected void xianshi()
    {
        if (!is_xianshi)
            return;

        temp_warning_text = warning_text;
        if(card_data != null)
            global.卡牌信息.Show(card_data.植物名字, null, warning_text, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
        else if (zombie_data != null)
            global.卡牌信息.Show(zombie_data.僵尸名称, null, warning_text, transform, new Vector3(0.25f, -0.7f), new Vector3(0.25f, 0));
    }
}
