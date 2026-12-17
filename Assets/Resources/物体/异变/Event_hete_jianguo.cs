using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_hete_jianguo : heterotacticparent
{
    private float hp_rank1;
    private float hp_rank2;
    private int rank = -1;
    
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        hp_rank1 = main.phy_hp / 3 * 2;
        hp_rank2 = main.phy_hp / 3;
    }

    // Update is called once per frame
    void Update()
    {
        if (main.SkeletonAnimation != null)
        {
            if (main.phy_hp > hp_rank1 && rank != 0)
            {
                rank = 0;
                animation_script.scr_change_ani_pic(main.SkeletonAnimation, 1, "jianguo/Wallnut_body", "Wallnut_body", 50f, -50f);
            }
            else if (main.phy_hp <= hp_rank1 && main.phy_hp > hp_rank2 && rank != 1)
            {
                rank = 1;
                animation_script.scr_change_ani_pic(main.SkeletonAnimation, 1, "jianguo/Wallnut_body", "Wallnut_cracked1", 50f, -50f);
            }
            else if (main.phy_hp <= hp_rank2 && rank != 2)
            {
                rank = 2;
                animation_script.scr_change_ani_pic(main.SkeletonAnimation, 1, "jianguo/Wallnut_body", "Wallnut_cracked2", 50f, -50f);
            }
        }
    }
}
