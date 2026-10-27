using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Event_main_menu_ui : MonoBehaviour
{
    public TMP_InputField playername;
    public GameObject playername_obj;
    public GameObject pause_setting;
    public GameObject pausemenu_main;
    public Event_main_menu_choose2 c2;

    [Header("…Ë÷√")]
    public Slider music_volumn_setobj;
    public GameObject music_text;
    public Slider sound_volumn_setobj;
    public GameObject sound_text;
    private TextMeshProUGUI musicvolumntext;
    private TextMeshProUGUI soundvolumntext;
    private bool is_full_screen = false;
    // Start is called before the first frame update
    void Start()
    {
        playername_obj.SetActive(false);
        musicvolumntext = music_text.GetComponent<TextMeshProUGUI>();
        soundvolumntext = sound_text.GetComponent<TextMeshProUGUI>();
    }

    public void change_name()
    {
        SaveLoad.Player_Name = playername.text;
        c2.change_name(playername.text);
        Return();
    }
    public void Return()
    {
        playername_obj.SetActive(false);
        pausemenu_main.SetActive(false);
        pause_setting.SetActive(false);
        pause_menu.game_is_pause = 0;
    }

    public void name_set()
    {
        playername.text = SaveLoad.Player_Name;
        playername_obj.SetActive(true);
        pausemenu_main.SetActive(true);
        pause_menu.game_is_pause = 2;
    }

    public void click_setting()
    {
        pausemenu_main.SetActive(true);
        pause_setting.SetActive(true);
        music_volumn_setobj.value = GameWorld.Instance.globalmusic_volumn;
        musicvolumntext.text = ((int)(music_volumn_setobj.value * 100)).ToString() + "%";
        sound_volumn_setobj.value = GameWorld.Instance.globalsound_volumn;
        soundvolumntext.text = ((int)(sound_volumn_setobj.value * 100)).ToString() + "%";
        pause_menu.game_is_pause = 2;
    }

    public void music_volumn_set()
    {
        GameWorld.Instance.globalmusic_volumn = music_volumn_setobj.value;
        GameWorld.Instance.globalmusic_audiosource.volume = GameWorld.Instance.globalmusic_tempvolumn * GameWorld.Instance.globalmusic_volumn * GameWorld.Instance.globalmusic_changevolumn;
        musicvolumntext.text = ((int)(music_volumn_setobj.value * 100)).ToString() + "%";
    }
    public void sound_volumn_set()
    {
        GameWorld.Instance.globalsound_volumn = sound_volumn_setobj.value;
        GameWorld.Instance.globalsound_audiosource.volume = GameWorld.Instance.globalsound_volumn;
        soundvolumntext.text = ((int)(sound_volumn_setobj.value * 100)).ToString() + "%";
    }

    public void full_screen()
    {
        is_full_screen = !is_full_screen;
        Screen.SetResolution(2000, 1200, is_full_screen);
    }
}
