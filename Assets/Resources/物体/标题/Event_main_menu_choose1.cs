using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Event_main_menu_choose1 : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    private GameObject open;
    private GameObject close;
    private Transform close1;

    private Spine.AnimationState hand_spineAnimationState;
    public SkeletonAnimation skeletonAnimation;
    public GameObject hand_obj;
    private bool hand = false;
    private float sound_time = 1.5f;
    private bool is_sound = true;
    private float scene_time = 4f;
    private float slight_alltime = 0.2f;
    private float slight_time = 0;
    private bool temp_black = false;
    private bool slight = false;

    public Event_main_menu_ui ui;

    [Header("预制体引用")]
    [SerializeField] private AudioClip open_sound;
    [SerializeField] private AudioClip over_sound;
    [SerializeField] private AudioClip laugh_sound;
    [Header("场景")]
    public int scene_index;
    private bool is_black;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    void Start()
    {
        open = transform.Find("open").gameObject;
        close = transform.Find("close").gameObject;
        close1 = transform.Find("close1");
        
        if (skeletonAnimation != null)
            hand_spineAnimationState = skeletonAnimation.AnimationState;

        if(scene_index < 4 && scene_index != 1)
            is_black = SaveLoad.play_mod[scene_index] == false;
        else
            is_black = false;
        if (close1)
            close1.gameObject.SetActive(is_black);

        slight_time = slight_alltime;
    }

    void Update()
    {
        if(slight)
        {
            slight_time -= Time.deltaTime;
            if (slight_time <= 0)
            {
                slight_time = slight_alltime;
                close1.gameObject.SetActive(temp_black = !temp_black);
            }
        }
        if (hand)
        {
            if (is_sound)
            {
                sound_time -= Time.deltaTime;
                if (sound_time <= 0)
                {
                    GameWorld.Instance.sound_play(laugh_sound);
                    is_sound = false;
                    sound_time = 1f;
                }
            }
            scene_time -= Time.deltaTime;
            TrackEntry currentEntry = hand_spineAnimationState.GetCurrent(0);
            if (currentEntry.IsComplete && scene_time <= 0)
            {
                LoadSceneWithLoading("第一期");
                hand = false;
            }
        }
    }

    public void OnClick()
    {
        //if (is_black)
           // return;

        switch(scene_index)
        {
            case 0:
                hand = true;
                slight = true;
                hand_obj.SetActive(true);
                pause_menu.game_is_pause = 2;
                animation_script.animation_play(hand_spineAnimationState, 0, "anim_idle", false, 1);
                GameWorld.Instance.sound_play(over_sound);
                break;
            case 1:
                LoadSceneWithLoading("r_测试");
                break;
            case 2:
                LoadSceneWithLoading("第二期");
                break;
            case 3:
                LoadSceneWithLoading("第二期");
                break;
            case 4:
                ui.click_setting();
                break;
            case 5:
#if UNITY_EDITOR
                // 在Unity编辑器里：停止播放
                UnityEditor.EditorApplication.isPlaying = false;
#else
                // 在真机或打包后的程序：退出应用
                Application.Quit();
#endif
                break;
        }
        
    }

    public void OnHoverEnter()
    {
        if (open == null || close == null || is_black)
            return;

        GameWorld.Instance.sound_play(open_sound);
        open.SetActive(true);
        close.SetActive(false);
    }

    public void OnHoverExit()
    {
        if (open == null || close == null || is_black)
            return;
        open.SetActive(false);
        close.SetActive(true);
    }

    private void LoadSceneWithLoading(string sceneName)
    {
        pause_menu.game_is_pause = 2;
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        //开始异步加载
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            // 在这里更新UI进度条: asyncLoad.progress
            yield return null;
        }
    }
}
