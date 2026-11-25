using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Event_conveyorbelt : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_cardfight_conveyor_belt;

    public List<Event_cardfight_conveyor_belt> Cardfight_Conveyor_Belts = new List<Event_cardfight_conveyor_belt>();

    private SpriteMask mask;
    private float card_create_time;

    private Animator animator;
    private bool is_play = false;
    private bool is_down = false;

    public float alltime = 0.25f;
    // Start is called before the first frame update
    void Start()
    {
        if (!global.longcard)
            global.longcard = gameObject;

        mask = transform.GetChild(0).GetComponent<SpriteMask>();
        card_create_time = 0;

        animator = transform.GetChild(1).GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(global.process == 6)
        {
            if (!is_play)
            {
                is_play = true;
                animator.Play("ConveyorBelt");
            }

            if (card_create_time <= 0)
            {
                card_create_time = UnityEngine.Random.Range(4f, 5f); ;
                if (global.choose_nownum < 10)
                {
                    var a = global.instance_create(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity, "Default", 2, transform).GetComponent<Event_cardfight_conveyor_belt>();
                    SetupChildrenRenderers(a.transform);
                    Cardfight_Conveyor_Belts.Add(a);
                    a.main = this;
                    a.serial_choose_num = global.choose_nownum;
                    global.choose_nownum += 1;
                    a.card_data = global.fight_data.出场植物[UnityEngine.Random.Range(0, global.fight_data.出场植物.Length)];
                    
                }
            }
            else
                card_create_time -= Time.deltaTime;
        }

        if (!is_down)
        {
            if (transform.position.y > 0)
                transform.position -= new Vector3(0, 0.87f / alltime) * Time.deltaTime;
            else
            {
                transform.position = new Vector3(transform.position.x, 0);
                is_down = true;
            }         
        }
    }

    void SetupChildrenRenderers(Transform tra)
    {
        SpriteRenderer spriteRenderer = tra.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        // 获取所有子物体的 Renderer 组件
        Renderer[] childRenderers = tra.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in childRenderers)
        {
            // 跳过遮罩物体本身
            if (renderer.gameObject == mask) continue;

            // 为 SpriteRenderer 设置
            spriteRenderer = renderer as SpriteRenderer;
            if (spriteRenderer != null)
            {
                spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                continue;
            }

            // 为 TextMeshPro 设置（2D模式）
            TMPro.TextMeshPro tmp = renderer.GetComponent<TMPro.TextMeshPro>();
            if (tmp != null)
            {
                // 为 TextMeshPro 创建支持遮罩的材质
                SetupTMPForMask(tmp);
            }
        }
    }

    void SetupTMPForMask(TMPro.TextMeshPro tmp)
    {
        // 获取现有材质
        Material mat = tmp.fontMaterial;


        // 设置模板参数
        mat.SetInt("_Stencil", 1);
        mat.SetInt("_StencilComp", 3); // Equal
        mat.SetInt("_StencilOp", 0);   // Keep

    }
}
