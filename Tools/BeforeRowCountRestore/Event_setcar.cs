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
            global.instance_create<UnitScript>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity, null, o =>
            {
                o.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sortingLayerName = "layer_fight_line_plant_" + i.ToString();
                o.transform.GetComponent<Event_lawncarcreate>().i = i;
            });
            i += 1;
            if (i <= global.fight_data.行数)
                time = 0.1f;
            else
                Destroy(gameObject);
        }
    }
}
