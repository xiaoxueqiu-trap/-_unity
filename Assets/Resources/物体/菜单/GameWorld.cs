using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameWorld : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private TextAsset data_plant_data;
    [Header("背景音乐")]
    [SerializeField] private AudioClip music1;
    [SerializeField] private AudioClip music2;
    [SerializeField] private AudioClip music3;
    
    public string globalmusic;
    public AudioSource globalmusic_audiosource;
    public AudioSource globalsound_audiosource;
    public float globalmusic_volumn = 1f;
    public float globalsound_volumn = 1;
    public float globalmusic_tempvolumn = 1;
    public float globalmusic_changevolumn = 1;

    public LayerMask clickableLayer;
    private Camera cam;

    private IHoverable currentHoverTarget;  // 当前鼠标悬停的物体
    private GameObject currentHoverObject;  // 当前悬停的GameObject，用于判断是否还在同一物体上
    public static GameWorld Instance { get; private set; }

    private Dictionary<string, PlantInfo> plantDict = new();

    void Awake()
    {
        if (globalmusic_audiosource == null)
        {
            Instance = this;
            globalmusic_audiosource = GetComponent<AudioSource>();
            globalsound_audiosource = transform.GetChild(0).GetComponent<AudioSource>();
            LoadData();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void music_play(string str, float set_volume = 0.3f, float change_volumn = 1)
    {
        var music = music_select(str);
        if (music != null)
        {
            if (str != globalmusic)
            {
                globalmusic_audiosource.Stop();
                globalmusic_audiosource.clip = null;
                set_volume = Mathf.Clamp01(set_volume);
                change_volumn = Mathf.Clamp01(change_volumn);
                globalmusic_audiosource.clip = music;
                globalmusic_audiosource.volume = set_volume * globalmusic_volumn * change_volumn;
                globalmusic_tempvolumn = set_volume;
                globalmusic_changevolumn = change_volumn;
                globalmusic = str;
                globalmusic_audiosource.Play();
            }
        }
        else
        {
            globalmusic_audiosource.Stop();
            globalmusic_audiosource.clip = null;
        }
    }
    public void sound_play(AudioClip sound)
    {
        if (sound != null)
        {
            globalsound_audiosource.PlayOneShot(sound);
        }
        else
        {
            Debug.LogWarning($"音效文件未找到");
        }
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

    public AudioClip music_select(string str)
    {
        switch (str)
        {
            case "null":
                return null;
            case "main":
                return music1;
            case "diyiqi_1":
                return music2;
            case "diyiqi_2":
                return music3;
        }
        Debug.LogWarning($"音乐文件未找到");
        return null;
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
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null) return;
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
           SaveLoad.Save(); // 移动端靠这个
    }

    void OnApplicationQuit()
    {
        SaveLoad.Save(); // PC端靠这个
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
    void OnDisable()
    {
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
}
