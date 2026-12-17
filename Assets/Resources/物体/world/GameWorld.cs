using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWorld : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private TextAsset data_plant_data;

    public float timerAccumulator = 0;
    public AudioClip globalmusic;
    public AudioSource globalmusic_audiosource;
    public AudioSource globalsound_audiosource;
    //额外音效发声器：优先级 20 / 40（globalsound_audiosource 是优先级 60 的原发声器）
    public AudioSource sound_20_audiosource;
    public AudioSource sound_40_audiosource;
    private float globalmusic_jumptime = -1f;
    private float globalmusic_endtime_des = 0.06f;
    public float globalmusic_volumn = 1f;
    public float globalsound_volumn = 1f;
    public float globalmusic_tempvolumn = 1f;
    public float globalmusic_changevolumn = 1f;

    public LayerMask clickableLayer;
    private Camera cam;

    private IHoverable currentHoverTarget;  // 当前鼠标悬停的物体
    private GameObject currentHoverObject;  // 当前悬停的GameObject，用于判断是否还在同一物体上
    public static GameWorld Instance;

    private Dictionary<string, PlantInfo> plantDict = new();

    void Awake()
    {
        if (globalmusic_audiosource == null)
        {
            Instance = this;
            globalmusic_audiosource = GetComponent<AudioSource>();
            if (globalsound_audiosource == null)
                globalsound_audiosource = transform.GetChild(0).GetComponent<AudioSource>();
            if (sound_20_audiosource == null)
            {
                var t20 = transform.Find("sound_20");
                if (t20 != null) sound_20_audiosource = t20.GetComponent<AudioSource>();
            }
            if (sound_40_audiosource == null)
            {
                var t40 = transform.Find("sound_40");
                if (t40 != null) sound_40_audiosource = t40.GetComponent<AudioSource>();
            }
            sound_volume_apply();
            LoadData();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void music_play(AudioClip music, float set_volume = 0.3f, float change_volumn = 1,float jump_end_to_start = -1,float endtime_des = 0.05f)
    {
        if (music != null)
        {
            if (music != globalmusic)
            {
                globalmusic_audiosource.Stop();
                globalmusic_audiosource.clip = null;
                set_volume = Mathf.Clamp01(set_volume);
                change_volumn = Mathf.Clamp01(change_volumn);
                globalmusic_audiosource.clip = music;
                globalmusic_audiosource.volume = set_volume * globalmusic_volumn * change_volumn;
                globalmusic_tempvolumn = set_volume;
                globalmusic_changevolumn = change_volumn;
                globalmusic = music;
                globalmusic_jumptime = jump_end_to_start;
                globalmusic_endtime_des = endtime_des;
                globalmusic_audiosource.Play();
            }
        }
        else
        {
            globalmusic_audiosource.Stop();
            globalmusic_audiosource.clip = null;
        }
    }
    //播放音效：sound_rank 指定用哪个优先级的音效发声器 0=优先级20，1=优先级40(默认)，2=优先级60
    public static void sound_play(AudioClip sound, int sound_rank = 1)
    {
        if (sound == null)
        {
            Debug.LogWarning($"音效文件未找到");
            return;
        }
        if (Instance == null)
            return;

        AudioSource audiosource;
        switch (sound_rank)
        {
            case 0:
                audiosource = Instance.sound_20_audiosource;
                break;
            case 2:
                audiosource = Instance.globalsound_audiosource;
                break;
            default:
                audiosource = Instance.sound_40_audiosource;
                break;
        }
        if (audiosource == null)
            audiosource = Instance.globalsound_audiosource;
        if (audiosource != null)
            audiosource.PlayOneShot(sound);
    }
    //把当前音效音量同步到三个音效发声器
    public void sound_volume_apply()
    {
        if (sound_20_audiosource != null) sound_20_audiosource.volume = globalsound_volumn;
        if (sound_40_audiosource != null) sound_40_audiosource.volume = globalsound_volumn;
        if (globalsound_audiosource != null) globalsound_audiosource.volume = globalsound_volumn;
        if (Event_fightcontrol.instance != null)
            Event_fightcontrol.instance.sound_volume_apply();
    }
    public bool music_volume_change(float time, int sign)
    {
        if (sign > 0)
        {
            if (time <= 0)
                globalmusic_changevolumn = 1;
            else
                globalmusic_changevolumn += 1 / time * Time.deltaTime;

            if (globalmusic_changevolumn >= 1)
            {
                globalmusic_changevolumn = 1;
                globalmusic_audiosource.volume = globalmusic_tempvolumn * globalmusic_volumn * globalmusic_changevolumn;
                return true;
            }
        }
        else
        {
            if (time <= 0)
                globalmusic_changevolumn = 0;
            else
                globalmusic_changevolumn -= 1 / time * Time.deltaTime;

            if (globalmusic_changevolumn <= 0)
            {
                globalmusic_changevolumn = 0;
                globalmusic_audiosource.volume = 0;
                return true;
            }
        }
        globalmusic_audiosource.volume = globalmusic_tempvolumn * globalmusic_volumn * globalmusic_changevolumn;
        return false;
    }

    //bgm播放到指定秒后触发true,注意触发后就不要再调用这个函数了
    public bool bgm_point_set_event(float time)
    {
        if (globalmusic_audiosource == null || !globalmusic_audiosource.isPlaying) 
            return false;
        if (globalmusic_audiosource.time >= time)
            Debug.Log(globalmusic_audiosource.time);
        return globalmusic_audiosource.time >= time;
    }
    //点击
    private void LoadData()
    {
        TextAsset jsonFile = data_plant_data;
        PlantDataList dataList = JsonUtility.FromJson<PlantDataList>(jsonFile.text);

        foreach (var plant in dataList.plants)
        {
            plantDict[plant.id] = plant;
        }
    }

    public PlantInfo GetPlant(string id)
    {
        if (plantDict.TryGetValue(id, out PlantInfo info))
            return info;

        Debug.LogWarning($"找不到植物: {id}");
        return null;
    }
    public string GetDescription(string id) => GetPlant(id)?.description ?? "无介绍";

    private void Start()
    {
        cam = Camera.main;
    }
    void Update()
    {
        /*
        //循环bgm
        if (globalmusic_jumptime >= 0)
        {
            if (globalmusic_audiosource.isPlaying && globalmusic_audiosource.time >= globalmusic_audiosource.clip.length - globalmusic_endtime_des)
            {
                globalmusic_audiosource.time = globalmusic_jumptime;
            }
        }
        */
        //时间流逝
        if (SaveLoad.Save_Level != -1) 
        {
            timerAccumulator += Time.deltaTime;
        }
        //点击
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null)
            {
                return;
            }
        }

        if (global.is_click == 0 && pause_menu.game_is_pause != 2)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity, clickableLayer);

            // ========== 处理悬停 ==========
            if (hits.Length == 0)
            {
                ExitCurrentHover();
            }
            else
            {
                var bestHit = hits
                    .Select(hit => new
                    {
                        hit,
                        prioritizable = hit.collider.GetComponent<IPrioritizable>(),
                        hoverable = hit.collider.GetComponent<IHoverable>(),
                        clickable = hit.collider.GetComponent<IClickable>()
                    })
                    .Where(x => x.prioritizable != null && x.prioritizable.isClickable)
                    .OrderByDescending(x => x.prioritizable.priority)
                    .FirstOrDefault();

                if (bestHit == null)
                {
                    ExitCurrentHover();
                }
                else
                {
                    GameObject hitObject = bestHit.hit.collider.gameObject;

                    // 悬停切换
                    if (currentHoverObject != hitObject && bestHit.hoverable != null)
                    {
                        // 退出旧物体
                        if (currentHoverTarget != null)
                        {
                            currentHoverTarget.OnHoverExit();
                        }

                        // 进入新物体
                        currentHoverTarget = bestHit.hoverable;  // 存 IHoverable（可能为null）
                        currentHoverObject = hitObject;
                        bestHit.hoverable?.OnHoverEnter();       // 安全调用
                    }

                    // ========== 处理点击 ==========
                    if (Input.GetMouseButtonDown(0))
                    {
                        if (bestHit.clickable != null)
                        {
                            bestHit.clickable.OnClick();
                        }
                    }

                    // ========== 处理右键：一次性卡片双击删除 ==========
                    if (Input.GetMouseButtonDown(1) && bestHit.clickable is cardfightparent right_card)
                    {
                        right_card.OnRightClick();
                    }
                }
            }
        }
        else
        {
            ExitCurrentHover();
        }
    }
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) 
           SaveLoad.SaveGame(); // 移动端靠这个
    }

    void OnApplicationQuit()
    {
        SaveLoad.SaveGame(); // PC端靠这个
    }

    void ExitCurrentHover()
    {
        if (currentHoverTarget != null)
        {
            currentHoverTarget.OnHoverExit();
            currentHoverTarget = null;
            currentHoverObject = null;
        }
    }

    /// <summary>
    /// 物体销毁或场景切换时清理悬停状态
    /// </summary>
    /// 
    void OnEnable()
    {
        // 订阅场景加载完成事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        // 取消订阅，防止内存泄漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
        ExitCurrentHover();
    }

    // ========== 接口定义 ==========
    public interface IPrioritizable
    {
        int priority { get; }
        bool isClickable { get; } 
    }

    // 点击接口继承优先级
    public interface IClickable : IPrioritizable
    {
        void OnClick();
    }

    // 悬停接口也继承优先级
    public interface IHoverable : IPrioritizable
    {
        void OnHoverEnter();
        void OnHoverExit();
    }

    // 每当场景加载完成时自动调用
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        pause_menu.game_is_pause = 0;
    }
}
