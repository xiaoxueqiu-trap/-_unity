using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

public class obj_scene_plant_create : UnitScript
{
    [Header("卡片")]
    public Card_data card_data;
    [Header("草地位置")]
    public Vector2Int grass_pos;
    [Header("图层深度")]
    public int depth = 1;
    [Header("该格是否额外创建南瓜头（原本植物照常显示，南瓜头盖在上面）")]
    public bool extra_languatou = false;
    [Header("该处是否有花盆或荷叶,0无1荷叶2花盆")]
    public int is_huapen = 0;
    [Header("是否为模仿植物：0原本植物 1南瓜头 2荷叶 3花盆")]
    public bool[] is_imitate = new bool[4];
    [Header("本体植物是否不睡觉（创建时把 sleep 设成 false）")]
    public bool plant_no_sleep = false;
    [Header("影子")]
    public Sprite shadow;
    [Header("影子大小")]
    public Vector3 shadow_scale = Vector3.one;
    public SpriteRenderer spr;
    public SpriteRenderer heye_spr;
    public SpriteRenderer huapen_spr;
    private MaterialPropertyBlock _propBlock;
    public Transform main;
    public Transform main_child;
    public GameObject huapen_main;
    public GameObject heye_main;
    public Transform shadow_child;
    public SpriteRenderer shadow_spr;
    public SpriteRenderer huapen_shadow_spr;
    [Header("南瓜头预览")]
    [SerializeField] private GameObject languatou_obj;
    [SerializeField] private SortingGroup languatou_group0;
    [SerializeField] private SortingGroup languatou_group1;
    [SerializeField] private SkeletonAnimation languatou_animation;
    [SerializeField] private Renderer languatou_renderer;
    [SerializeField] private Card_data languatou_card;

    public Card_data heye;
    public Card_data huapen;
    
    private string layer_id;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        transform.position = grass_script.scr_grass(grass_pos.x, grass_pos.y);
        bool has_shadow = shadow != null;
        shadow_spr.sprite = shadow;
        shadow_spr.enabled = has_shadow;
        //花盆自己的影子：shadow 有拖拽、且该格确实是花盆时才显示
        if (huapen_shadow_spr != null)
            huapen_shadow_spr.enabled = has_shadow && is_huapen == 2;
        //spr（main_child）是 0.5 缩放，影子在它下面要 ×2 才能保持原大小
        //（否则影子只有一半大，被植物本体挡住，看起来就像没显示）
        shadow_child.localScale = shadow_scale * 2f;
        var layer_num2 = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_plant_" + layer_num2.ToString();
        spr.sortingLayerName = layer_id;
        spr.sortingOrder = depth;
        if (card_data != null)
            spr.sprite = card_data.图案;
        shadow_spr.sortingLayerName = layer_id;
        shadow_spr.sortingOrder = 0;

        //南瓜头：预览不显示 spr 精灵，改显示南瓜头 spine（0/1 两部分各自设 SortingGroup，动画不动）
        //extra_languatou 为真时：原本植物 spr 照常显示，额外再显示南瓜头，南瓜头 1 部分压到原本植物上方（depth+1）
        bool is_languatou = card_data != null && card_data.植物名字 == "南瓜头";
        bool show_languatou = is_languatou || extra_languatou;
        //只关掉 spr 的图片显示（保留它的子物体 shadow）；额外南瓜头时 spr 不关
        //card_data 为空时不显示原本植物（spr）
        spr.enabled = card_data != null && !is_languatou;
        if (show_languatou)
        {
            if (languatou_obj != null)
                languatou_obj.SetActive(true);
            if (languatou_group1 != null)
            {
                languatou_group1.sortingLayerName = layer_id;
                //额外南瓜头盖在原本植物上方；原本就是南瓜头时与 spr 同层
                languatou_group1.sortingOrder = extra_languatou ? depth + 1 : depth;
            }
            if (languatou_group0 != null)
            {
                languatou_group0.sortingLayerName = layer_id;
                languatou_group0.sortingOrder = -depth;
            }
            if (languatou_animation != null)
                languatou_animation.timeScale = 0f;
        }
        else if (languatou_obj != null)
        {
            languatou_obj.SetActive(false);
        }

        switch (is_huapen)
        {
            case 1:
                huapen_main.SetActive(false);
                heye_spr.sortingLayerName = layer_id;
                heye_spr.sortingOrder = -2;
                heye_spr.sprite = heye.图案;
                break;
            case 2:
                heye_main.SetActive(false);
                huapen_spr.sortingLayerName = layer_id;
                huapen_spr.sortingOrder = -1;
                huapen_spr.sprite = huapen.图案;

                main_child.localPosition = new Vector3(0, 0.25f) + (card_data != null ? card_data.放置显示偏移 : Vector3.zero);
                break;
        }
        main.localPosition = global.terrian_set(transform.position);  
        _propBlock = new MaterialPropertyBlock();

        //模仿灰色：0原本植物 1南瓜头 2荷叶 3花盆，各自独立控制
        if (card_data != null)
            set_imitate_gray(spr, card_data, get_imitate(0));
        if (is_huapen == 1)
            set_imitate_gray(heye_spr, heye, get_imitate(2));
        if (is_huapen == 2)
            set_imitate_gray(huapen_spr, huapen, get_imitate(3));
        if (show_languatou)
            set_languatou_imitate_gray(is_languatou ? card_data : languatou_card, get_imitate(1));
    }

    //读取模仿开关（0原本植物 1南瓜头 2荷叶 3花盆）
    private bool get_imitate(int index)
    {
        return is_imitate != null && index < is_imitate.Length && is_imitate[index];
    }

    //SpriteRenderer 模仿灰色绘制（和原本植物 spr 的绘制一致）
    private void set_imitate_gray(SpriteRenderer sr, Card_data data, bool gray)
    {
        if (sr == null)
            return;
        sr.GetPropertyBlock(_propBlock);
        if (gray && data != null)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", data.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", data.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        sr.SetPropertyBlock(_propBlock);
    }

    //南瓜头 spine 的模仿灰色绘制：参考 Event_languatou(plantparent.draw_event) 的做法，
    //灰色参数设在主 MeshRenderer 上，SkeletonRenderSeparator.copyPropertyBlock 会复制到 0/1 两个 part
    private void set_languatou_imitate_gray(Card_data data, bool gray)
    {
        if (languatou_renderer == null)
            return;
        languatou_renderer.GetPropertyBlock(_propBlock);
        if (gray && data != null)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", data.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", data.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        languatou_renderer.SetPropertyBlock(_propBlock);
    }

    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        switch (is_huapen)
        {
            case 1:
                p_and_z_script.scr_plant_create(heye, transform.position, get_imitate(2));
                break;
            case 2:
                p_and_z_script.scr_plant_create(huapen, transform.position, get_imitate(3));
                break;
        }
        //卡牌本身就是南瓜头时用“南瓜头”那一位的模仿开关
        bool card_is_languatou = card_data != null && card_data.植物名字 == "南瓜头";
        //card_data 为空时不创建原本植物，只创建其他的
        if (card_data != null)
        {
            if (plant_no_sleep)
                //本体植物不睡觉：创建时把 sleep 设成 false
                p_and_z_script.scr_plant_create(card_data, transform.position, card_is_languatou ? get_imitate(1) : get_imitate(0), item => item.sleep = false);
            else
                p_and_z_script.scr_plant_create(card_data, transform.position, card_is_languatou ? get_imitate(1) : get_imitate(0));
        }
        //额外南瓜头：战斗开始后同时创建原本植物和南瓜头
        if (extra_languatou && languatou_card != null && !card_is_languatou)
            p_and_z_script.scr_plant_create(languatou_card, transform.position, get_imitate(1));
        
        Destroy(gameObject);
    }
}
