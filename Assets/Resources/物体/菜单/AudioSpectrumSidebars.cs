using UnityEngine;
using UnityEngine.UI;

public class AudioSpectrumSidebars : UnitScript
{
    private AudioSource audioSource;

    [Header("美术资源 (你的长条发光图)")]
    public Sprite barSprite; 

    [Header("布局与尺寸")]
    public int barsPerSide = 50;        
    public float barSpacing = 4f;       
    [Tooltip("最长能伸多长")]
    public float maxBarLength = 300f;   
    [Tooltip("最短长度（必须大于你切图左右边界之和，否则九宫格会变形！）")]
    public float minBarLength = 50f;    

    [Header("位置偏移微调")]
    public float leftOffsetX = 0f;
    public float rightOffsetX = 0f;

    [Header("灵敏度与平滑")]
    public float sensitivity = 200f;    
    [Tooltip("条上涨的速度，越小越平滑")]
    public float attackSpeed = 10f;     
    [Tooltip("条回落的速度，越小越柔和")]
    public float fallSpeed = 4f;        

    [Header("频率范围 (Hz)")]
    public float minFreq = 40f;
    public float maxFreq = 16000f;
    public int fftSize = 1024;          

    [Header("固定颜色")]
    public Color barColor = new Color(0.2f, 0.8f, 1.5f, 1f); // 这里的颜色可以随意调

    private Image[] leftImages, rightImages;
    private RectTransform[] leftRects, rightRects;
    private float[] spectrum;
    private float[] barValues;
    private float[] freqEdges;          
    private int sampleRate;
    private int binCount;
    private float actualBarHeight;

    protected override void On_Start_Init()
    {
        if (GameWorld.Instance != null)
            audioSource = GameWorld.Instance.globalmusic_audiosource;
        
        if (audioSource == null)
        {
            Debug.LogError("找不到音频源！请检查 GameWorld.Instance.globalmusic_audiosource");
            return;
        }

        if (barSprite == null)
        {
            Debug.LogError("请在 Inspector 中给 barSprite 赋值你的发光贴图！");
            return;
        }

        sampleRate = AudioSettings.outputSampleRate;
        binCount = fftSize / 2;
        spectrum   = new float[fftSize];
        barValues  = new float[barsPerSide]; // 用于平滑
        freqEdges  = new float[barsPerSide + 1];

        BuildFrequencyEdges();
        BuildBars();
    }

    void BuildFrequencyEdges()
    {
        float logMin = Mathf.Log10(minFreq);
        float logMax = Mathf.Log10(maxFreq);
        for (int i = 0; i <= barsPerSide; i++)
        {
            float t = i / (float)barsPerSide;
            freqEdges[i] = Mathf.Pow(10f, Mathf.Lerp(logMin, logMax, t));
        }
    }

    void BuildBars()
    {
        RectTransform parentRect = GetComponent<RectTransform>();
        float totalHeight = parentRect.rect.height; 
        if (totalHeight <= 0) totalHeight = Screen.height; 

        actualBarHeight = (totalHeight / barsPerSide) - barSpacing;

        leftImages = new Image[barsPerSide];
        rightImages = new Image[barsPerSide];
        leftRects = new RectTransform[barsPerSide];
        rightRects = new RectTransform[barsPerSide];

        for (int i = 0; i < barsPerSide; i++)
        {
            float yPos = i * (totalHeight / barsPerSide) + (actualBarHeight / 2f);
            
            leftRects[i] = CreateSingleBar(parentRect, true, yPos, leftOffsetX);
            leftImages[i] = leftRects[i].GetComponent<Image>();

            rightRects[i] = CreateSingleBar(parentRect, false, yPos, rightOffsetX);
            rightImages[i] = rightRects[i].GetComponent<Image>();
        }
    }

    RectTransform CreateSingleBar(RectTransform parent, bool isLeft, float yPos, float xOffset)
    {
        GameObject barGO = new GameObject("Bar", typeof(RectTransform), typeof(Image));
        RectTransform rt = barGO.GetComponent<RectTransform>();
        rt.SetParent(parent, false);

        rt.anchorMin = new Vector2(isLeft ? 0f : 1f, 0f); 
        rt.anchorMax = new Vector2(isLeft ? 0f : 1f, 0f);
        rt.pivot = new Vector2(isLeft ? 0f : 1f, 0.5f);
        
        rt.anchoredPosition = new Vector2(xOffset, yPos);
        rt.sizeDelta = new Vector2(minBarLength, actualBarHeight); 

        Image img = barGO.GetComponent<Image>();
        img.sprite = barSprite; 
        img.color = barColor; // 固定颜色
        img.type = Image.Type.Sliced;
        img.raycastTarget = false;

        return rt;
    }

    void Update()
    {
        if (audioSource == null || !audioSource.isPlaying) return;

        audioSource.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);

        for (int i = 0; i < barsPerSide; i++)
        {
            float target = Mathf.Clamp01(SampleBand(freqEdges[i], freqEdges[i + 1]) * sensitivity);

            // 恢复平滑逻辑
            if (target > barValues[i])
                barValues[i] = Mathf.Lerp(barValues[i], target, Time.deltaTime * attackSpeed);
            else
                barValues[i] = Mathf.Lerp(barValues[i], target, Time.deltaTime * fallSpeed);

            float currentLength = Mathf.Lerp(minBarLength, maxBarLength, barValues[i]);

            // 更新长度，颜色保持固定（不需要每帧重新赋值，在 CreateSingleBar 时已经设好了）
            leftRects[i].sizeDelta = new Vector2(currentLength, actualBarHeight);
            rightRects[i].sizeDelta = new Vector2(currentLength, actualBarHeight);
        }
    }

    float SampleBand(float fLow, float fHigh)
    {
        float nyquist = sampleRate * 0.5f;
        float binRes  = nyquist / binCount;
        int i0 = Mathf.Clamp(Mathf.FloorToInt(fLow  / binRes), 1, binCount - 1);
        int i1 = Mathf.Clamp(Mathf.CeilToInt (fHigh / binRes), i0 + 1, binCount);
        float sum = 0f;
        for (int i = i0; i < i1; i++) sum += spectrum[i];
        return sum / (i1 - i0);
    }
}