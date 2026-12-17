using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zombie_obstancle : zombieparent
{
    [Header("提示文本")]
    public string tempt_text = "";
    [Header("障碍物名")]
    public string 名称;
    private void OnValidate()
    {
        allhp = hp;
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_zombie_" + layer_num.ToString();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_zombie_" + layer_num.ToString();
        if (kill != 0)
            Destroy(gameObject);
    }
}
