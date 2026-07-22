using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss4pressmoon : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;

    public int moon_alltimes;
    public int rank = 0;
    [Header("月球移动等待时间")]
    private float allt = 0.5f;
    private float t = 0f;

    public float moon_allheight = 1.5f;
    private float moon_height;

    public int moon_times;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        moon_height = moon_allheight;
        moon_times = 0;
        t = allt;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        transform.GetComponent<SortingGroup>().sortingLayerName = layer_id;
        
        transform.GetChild(0).localPosition = new Vector3(0, moon_height + 0.6f);

        if (is_throw)
        {
            switch(rank)
            {
                case 0:
                    t = allt;
                    rank += 1;
                    break;
                case 1:
                    t -= Time.deltaTime;
                    if(t < 0)
                    {
                        if(moon_height > 0)
                        {
                            moon_height -= moon_allheight * 4 * Time.deltaTime;
                        }
                        else
                        {
                            moon_height = 0;
                            global.instance_create(obj_boss4huomiao, goal_pos, Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0);
                            t = allt;
                            rank += 1;
                        }
                    }
                    break;
                case 2:
                    t -= Time.deltaTime;
                    if (t < 0)
                    {
                        if (moon_height < moon_allheight)
                        {
                            moon_height += moon_allheight * 4 * Time.deltaTime;
                        }
                        else if(moon_times < moon_alltimes - 1)
                        {
                            moon_height = moon_allheight;
                            t = allt;
                            rank += 1;
                        }
                        else
                        {
                            transform.position += new Vector3(0, moon_allheight * 4 * Time.deltaTime);
                            if(transform.position.y > 1)
                                Destroy(gameObject);
                        }
                    }
                    break;
                case 3:
                    t -= Time.deltaTime;
                    if (t < 0)
                    {
                        moon_times += 1;
                        rank = 4;
                    }
                    break;
            }
        }
    }
}
