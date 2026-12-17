using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_scene_music_change : MonoBehaviour
{
    [Header("出现的音乐")]
    public AudioClip music;
    [Header("音乐主要音量")]
    public float music_main_volumn = 0.3f;
    [Header("音乐初始音量")]
    public float music_first_volumn = 1f;
    [Header("是否消失")]
    public bool is_disappear = true;
    [Header("第几波出现,0为关卡末尾出,-1直接出")]
    public int flag;
    [Header("达到该波后上一个曲子多少秒后消失")]
    public float disaappear_time;
    [Header("达到该波后多少秒后出现")]
    public float appear_time;
    [Header("多少波出现，-1无限")]
    public int flag_persistent = -1;
    [Header("出现过程进行时间,-1直接出现")]
    public float appear_change_pos_alltime = 1;
    [Header("消失过程进行时间,-1直接消失")]
    public float disappear_change_pos_alltime = 1;

    private bool is_black = false;
    private bool is_unblack = false;
    private bool is_set_music = false;
    // Start is called before the first frame update
    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        if (is_disappear && !is_black)
        {
            if (((flag <= global.flag || flag <= global.wave) && flag > 0) || (flag == 0 && global.is_win > 0) || flag == -1)
            {
                disaappear_time -= Time.deltaTime;
                if (disaappear_time <= 0)
                {
                    if (GameWorld.Instance.music_volume_change(disappear_change_pos_alltime,-1))
                    {
                        is_black = true;
                    }
                }
            }
        }
        else
            is_black = true;

        if(music != null && !is_unblack && flag_persistent != -1)
        {
            if ((flag + flag_persistent <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0) || flag == -1)
            {
                appear_time -= Time.deltaTime;
                if (appear_time <= 0)
                {
                    if(!is_set_music)
                    {
                        is_set_music= true;
                        GameWorld.Instance.music_play(music, music_main_volumn, music_first_volumn);
                        is_black = true;
                        GameWorld.Instance.globalmusic_changevolumn = 0;
                    }
                    if (GameWorld.Instance.music_volume_change(appear_change_pos_alltime, 1))
                    {
                        is_unblack = true;
                    }
                }
            }
        }
        else
            is_unblack = true;

        if (is_black && is_unblack)
        {
            Destroy(gameObject);
        }
    }
}
