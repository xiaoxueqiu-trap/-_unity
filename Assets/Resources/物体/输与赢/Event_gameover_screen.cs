using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Event_gameover_screen : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip death_sound;

    public GameObject gameover_zombie;

    private int rank = 0;

    private void Awake()
    {
        global.ui.nomusic();
        GameWorld.Instance.sound_play(death_sound);
    }

    void Update()
    {
        if (global.process != 7)
            return;

        switch (rank)
        {
            case 0:
                //隐藏长卡
                GameObject[] objs = SceneManager.GetActiveScene().GetRootGameObjects();
                foreach (GameObject obj in objs)
                {
                    if (obj.tag == "longcard")
                        obj.SetActive(false);
                }
                rank = 1;
                break;
            case 1:
                //不再截图/禁用：全场已经被 Time.timeScale = 0 冻结，这里直接推进到"僵尸瞬移到门口"
                global.process = 8;
                rank = 2;
                break;
        }
    }
}
