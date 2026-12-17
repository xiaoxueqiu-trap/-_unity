using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static SaveLoad;

public class Event_load_door : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("标题音乐")]
    public AudioClip music;
    [Header("预制体引用")]
    [SerializeField] private AudioClip open_sound;
    [Header("预制体引用")]
    [SerializeField] private AudioClip chuan_sound;

    private float _time = 0f;
    private Vector3 now_pos;
    private float random_set;
    private float random_rot;
    private float rot_a = 360f;
    private float rot_speed = 0;
    public Event_title event_title;
    private bool is_no_music = false;

    public int fire = 0;
    private float fly = 1f;
    private Vector3 now_rot;
    private Vector3 end_rot;
    private Vector3 now_scale;
    public Global_data global_data;
    public SaveMetadata metadata;
    public int saveSlotIndex = 0; // 0, 1, 2 对应三个存档
    private GameObject open;
    private GameObject close;
    private bool is_get = false;
    private SpriteRenderer spr;

    private TMP_Text plant_num;
    private TMP_Text time;
    private TMP_Text playername;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    void Awake()    
    {
        open = transform.Find("open").gameObject;
        close = transform.Find("close").gameObject;

        plant_num = transform.Find("plant_num").GetComponent<TextMeshPro>();
        playername = transform.Find("playername").GetComponent<TextMeshPro>();
        time = transform.Find("time").GetComponent<TextMeshPro>();
        spr = open.GetComponent<SpriteRenderer>();
        transform.localScale = Vector3.one * 0.01f;
        now_scale = transform.localScale;
        now_rot = transform.localEulerAngles;
        now_pos = transform.position;
        random_set = Random.Range(0.4f, 0.6f);
        random_rot = Random.Range(0,2);
        if(random_rot == 0)
        {
            end_rot = new Vector3(0, 0, 360);
        }
        else
        {
            end_rot = new Vector3(0, 0, -360);
        }
    }
    void Update()
    {
        if (fire < 2)
        {
            _time += Time.deltaTime * Mathf.PI * random_set;
            transform.position = now_pos + new Vector3(0, Mathf.Sin(_time) * 0.05f, 0);
        }
        else
        {
            if (!is_no_music)
            {
                if (GameWorld.Instance.music_volume_change(1, -1))
                {
                    is_no_music = true;
                }
            }

            if (random_rot == 0)
            {
                transform.localEulerAngles += new Vector3(0, 0, rot_speed) * Time.deltaTime;
                if (rot_speed < 360)
                {
                    rot_speed += rot_a * Time.deltaTime;
                }
                else
                {
                    rot_speed = 360;
                }
            }
            else
            {
                transform.localEulerAngles -= new Vector3(0, 0, rot_speed) * Time.deltaTime;
                if (rot_speed < 360)
                {
                    rot_speed += rot_a * Time.deltaTime;
                }
                else
                {
                    rot_speed = 360;
                }
            }
        }

        switch(fire)
        {
            case 1:
                if (fly > 0)
                {
                    fly -= Time.deltaTime * 2;
                    transform.localScale = Vector3.Lerp(Vector3.one, now_scale, fly);
                    transform.localEulerAngles = Vector3.Lerp(end_rot, now_rot, fly);
                }
                else
                {
                    fly = 1;
                    transform.localScale = Vector3.one;
                    transform.localEulerAngles = Vector3.zero;
                    fire = 0;
                }
                break;
            case 2:
                if (fly > 0)
                {
                    fly -= Time.deltaTime;
                    transform.position = Vector3.Lerp(new Vector3(3.55f,3f), now_pos, fly);
                    transform.localScale = Vector3.Lerp(Vector3.one * 15, now_scale, fly);
                }
                else
                {
                    transform.position = new Vector3(3.55f, 3f);
                    transform.localScale = Vector3.one * 15;
                    fire = 3;
                    event_title.is_disable = true;
                    _time = 0.5f;
                }
                break;
            case 3:
                _time -= Time.deltaTime;
                if (_time <= 0)
                {
                    GameWorld.Instance.music_play(music, 0.5f);
                    fire = 4;
                }
                break;
            case 4:
                spr.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
                if(spr.color.a <= 0)
                    SceneManager.LoadScene("主菜单");
                break;
        }

        if (!is_get)
        {
            is_get = true;
            
            if (metadata != null)
            {
                plant_num.text = "获得植物数量:" + metadata.plant_num.ToString();
                playername.text = metadata.playername;
                time.text = "游玩时间:" + time_calculate((int)metadata.lastSaveTime);
            }
            else
            {
                plant_num.text = "获得植物数量:---";
                playername.text = "无";
                time.text = "游玩时间:---";
            }
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    public void OnClick()
    {
        if(Save_Level == -1)
        {
            GameWorld.Instance.sound_play(chuan_sound);
            open.SetActive(true);
            close.SetActive(false);
            fire = 2;
            GetComponent<SortingGroup>().sortingOrder = 100;
            random_rot = Random.Range(0, 2);
            now_pos = transform.position;
            now_scale = transform.localScale;
            LoadFullData(saveSlotIndex, global_data);
        }
    }

    public void OnHoverEnter()
    {
        if (Save_Level == -1)
        {
            GameWorld.Instance.sound_play(open_sound);
            open.SetActive(true);
            close.SetActive(false);
        }
    }

    public void OnHoverExit()
    {
        if (Save_Level == -1)
        {
            open.SetActive(false);
            close.SetActive(true);
        }
    }
    private string time_calculate(int totalSeconds)
    {
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}
