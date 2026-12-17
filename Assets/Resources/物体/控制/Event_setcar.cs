using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_setcar : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_lawncarcreate;

    private float time = 0.1f;
    private int i = 1;
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if(time < 0)
        {
            var grassy = grass_script.scr_grass(0,i).y;
            //按这条路的 line_style 决定小推车类型：0草地 / 1屋顶 / 2水路
            var style = 0;
            if (global.terrain != null && global.terrain.terrain_infos != null &&
                i - 1 >= 0 && i - 1 < global.terrain.terrain_infos.Length)
                style = global.terrain.terrain_infos[i - 1].line_style;

            global.instance_create<Event_lawncarcreate>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity, null, o =>
            {
                o.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sortingLayerName = "layer_fight_line_plant_" + i.ToString();
                var create = o.transform.GetComponent<Event_lawncarcreate>();
                create.i = i;
                create.style = style;
            });
            i += 1;
            if (i <= global.本关行数)
                time = 0.1f;
            else
                Destroy(gameObject);
        }
    }
}
