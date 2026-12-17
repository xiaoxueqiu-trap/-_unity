using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_lawncarcreate : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private GameObject[] obj_lawncar = new GameObject[3];

    [SerializeField] private SpriteRenderer re;
    [SerializeField] private Sprite[] sprites;
    [Header("小推车类型，0草地，1屋顶,2水路")]
    public int style = 0;
    
    private Transform main;
    private bool car_start;
    public int i;
    private CharacterController cc;
    void Awake()
    {
        main = transform.GetChild(0);
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;
        car_start = false;
        cc = GetComponent<CharacterController>();
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        re.sprite =  sprites[style];
    }

    // Update is called once per frame
    void Update()
    {
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;

        if (!car_start)
        {
            if (transform.position.x < 2.53f)
                cc.Move(new Vector3(6f, 0, 0) * Time.deltaTime);
            else
            {
                transform.position = new Vector3(2.53f, transform.position.y);
                car_start = true;
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision_script.collision_all.TryGetValue(collision, out var component))
        {
            if (component is zombie_normal z)
            {
                bool is_ok = true;
                if (z is Event_kuanggong)
                {
                    if(z.die_sprite_rank != 1)
                        is_ok = false;
                }

                if (z.hp > 80 && !z.is_plant && is_ok)
                {
                    global.instance_create<UnitScript>(obj_lawncar[style], transform.position, Quaternion.identity, null, o =>
                    {
                        var sg = o.transform.GetChild(0).GetChild(0).GetComponent<SortingGroup>();
                        sg.sortingLayerName = "layer_fight_line_boss_" + i.ToString();
                    });
                    //通知战斗控制：这条路丢车了，接下来两波不刷僵尸
                    if (global.ui != null && global.ui.fightcontrol != null)
                        global.ui.fightcontrol.mower_used(i);

                    Destroy(gameObject);
                }
            }
        }
    }
}
