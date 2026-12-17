using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_daozhong_star : MonoBehaviour
{
    [SerializeField] private AudioClip diaoluo;
    [SerializeField] private GameObject obj_boss3star;
    
    [Header("流星")]
    public float meteor_angle = 30f;          //流星下落方向与竖直方向的夹角（度）
    public float meteor_spawn_height = 3.5f;  //发射点在相机上方多高（main_camera_pos.y + 该值）
    
    [Header("掉落间隔")]
    public Vector2 down_time = new Vector2(30f, 40f);

    [Header("掉落开始和结束波次")] public Vector2Int flag;
    private float temp_time = 10f;

    // Update is called once per frame
    void Update()
    {
        if (flag.x <= global.flag)
        {
            temp_time -= Time.deltaTime;
            if (temp_time < 0)
            {
                temp_time = Random.Range(down_time.x, down_time.y);
                GameWorld.Instance.sound_play(diaoluo);
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 2);

                for (int i = 0; i < pos.Count; i++)
                {
                    //落点
                    var goal = pos[i] + global.terrian_set(pos[i]);
                    //发射点：y 在相机屏幕上方外面，x 由“与竖直方向的夹角”反推
                    float spawn_y = global.main_camera_pos.y + meteor_spawn_height;
                    float spawn_dx = Mathf.Tan(meteor_angle * Mathf.Deg2Rad) * Mathf.Abs(spawn_y - goal.y);
                    var spawn_pos = new Vector3(goal.x + spawn_dx, spawn_y, 0);

                    var a = global.instance_create_t<UnitScript>(obj_boss3star, spawn_pos, Quaternion.identity, "layer_boss", 0)
                        .GetComponent<Event_boss10star>();
                    if (a == null)
                        continue;
                    a.goal_pos = goal;
                    a.real_pos = pos[i];
                    a.change_pos_speed = 5f;
                    a.style = 0;
                    a.Start_Init();
                }
            }

            if (flag.y < global.flag)
                Destroy(gameObject);
        }
    }
}
