using UnityEngine;

public class Event_boss7blood_bianse : MonoBehaviour
{
    [Header("装饰引用")]
    [SerializeField] private GameObject[] red_zhuangshi;
    [SerializeField] private GameObject[] yellow_zhuangshi;
    [SerializeField] private GameObject[] blue_zhuangshi;
    [SerializeField] private GameObject[] green_zhuangshi;

    [Header("颜色序列 (依次渐变)")]
    public Color[] fadeColors = new Color[3]
    {
        Color.red,
        Color.yellow,
        Color.cyan
    };

    [Header("Time")]
    [Tooltip("单次渐变的持续时间")]
    public float duration = 1f;

    [Tooltip("渐变完成后的停顿时间")]
    public float interval = 1.5f;

    private int currentIndex = -1;
    private float t;
    public bool waitT = false;
    private float progress;

    private bool playing = false;
    private bool waiting = true;

    private Material mat;
    public Event_boss7blood blood;

    void Awake()
    {
        mat = GetComponent<SpriteRenderer>().material;
        // 设置起点颜色和终点颜色
        mat.SetColor("_ColorA", fadeColors[0]);
        mat.SetFloat("_Progress", 0);
    }

    void Update()
    {
        if (playing)
        {
            // 1. 渐变中
            t += Time.deltaTime;
            progress = Mathf.Clamp01(t / duration);
            mat.SetFloat("_Progress", progress);

            if (t >= duration)
            {
                playing = false;

                // 渐变结束，检查是否需要进入等待
                if (currentIndex < fadeColors.Length - 1)
                {
                    waiting = true;
                    waitT = false;
                    if (blood)
                    {
                        blood.rank++;
                        blood.is_ok = true;
                    }
                }
            }
        }
        else if (waiting)
        {
            // 2. 等待中
            if (waitT)
            {
                waiting = false;

                // 更新索引
                currentIndex++;
                if (currentIndex >= fadeColors.Length - 1)
                    return;

                StartFade(); // 开始下一段渐变
            }
        }
    }

    // 启动一次渐变
    void StartFade()
    {
        switch(currentIndex)
        {
            case 0:
                for (int i = 0; i < red_zhuangshi.Length; i++)
                {
                    red_zhuangshi[i].SetActive(true);
                }
                break;
            case 1:
                for (int i = 0; i < yellow_zhuangshi.Length; i++)
                {
                    yellow_zhuangshi[i].SetActive(true);
                }
                break;
            case 2:
                for (int i = 0; i < blue_zhuangshi.Length; i++)
                {
                    blue_zhuangshi[i].SetActive(true);
                }
                break;
            case 3:
                for (int i = 0; i < green_zhuangshi.Length; i++)
                {
                    green_zhuangshi[i].SetActive(true);
                }
                break;

        }
        if (currentIndex >= fadeColors.Length - 1) return;

        // 设置起点颜色和终点颜色
        mat.SetColor("_ColorA", fadeColors[currentIndex]);
        mat.SetColor("_ColorB", fadeColors[currentIndex + 1]);

        // 重置进度
        t = 0f;
        progress = 0f;
        mat.SetFloat("_Progress", progress);

        playing = true;
    }
}
