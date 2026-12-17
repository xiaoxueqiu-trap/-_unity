using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class pause_menu : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private GameObject pause_button_obj;

    public static int game_is_pause = 0;
    public GameObject pausemanu_ui;
    public GameObject pausemanu_main;
    public GameObject pause_setting;
    public GameObject pause_restart;
    public GameObject pause_menuback;
    public GameObject death_obj;
    [HideInInspector] public Event_fightcontrol fightcontrol;
    [Header("设置")]
    public Slider music_volumn_setobj;
    public GameObject music_text;
    public Slider sound_volumn_setobj;
    public GameObject sound_text;
    private TextMeshProUGUI musicvolumntext;
    private TextMeshProUGUI soundvolumntext;
    private GameObject pause_button;
    private bool is_full_screen = false;
    //windows_width
    public Image[] windows_black_image;
    //提示
    public GameObject prompt;
    public TextMeshProUGUI prompt_t;
    [Header("提示持续时间")]
    public float prompt_duration = 3f;
    private float prompt_timer = 0f;

    private void Awake()
    {
        musicvolumntext = music_text.GetComponent<TextMeshProUGUI>();
        soundvolumntext = sound_text.GetComponent<TextMeshProUGUI>();
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        pausemanu_ui.SetActive(false);
        pause_button = global.instance_create<UnitScript>(pause_button_obj, global.main_camera_pos + new Vector3(-4, 3, 10), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_menu", 0); }).return_obj;
        pause_button.GetComponent<Event_pause_button>().main = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (pause_button)
        {
            if (global.process == 1 || global.process == 6)
            {
                pause_button.SetActive(true);
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    if (game_is_pause > 0)
                    {
                        Resume();
                    }
                    else
                    {
                        Pause();
                    }
                }
            }
            else
                pause_button.SetActive(false);
        }
       
        if(prompt_timer > 0)
        {
            prompt_timer -= Time.deltaTime;
        }
        else
        {
            hide_prompt();
        }
    }

    public void Pause()
    {
        pausemanu_main.SetActive(true);
        death_obj.SetActive(false);
        mainPause();
    }
    public void Resume()
    {
        pausemanu_ui.SetActive(false);
        if(Event_boss9shiting.pause_num == 0)
            GameWorld.Instance.globalmusic_audiosource.UnPause();
        mainResume();
    }

    public void Restart()
    {
        GameWorld.Instance.globalmusic_audiosource.Stop();
        GameWorld.Instance.globalmusic = null;
        mainResume();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void menuback()
    {
        GameWorld.Instance.globalmusic_audiosource.Stop();
        GameWorld.Instance.globalmusic = null;
        mainResume();
        SceneManager.LoadScene("主菜单");
    }
    public void click_setting()
    {
        pausemanu_main.SetActive(false);
        pause_setting.SetActive(true);
        music_volumn_setobj.value = GameWorld.Instance.globalmusic_volumn;
        musicvolumntext.text = ((int)(music_volumn_setobj.value * 100)).ToString() + "%";
        sound_volumn_setobj.value = GameWorld.Instance.globalsound_volumn;
        soundvolumntext.text = ((int)(sound_volumn_setobj.value * 100)).ToString() + "%";
    }
    public void back_setting()
    {
        pausemanu_main.SetActive(true);
        pause_setting.SetActive(false);
    }
    public void click_restart()
    {
        pausemanu_main.SetActive(false);
        pause_restart.SetActive(true);
    }
    public void back_restart()
    {
        pausemanu_main.SetActive(true);
        pause_restart.SetActive(false);
    }
    public void click_backmenu()
    {
        pausemanu_main.SetActive(false);
        pause_menuback.SetActive(true);
    }
    public void back_backmenu()
    {
        pausemanu_main.SetActive(true);
        pause_menuback.SetActive(false);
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
        if (fightcontrol)
        {
            fightcontrol.xiaochou_audio.volume = GameWorld.Instance.globalsound_volumn;
            fightcontrol.xiaochou_audio.volume = GameWorld.Instance.globalsound_volumn;
        }
        soundvolumntext.text = ((int)(sound_volumn_setobj.value * 100)).ToString() + "%";
    }

    public void full_screen()
    {
        is_full_screen = !is_full_screen;
        Screen.SetResolution(2000, 1200, is_full_screen);
    }
    public void windows_black_alpha_set(float alpha)
    {
        for (int i = 0; i < windows_black_image.Length; i++)
            windows_black_image[i].color = new Color(0, 0, 0, alpha);
    }
    public void show_prompt(string text)
    {
        prompt.SetActive(true);
        prompt_t.text = text;
        prompt_timer = prompt_duration;
    }

    public void hide_prompt()
    {
        prompt.SetActive(false);
    }

    public void death_set()
    {
        death_obj.SetActive(true);
        pausemanu_main.SetActive(false);
        mainPause();
    }
    public void nomusic()
    {
        GameWorld.Instance.globalmusic_audiosource.Stop();
        GameWorld.Instance.globalmusic = null;
        if (fightcontrol)
        {
            if (fightcontrol.is_kuanggong_soundplay)
                fightcontrol.kuanggong_audio.Stop();
            if (fightcontrol.is_xiaochou_soundplay)
                fightcontrol.xiaochou_audio.Stop();
            fightcontrol.gameObject.SetActive(false);
        }
    }

    private void mainResume()
    {
        if (fightcontrol)
        {
            if (fightcontrol.is_kuanggong_soundplay)
                fightcontrol.kuanggong_audio.UnPause();
            if (fightcontrol.is_xiaochou_soundplay)
                fightcontrol.xiaochou_audio.UnPause();
        }
        Time.timeScale = 1.0f;
        game_is_pause = 0;
    }

    private void mainPause()
    {
        pausemanu_ui.SetActive(true);
        pause_setting.SetActive(false);
        pause_restart.SetActive(false);
        pause_menuback.SetActive(false);
        if(Event_boss9shiting.pause_num == 0)
            GameWorld.Instance.globalmusic_audiosource.Pause();
        if (fightcontrol)
        {
            if (fightcontrol.is_kuanggong_soundplay)
                fightcontrol.kuanggong_audio.Pause();
            if (fightcontrol.is_xiaochou_soundplay)
                fightcontrol.xiaochou_audio.Pause();
        }
        Time.timeScale = 0.0f;
        game_is_pause = 2;
    }
}
