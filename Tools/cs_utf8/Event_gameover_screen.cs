using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Event_gameover_screen : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip death_sound;

    public Camera captureCamera;
    public SpriteRenderer targetRenderer;
    public Vector2 capturePosition; // 指定截取的世界坐标中心
    public int width = 1000;
    public int height = 600;
    public GameObject gameover_zombie;

    private int rank = 0;
    private void Awake()
    {
        // 如果未指定相机，使用主相机
        if (captureCamera == null)
            captureCamera = Camera.main;

        // 如果未指定SpriteRenderer，使用当前物体的
        if (targetRenderer == null)
            targetRenderer = GetComponent<SpriteRenderer>();

        global.ui.nomusic();
        GameWorld.Instance.sound_play(death_sound);
    }

    void Update()
    {
        if(global.process == 7)
        {
            switch (rank)
            {
                case 0:
                    GameObject[] objs = SceneManager.GetActiveScene().GetRootGameObjects();
                    foreach (GameObject obj in objs)
                    {
                        if (obj.tag == "longcard")
                        {
                            obj.SetActive(false);
                        }
                    }
                    rank += 1;
                    break;
                case 1:
                    Capture();
                    rank += 1;
                    break;
                case 2:
                    GameObject[] objs2 = SceneManager.GetActiveScene().GetRootGameObjects();
                    foreach (GameObject obj in objs2)
                    {
                        if (obj != gameObject && obj != gameover_zombie && obj.tag != "MainCamera" && obj.tag != "background" && obj.tag != "music" && obj.tag != "UI")
                        {
                            obj.SetActive(false);
                        }
                    }
                    rank += 1;
                    global.process = 8;
                    break;
            }
        }
    }
    private void Capture()
    {
        Clear();
        global.ui.windows_black_alpha_set(0);
        // 1. 记录相机原始位置并移动到目标偏移位置
        Vector3 originalPosition = captureCamera.transform.position;
        captureCamera.transform.position = new Vector3(capturePosition.x, capturePosition.y, originalPosition.z);

        // 2. 创建并设置临时 RenderTexture
        RenderTexture rt = new RenderTexture(width, height, 24);
        captureCamera.targetTexture = rt;

        // 3. 手动渲染
        captureCamera.Render();

        // 4. 读取像素到 Texture2D
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();

        // 5. 还原相机位置及清理
        captureCamera.targetTexture = null;
        RenderTexture.active = null;
        captureCamera.transform.position = originalPosition; // 移回原位
        DestroyImmediate(rt);

        // 6. 转换为 Sprite 并挂载
        Sprite newSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0f, 1f));
        targetRenderer.sprite = newSprite;

        global.ui.windows_black_alpha_set(1);
    }

    private void Clear()
    {
        if (targetRenderer != null && targetRenderer.sprite != null)
        {
            // 必须先获取 Texture，因为销毁 Sprite 后可能无法访问
            Texture2D tex = targetRenderer.sprite.texture;
            Sprite sp = targetRenderer.sprite;

            targetRenderer.sprite = null;

            // 彻底释放内存
            if (Application.isPlaying)
            {
                Destroy(tex);
                Destroy(sp);
            }
            else
            {
                DestroyImmediate(tex);
                DestroyImmediate(sp);
            }
        }
    }

    private void OnDestroy()
    {
        Clear();
    }
}
