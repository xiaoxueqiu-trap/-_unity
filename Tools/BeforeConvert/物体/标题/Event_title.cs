using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using UnityEngine;
using static SaveLoad;

public class Event_title : MonoBehaviour
{
    [Header("标题音乐")]
    public AudioClip start_sound;
    [Header("标题音乐")]
    public AudioClip music;
    public Sprite bac_spr;
    public Transform bac;

    public Event_load_door[] event_load_doors;
    private float time = 0f;
    private float time2 = 0f;
    private Vector3 now_pos;
    private int is_start = 0;
    private Color title_c;
    private Color text_c;
    private Color save_text_c;
    private Transform camera_main;
    public bool is_disable = false;

    private Vector3 endPoint;
    public float totalTime = 1f; // 总运动时间
    private float elapsedTime = 0f;
    private Vector3 startPoint;

    private Transform title;
    private TMP_Text text;
    private TMP_Text text2;
    private SpriteRenderer title_renderer;

    [Header("颜色时间")]
    public float light_time = 0.1f;
    private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        List<SaveMetadata> metadatas = LoadAllMetadata();
        for (int i = 0; i < metadatas.Count; i++)
        {
            var door = event_load_doors[i];
            door.event_title = this;
            door.metadata = metadatas[i];
            door.saveSlotIndex = i;
        }
        spriteRenderer = transform.Find("light").GetComponent<SpriteRenderer>();
    }
    // Start is called before the first frame update
    void Start()
    {
        title = transform.Find("title_spr");
        text = transform.Find("start_text").GetComponent<TextMeshPro>();
        text2 = transform.Find("save_text").GetComponent<TextMeshPro>();
        save_text_c = new Color(1, 1, 1, 0);
        text2.color = save_text_c;

        title_renderer = title.GetComponent<SpriteRenderer>();
        camera_main = Camera.main.transform;
        now_pos = title.position;

        //GameWorld.Instance.music_play(music, 0.5f,1, 7.086f,0.06f);
        GameWorld.Instance.music_play(music, 0.5f, 1);
        elapsedTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime * Mathf.PI;
        title.position = now_pos + new Vector3(0, Mathf.Sin(time) * 0.1f, 0);
        switch(is_start)
        {
            case 0:
                text.color = new Color(1, 1, 1, 0.75f + Mathf.Sin(time * 1.75f) * 0.25f);
                if (Input.GetMouseButtonDown(0))
                {
                    GameWorld.Instance.sound_play(start_sound);
                    light_camera(0.2f, Color.white);
                    time2 = 0.2f;
                    is_start = 1;
                    title_c = title_renderer.color;
                    text_c = text.color;
                }
                break;
            case 1:
                time2 -= Time.deltaTime;
                if (time2 <= 0)
                {
                    time2 = 1;
                    is_start = 2;
                }
                break;
            case 2:
                if (time2 > 0)
                {
                    time2 -= Time.deltaTime * 2;
                    text.color = Color.Lerp(new Color(1, 1, 1, 0),text_c, time2);
                    title_renderer.color = Color.Lerp(new Color(1, 1, 1, 0),title_c, time2);
                }
                else
                {
                    time2 = 1;
                    text.gameObject.SetActive(false);
                    title.gameObject.SetActive(false);
                    is_start = 3;
                    startPoint = camera_main.position;
                    endPoint = camera_main.position + new Vector3(0, 6, 0);
                }
                break;
            case 3:
                float t = Mathf.Clamp01(elapsedTime / totalTime);
                if (camera_main.position != endPoint)
                {
                    elapsedTime += Time.deltaTime;
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);
                    camera_main.position = Vector3.Lerp(startPoint, endPoint, smoothT);
                }
                else
                {
                    for (int i = 0; i < event_load_doors.Length; i++)
                    {
                        var door = event_load_doors[i];
                        door.gameObject.SetActive(true);
                        door.fire = 1;
                    }
                    is_start = 4;
                }
                break;
            case 4:
                if (time2 > 0)
                {
                    time2 -= Time.deltaTime * 2;
                    text2.color = Color.Lerp(new Color(1, 1, 1, 1), save_text_c, time2);
                }
                else
                {
                    text2.color = Color.white;
                    is_start = 5;
                }
                break;
            case 5:
                if (is_disable)
                {
                    for (int i = 0; i < event_load_doors.Length; i++)
                    {
                        var door = event_load_doors[i];
                        if(door.fire < 2)
                            door.gameObject.SetActive(false);
                    }
                    text2.gameObject.SetActive(false);
                    bac.GetComponent<SpriteRenderer>().sprite = bac_spr;
                    bac.GetChild(0).gameObject.SetActive(false);
                    bac.GetChild(1).gameObject.SetActive(false);
                    is_disable = false;
                }
                break;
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
    public void light_camera(float time, Color color)
    {
        light_time = time;
        spriteRenderer.color = color;
        spriteRenderer.gameObject.SetActive(true);
    }
}
