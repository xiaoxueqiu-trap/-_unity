using System.Collections.Generic;
using UnityEngine;

public class Event_controller : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_tombstone;
    [SerializeField] private GameObject obj_setcar;
    [SerializeField] private GameObject obj_conveyorbelt;
    [SerializeField] private GameObject obj_fightstart;
    [SerializeField] private GameObject obj_seedchooser_Background;
    [SerializeField] private GameObject obj_gameover_ui;
    [SerializeField] private AudioClip[] chomp_sound;
    [SerializeField] private Transform background;

    private Vector3 endPoint;
    public float totalTime = 3f; // 总运动时间
    private float elapsedTime = 0f;
    private Vector3 startPoint;
    private int is_view_end=0;
    private float cartime =0;
    private float gameovertime = 5;
    private SpriteRenderer spriteRenderer;
    private int chomp = 0;

    private float wait_alltime = 1;
    private float wait_time;
    private bool is_no_music = false;

    //抖动和全屏颜色
    [Header("抖动大小")]
    public Vector4 shake_amount = new Vector2(0.01f, 0.01f);
    [Header("抖动时间")]
    public float shake_time = 0.1f;
    [Header("颜色时间")]
    public float light_time = 0.1f;

    private void Awake()
    {
        global.main_camera_pos = transform.position;
        global.main_camera = this;
        spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        global.background = background;
        camera_pos_set(new Vector3(10, -3, -10));
        wait_time = wait_alltime;
    }

    void Update()
    {
        if(wait_time > 0)
        {
            wait_time -= Time.deltaTime;
            return;
        }

        if (global.process == 5)
        {
            if (!is_no_music)
            {
                if (GameWorld.Instance.music_volume_change(0.25f, -1))
                {
                    is_no_music = true;
                }
            }
        }
        // 计算标准化时间(0到1之间)
        float t = Mathf.Clamp01(elapsedTime / totalTime);
        if (global.main_camera_pos != endPoint)
        {
            elapsedTime += Time.unscaledDeltaTime;   //进家冻结后镜头仍然要能动
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            global.main_camera_pos = Vector3.Lerp(startPoint, endPoint, smoothT);
        }
        else 
        {
            switch (is_view_end)
            {
                case 0:
                    switch(global.fight_data.本关模式)
                    {
                        case Fight_data.mood.传送带:
                            wait_time = wait_alltime;
                            global.process = 3;
                            break;
                        case Fight_data.mood.自选:
                            global.instance_create<UnitScript>(obj_seedchooser_Background, new Vector3(6, -6, 0), Quaternion.identity, null, o => { global.sorting_set(o, "layer_longcard", 1); });
                            break;
                    }
                    is_view_end = 1;
                    break;
                case 2:
                    switch (global.fight_data.本关模式)
                    {
                        case Fight_data.mood.传送带:
                            global.instance_create<UnitScript>(obj_conveyorbelt, global.main_camera_pos +  new Vector3(-4f+1.2f,3+ 0.87f, 10), Quaternion.identity, null, o => { global.sorting_set(o, "layer_longcard2", 0); });
                            break;
                    }
                    is_view_end = 3;
                    global.process = 4;
                    if(global.fight_data.是否有小推车)
                        global.instance_create<UnitScript>(obj_setcar, global.main_camera_pos, Quaternion.identity, o => { global.sorting_set(o, "layer_ui", 0); });
                    //雾气
                    if (global.fog != null)
                    {
                        global.fog.main_pos = new Vector3(global.fight_data.雾气x位置 + global.main_camera_pos.x, -6, 0);
                        global.fog.change_pos_speed = 6f;
                        global.fog.end_pos = global.fog.main_pos;
                    }
                    //墓碑
                    if(global.fight_data.墓碑出现类型 != -2 && global.fight_data.初始墓碑数量 > 0)
                    {
                        var bengi_num = global.fight_data.初始墓碑数量;
                        List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(5, global.本关行数), bengi_num,1);
                        for (int i = 0; i < pos.Count; i++)
                        {
                            var pos2 = grass_script.scr_grass_reversal(pos[i].x, pos[i].y);
                            global.instance_create<Event_tombstone>(obj_tombstone, pos[i], Quaternion.identity,
                                item => { item.pos = new Vector2Int(pos2.x, pos2.y); });
                            //墓碑生成：需要吞噬者的数量 +1
                            global.tombstone_num += 1;
                        }
                    }
                    break;
                case 4:
                    if (gameovertime > 0)
                    {
                        gameovertime -= Time.unscaledDeltaTime;   //冻结时死亡倒计时照常走
                        if (gameovertime < 1 && chomp == 0)
                        {
                            GameWorld.Instance.sound_play(chomp_sound[UnityEngine.Random.Range(0, chomp_sound.Length)]);
                            chomp++;
                        }
                        if (gameovertime < 0.5f && chomp == 1)
                        {
                            GameWorld.Instance.sound_play(chomp_sound[UnityEngine.Random.Range(0, chomp_sound.Length)]);
                            chomp++;
                        }
                    }
                    else
                    {
                        is_view_end = 5;
                        global.instance_create<UnitScript>(obj_gameover_ui, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, null, o => { global.sorting_set(o, "layer_ui", 0); });
                    }
                       
                    break;
            }
        }

        switch (global.process)
        {
            case 3:
                if (is_view_end == 1)
                {
                    camera_pos_set(new Vector3(6.2f, -3, -10));
                    is_view_end = 2;
                }
                break;
            case 4:
                if (cartime > 0.5f)
                {
                    global.process = 5;
                    global.instance_create<UnitScript>(obj_fightstart, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, null, o => { global.sorting_set(o, "layer_ui", 0); });
                }
                else
                    cartime += Time.deltaTime;
                break;
            case 9:
                if (is_view_end == 3)
                {
                    camera_pos_set(new Vector3(4f, -3, -10));
                    is_view_end = 4;
                }
                break;
        }
        //抖动和全屏颜色
        if (shake_time > 0)
        {
            shake_time -= Time.deltaTime;
            var shake_x = UnityEngine.Random.Range(-shake_amount.x, shake_amount.y);
            var shake_y = UnityEngine.Random.Range(-shake_amount.z, shake_amount.w);
            transform.position = global.main_camera_pos + new Vector3(shake_x, shake_y);
        }
        else
        {
            transform.position = global.main_camera_pos;
        }

        if (light_time > 0)
        {
            if (spriteRenderer.color.a > 0)
            {
                spriteRenderer.color -= new Color(0, 0, 0, 1 / light_time) * Time.deltaTime;
            }
            else
            {
                light_time = 0;
                spriteRenderer.gameObject.SetActive(false);
            }
        }
    }
    public void camera_pos_set(Vector3 pos)
    {
        startPoint = global.main_camera_pos;
        elapsedTime = 0f;
        endPoint = pos;
    }
    public void shake_camera(float time, Vector4 amount)
    {
        shake_time = time;
        shake_amount = amount;
    }
    public void light_camera(float time,Color color)
    {
        light_time = time;
        spriteRenderer.color = color;
        spriteRenderer.gameObject.SetActive(true);
    }
}
