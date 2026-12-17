using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class cardfightparent : UnitScript, GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("预制体引用")]
    public Transform card_image;
    [SerializeField] private AudioClip snd_seedlift;

    public static List<cardfightparent> card_all = new List<cardfightparent>();

    protected List<Card_data> cards = new List<Card_data>();
    protected List<Zombie_data> zombie_cards = new List<Zombie_data>();
    [HideInInspector] public Card_data card_data;
    [HideInInspector] public Zombie_data zombie_data;
    private Card_data normal_card_data;
    private Zombie_data normal_zombie_data;
    public bool is_longcard_card = false;
    protected Vector3 startpos;
    protected Vector3 endpos;
    protected bool is_can_plant;
    protected bool is_xianshi;
    protected string warning_text;
    protected string temp_warning_text;
    public int serial_choose_num = 0;
    [HideInInspector] public bool is_click = false;
    protected bool is_black = false;
    [HideInInspector] public bool is_imitate = false;
    private MaterialPropertyBlock _propBlock;
    [Header("卡图re")]
    public SpriteRenderer sprre;
    [Header("卡片re")]
    public SpriteRenderer cardre;
    [Header("文字re")]
    public TMP_Text count_text;
    [Header("黑布1re")]
    public SpriteRenderer sqr;
    [Header("黑布2re")]
    public SpriteRenderer sqr2;
    
    private bool is_disappear = false;
    private bool is_shanshuo = false;
    private float shanshuo_time = 0;

    [HideInInspector] public float firstcd;
    [HideInInspector] public float cd;
    [HideInInspector] public int cost;

    protected float end_pos;
    [Header("消失时间,-1不消失")]
    public float disappear_time = -1f;
    [Header("无费用")]
    public bool is_no_count = false;
    [Header("无cd")]
    public bool is_no_cd = false;
    [Header("一次性")]
    public bool is_once = false;
    //右键双击删除（一次性卡片，比如传送带上多出来的咖啡豆卡）
    private float last_right_click_time = -10f;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool _is_click = true;
    public int priority => _priority;
    public bool isClickable => _is_click;
    // Start is called before the first frame update
    protected virtual void Awake()
    {
        card_all.Add(this);
        _propBlock = new MaterialPropertyBlock();
        if (card_image == null)
            card_image = transform.GetChild(0);
        startpos = sqr.transform.position;
        endpos = sqr.transform.position + new Vector3(0, 0.35f);
    }
    protected override void On_Start_Init()
    {

        setting(is_no_count, is_no_cd);
        
        default_carddata(card_data,zombie_data);
        if (card_data != null)
        {
            normal_card_data = card_data;
            normal_zombie_data = zombie_data;
            //is_no_cd 的卡（比如 BOSS 不夜城掉下来的卡）已经在 setting() 里把 firstcd/cd 清零，
            //这里不能再覆盖回初始冷却，否则卡片刚被点起来、放置预览会因为 firstcd>0 立刻 unplant()
            if (!is_no_cd)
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
            if (is_once)
            {
                if (card_data.植物名字 == "咖啡豆")
                    global.plant_sleep_num -= 1;
                else if (card_data.植物名字 == "墓碑吞噬者")
                    global.tombstone_num -= 1;
            }
        }
        else if(zombie_data != null)
        {
            normal_zombie_data = zombie_data;

            if (!is_no_cd)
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
        sqr.transform.position = Vector3.Lerp(endpos, startpos, tt);
        sqr.transform.localScale = Vector3.Lerp(new Vector3(0.5f, 0f, 1f), new Vector3(0.5f, 0.7f, 1f), tt);
        sqr2.gameObject.SetActive(true);
    
    }

    protected virtual    //这张卡的前提植物判定：填了名字只认名字，没填名字才按类型
    private bool is_pre_plant(plantparent q)
    {
        if (q == null || q.carddata == null)
            return false;
        if (card_data == null)
            return false;
        //紫卡（有前提更换的植物）不能把复活状态的植物当作升级目标
        if (q.longqiujun_skill && !string.IsNullOrEmpty(card_data.前提更换的植物))
            return false;
        if (!string.IsNullOrEmpty(card_data.前提更换的植物))
            return q.carddata.植物名字 == card_data.前提更换的植物;
        return card_data.前提更换的类型 != Card_data.plant_zhonglei.无 &&
               q.carddata.植物类型 == card_data.前提更换的类型;
    }

    //多格升级卡：以植物所在主格为起点，检查每一格是否都有前提植物（如玉米加农炮要两格都是玉米投手）
    private bool occupy_ready(plantparent p)
    {
        if (card_data == null || card_data.占用格偏移 == null || card_data.占用格偏移.Length == 0)
            return true;

        var main_pos = p.temp_grasspos;
        for (int i = 0; i < card_data.占用格偏移.Length; i++)
        {
            var c = new Vector3Int(main_pos.x + card_data.占用格偏移[i].x,
                                   main_pos.y + card_data.占用格偏移[i].y, 0);
            if (c.x < 1 || c.x > 9 || c.y < 1 || c.y > global.本关行数)
                return false;

            bool has = false;
            var info = global.terrain.terrain_infos[c.y - 1];
            for (int j = 0; j < info.plants[c.x - 1].Count && !has; j++)
                has = is_pre_plant(info.plants[c.x - 1][j]);
            for (int j = 0; j < info.teshu_plant[c.x - 1].Count && !has; j++)
                has = is_pre_plant(info.teshu_plant[c.x - 1][j]);
            if (!has)
                return false;
        }
        return true;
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
                            var is_fuhuo = false;
                            if (p.longqiujun_skill)
                            {
                                if (p.carddata.植物名字 == card_data.植物名字)
                                {
                                    is_huan = true;
                                    is_fuhuo = true;
                                }
                            }
                            else
                            {
                                if (is_pre_plant(p))
                                    is_huan = true;
                            }

                            if (is_huan)
                            {
                                //多格升级卡（如玉米加农炮）：每一格都要有前提植物才算可用。
                                //复活状态同名匹配（is_fuhuo）不判前提：它本身就已经是这个植物
                                if (is_fuhuo || occupy_ready(p))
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
            sqr.transform.position = Vector3.Lerp(endpos, startpos, t);
            sqr.transform.localScale = Vector3.Lerp(new Vector3(0.5f, 0f, 1f), new Vector3(0.5f, 0.7f, 1f), t);
        }
        var temp_no_plant2 = is_click || is_black;
        if (!is_click && disappear_time > 0)
        {
            disappear_time -=  Time.deltaTime;
            if (disappear_time <= 3)
            {
                shanshuo_time -=  Time.deltaTime;
                if (shanshuo_time <= 0)
                {
                    shanshuo_time = 0.4f;
                    is_shanshuo = !is_shanshuo;
                }
            }
            if (disappear_time <= 0)
            {
                is_disappear = true;
            }
        }

        if (is_disappear)
        {
            var _speed = 3;
            sprre.color -= new Color(0, 0, 0, _speed) * Time.deltaTime;
            cardre.color -= new Color(0, 0, 0, _speed) * Time.deltaTime;
            sprre.GetPropertyBlock(_propBlock);
            // 颜色（含 alpha）改由 shader 的顶点色负责，这里置白避免二次相乘
            _propBlock.SetColor("_Color", Color.white);
            sprre.SetPropertyBlock(_propBlock);
            count_text.color -= new Color(0, 0, 0, _speed) * Time.deltaTime;
            sqr.color  -= new Color(0, 0, 0, _speed) * Time.deltaTime;
            sqr2.color -= new Color(0, 0, 0, _speed) * Time.deltaTime;
            if(cardre.color.a <= 0)
                Destroy(gameObject);
        }
        
        is_can_plant = temp_no_plant2 || global.is_click != 0;
        if (sqr2 != null)
            sqr2.gameObject.SetActive(temp_no_plant2 || is_shanshuo);

        if (warning_text != temp_warning_text)
        {
            xianshi();
        }
    }
    //右键点击：一次性卡片在 0.35 秒内连点两次就删除（腾出传送带位置）
    public void OnRightClick()
    {
        if (!is_once || is_disappear || is_click)
            return;

        if (Time.unscaledTime - last_right_click_time <= 0.35f)
        {
            last_right_click_time = -10f;
            Destroy(gameObject);
            return;
        }
        last_right_click_time = Time.unscaledTime;
    }

    public void OnClick()
    {
        // 卡槽被 BOSS 锁住时不可响应
        if ((is_longcard_card && global.boss_7_3_bancard > 0) || is_disappear || is_can_plant)
            return;
        
        is_click = true;
        global.is_click = 1;
        global.plantwillset.card_data = card_data;
        global.plantwillset.zombie_data = zombie_data;
        global.plantwillset.main = this;
        global.plantwillset.is_imitate = is_imitate;
        global.plantwillset.gameObject.SetActive(true);
        GameWorld.sound_play(snd_seedlift);
    }
    public void OnHoverEnter()
    {
        if ((is_longcard_card && global.boss_7_3_bancard > 0) || is_disappear || !global.卡牌信息)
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
        //一次性补位卡（咖啡豆 / 墓碑吞噬者）离开手牌（种下去用掉 / 右键双击删除）：把这张卡占的名额还回去，
        //这样传送带才会按剩余需求继续补卡；用掉的那条路目标消失时还会 -1，两者正好抵消
        if (is_once && card_data != null)
        {
            if (card_data.植物名字 == "咖啡豆")
                global.plant_sleep_num += 1;
            else if (card_data.植物名字 == "墓碑吞噬者")
                global.tombstone_num += 1;
        }
    }
    //一次性补位卡换卡时同步计数：换卡前这张卡占着名额就先还回去，换卡后又占名额再扣掉
    public void card_data_change_count(Card_data old_data, Card_data new_data)
    {
        if (!is_once)
            return;

        if (old_data != null)
        {
            if (old_data.植物名字 == "咖啡豆")
                global.plant_sleep_num += 1;
            else if (old_data.植物名字 == "墓碑吞噬者")
                global.tombstone_num += 1;
        }

        if (new_data != null)
        {
            if (new_data.植物名字 == "咖啡豆")
                global.plant_sleep_num -= 1;
            else if (new_data.植物名字 == "墓碑吞噬者")
                global.tombstone_num -= 1;
        }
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
            //一次性卡换卡：把旧卡占的补位名额还回去，再按新卡扣（咖啡豆 / 墓碑吞噬者）
            card_data_change_count(card_data, _card_data);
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
            //一次性卡换成僵尸卡：旧卡占的补位名额还回去
            card_data_change_count(card_data, null);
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
        //一次性卡还原：同样同步补位计数
        card_data_change_count(card_data, normal_card_data);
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
