using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// 露娜萨 技能五「混乱谱章」的音波：
/// 从释放点飞向指定植物，起步透明度 0 快速变 1；穿过其它植物不受影响。
/// 命中后播 击中扩散，并给周围 3×3 的植物挂上 锁链（捆植物），持续结束后倒放。
/// </summary>
public class boss7_3bullet : boss_bullet_paret
{
    [Header("子特效")]
    public GameObject obj_fenyin;      
    public GameObject obj_texiao;       

    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        Vector2 dir = goal_pos - transform.position;
        float angle = Mathf.Atan2(-dir.y, -dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (is_throw)
        {
            var (part, _) = global.instance_create<Event_partical>(obj_texiao, real_pos, Quaternion.identity, item =>
            {
            }, o => { global.sorting_set(o, "layer_partical", 0); });
            if (part != null)
                part.Play("击中扩散");
            Vector3Int grass_pos = grass_script.scr_grass_reversal(real_pos.x, real_pos.y);
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    var pos = grass_pos + new Vector3Int(x, y, 0);
                    if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                        global.instance_create<UnitScript>(obj_fenyin, real_pos + new Vector3(global.grass_dx * x, -global.grass_dy * y), Quaternion.identity);
                }
            }
            Destroy(gameObject);
        }
    }
}
