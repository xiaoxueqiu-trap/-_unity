using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_lawncarcreate : MonoBehaviour
{
    [Header("?????????")]
    [SerializeField] private GameObject obj_lawncar;

    private Transform main;
    private bool car_start;
    public string layername;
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
                    global.instance_create<UnitScript>(obj_lawncar, transform.position, Quaternion.identity, null, o =>
                    {
                        global.sorting_set(o, "layer_shadow", 0);
                        var sg = o.transform.GetChild(0).GetChild(0).GetComponent<SortingGroup>();
                        sg.sortingLayerName = "layer_fight_line_boss_" + i.ToString();
                    });
                    Destroy(gameObject);
                }
            }
        }
    }
}
