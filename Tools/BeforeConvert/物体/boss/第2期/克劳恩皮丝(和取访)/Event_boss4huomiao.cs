using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huomiao : obstancleparent
{
    public SpriteRenderer re;

    protected override void Awake()
    {
        base.Awake();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        re.sortingLayerName = layer_id;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        re.sortingLayerName = layer_id;
        boss_script.plant_kill(transform.position, transform.position);
    }
}
