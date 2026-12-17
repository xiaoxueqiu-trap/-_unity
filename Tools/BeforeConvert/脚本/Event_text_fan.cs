using UnityEngine;
using TMPro;

//把 TMP 文字排成扇形：每个字沿一段圆弧摆放，并跟着圆弧旋转
//挂在带 TMP_Text（TextMeshPro / TextMeshProUGUI）的物体上即可
[ExecuteAlways]
[DisallowMultipleComponent]
public class Event_text_fan : MonoBehaviour
{
    [Header("扇形参数")]
    [Tooltip("整个文字展开的总角度（度）。0 = 不弯曲，90~120 比较像扇子")]
    public float arc_angle = 90f;

    [Tooltip("圆弧半径。<= 0 时按文字总宽度自动算（字距不变）")]
    public float radius = 0f;

    [Tooltip("反过来弯（文字向上拱）")]
    public bool invert = false;

    [Tooltip("每个字是否跟着扇形旋转；关掉 = 字形保持正向，只把位置排成弧形")]
    public bool rotate_chars = false;

    [Tooltip("保持扇形整体还在原来的高度附近（上下居中）")]
    public bool keep_centered = true;

    [Tooltip("整体位移偏移")]
    public Vector3 offset = Vector3.zero;

    [Tooltip("只在运行时生效（编辑器里不预览）")]
    public bool only_runtime = false;

    private TMP_Text tmp;
    private Vector3[][] base_vertices;
    private bool is_cached;

    private void Awake()
    {
        tmp = GetComponent<TMP_Text>();
        Rebuild();
    }

    private void OnEnable()
    {
        if (tmp == null)
            tmp = GetComponent<TMP_Text>();
        is_cached = false;
        Rebuild();
    }

    private void LateUpdate()
    {
        if (tmp == null)
            return;
        if (only_runtime && !Application.isPlaying)
            return;

        if (!is_cached || tmp.havePropertiesChanged)
            Rebuild();

        Apply();
    }

    //生成原始网格，并缓存一份没被改过的顶点
    private void Rebuild()
    {
        if (tmp == null)
            return;

        tmp.ForceMeshUpdate();
        var info = tmp.textInfo;
        base_vertices = new Vector3[info.meshInfo.Length][];
        for (int i = 0; i < info.meshInfo.Length; i++)
        {
            if (info.meshInfo[i].vertices == null)
                continue;
            base_vertices[i] = (Vector3[])info.meshInfo[i].vertices.Clone();
        }
        is_cached = true;
    }

    private void Apply()
    {
        if (tmp == null || base_vertices == null)
            return;

        var info = tmp.textInfo;
        int count = info.characterCount;
        if (count <= 0)
            return;

        //1. 先算原始文字的水平范围
        float min_x = float.MaxValue;
        float max_x = float.MinValue;
        for (int i = 0; i < count; i++)
        {
            var c = info.characterInfo[i];
            if (!c.isVisible)
                continue;
            if (c.materialReferenceIndex >= base_vertices.Length)
                continue;
            var src = base_vertices[c.materialReferenceIndex];
            if (src == null)
                continue;

            int vi = c.vertexIndex;
            min_x = Mathf.Min(min_x, Mathf.Min(src[vi].x, src[vi + 2].x));
            max_x = Mathf.Max(max_x, Mathf.Max(src[vi].x, src[vi + 2].x));
        }
        if (max_x <= min_x)
            return;

        float width = max_x - min_x;
        float arc_rad = arc_angle * Mathf.Deg2Rad;
        float r = radius;
        if (r <= 0f)
            r = Mathf.Abs(arc_rad) > 0.0001f ? width / Mathf.Abs(arc_rad) : 0f;

        //扇形的拱高：把整体上下居中，免得往一边沉下去
        float dir = invert ? -1f : 1f;
        float sag = (1f - Mathf.Cos(Mathf.Abs(arc_rad) * 0.5f)) * r;
        float y_shift = keep_centered ? sag * 0.5f * dir : 0f;

        //2. 每个字按它在文字里的横向位置换算成扇形上的角度
        for (int i = 0; i < count; i++)
        {
            var c = info.characterInfo[i];
            if (!c.isVisible)
                continue;
            if (c.materialReferenceIndex >= base_vertices.Length)
                continue;
            var src = base_vertices[c.materialReferenceIndex];
            if (src == null)
                continue;

            var dst = info.meshInfo[c.materialReferenceIndex].vertices;
            int vi = c.vertexIndex;

            //字的中心（y 用基线）
            var center = new Vector3((src[vi].x + src[vi + 2].x) * 0.5f, c.baseLine, src[vi].z);

            float t = (center.x - min_x) / width;

            float px;
            float py;
            float rot;
            if (Mathf.Abs(arc_rad) < 0.0001f)
            {
                //不弯曲：保持原来的位置，只加 offset
                px = center.x;
                py = 0f;
                rot = 0f;
            }
            else
            {
                float a = (t - 0.5f) * arc_rad;

                //圆弧上的目标位置（中间在原点，两端按弧度下垂/上拱）
                px = Mathf.Sin(a) * r;
                py = (Mathf.Cos(a) - 1f) * r * dir + y_shift;

                //每个字跟着切线转（方向要去掉符号才是贴弧线的方向；rotate_chars 关掉时保持字形正向）
                rot = rotate_chars ? -a * dir : 0f;
            }

            var target = new Vector3(px, py, center.z) + offset;
            float cos = Mathf.Cos(rot);
            float sin = Mathf.Sin(rot);
            for (int k = 0; k < 4; k++)
            {
                var local = src[vi + k] - center;
                dst[vi + k] = target + new Vector3(local.x * cos - local.y * sin, local.x * sin + local.y * cos, local.z);
            }
        }

        tmp.UpdateVertexData();
    }
}
