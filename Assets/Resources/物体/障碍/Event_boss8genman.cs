using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss8genman : zombie_obstancle
{
    public float alltime = 3f;
    public Zombie_data zombie_data;
    public Heterotactic_data heterotactic_data;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        transform.GetComponent<SortingGroup>().sortingLayerName = layer_id;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        transform.GetComponent<SortingGroup>().sortingLayerName = layer_id;

        alltime -= Time.deltaTime;
        if(hp <= 0)
            Destroy(gameObject);

        if(alltime <= 0)
        {
            var a = grass_script.scr_grass_reversal(0, transform.position.y).y;
            p_and_z_script.scr_zombie_create(zombie_data, heterotactic_data, transform.position.x, a);
            Destroy(gameObject);
        }
    }
}
