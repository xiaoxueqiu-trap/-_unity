using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Event_boss10baobao : MonoBehaviour
{
    public Animator  animator;
    [Header("标题音乐")]
    public AudioClip music;
    [SerializeField] private AudioClip next_room_sound;
    public Transform taxt;
    private float time = 0f;
    private float time2 = 5f;
    private Vector3 now_pos;
    private bool is_no_music = false;

    public SpriteRenderer white;
    [Header("跳转场景")]
    public int scene_id = 4;

    private int is_white = 0;
    // Start is called before the first frame update
    private void Awake()
    {
        animator.Play("baobao");
        GameWorld.Instance.music_play(music, 0.6f, 1);
        now_pos = taxt.position;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime * Mathf.PI;
        taxt.position = now_pos + new Vector3(0, Mathf.Sin(time) * 0.1f, 0);
        switch (is_white)
        {
            case 0:
                white.color -= new Color(0, 0, 0, 1) * Time.deltaTime;
                if (white.color.a <= 0)
                {
                    white.color = new Color(1, 1, 1, 0);
                    is_white++;
                }

                break;
            case 1:
                time2 -= Time.deltaTime;
                if (time2 <= 0f)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        GameWorld.Instance.sound_play(next_room_sound);
                        is_white++;
                    }
                }
                break;
            case 2:
                if (!is_no_music)
                {
                    if (GameWorld.Instance.music_volume_change(1, -1))
                    {
                        is_no_music = true;
                    }
                }
                white.color += new Color(0, 0, 0, 1) * Time.deltaTime;
                if (white.color.a >= 1)
                {
                    SceneManager.LoadScene(scene_id);
                }

                break;
        }
    }
}
