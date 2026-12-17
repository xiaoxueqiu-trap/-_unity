using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_seedchooser_button : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    [Header("音效引用")]
    [SerializeField] private AudioClip[] snd_tap;

    private Transform _light;
    private SpriteRenderer sr;
    public GameObject seedbank;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    void Start()
    {
        var ims = GetComponent<SpriteRenderer>();
        var ims2 = transform.GetChild(0).GetComponent<SpriteRenderer>();
        _light = transform.GetChild(0);
        sr = _light.GetComponent<SpriteRenderer>();
        sr.enabled = false;
        ims2.sortingLayerName = ims.sortingLayerName; // 替换为你的排序图层名
        ims2.sortingOrder = ims.sortingOrder + 1; // 替换为你想要的层级顺序
    }

    // Update is called once per frame
    void Update()
    {
        if(global.process == 2)
            if (transform.position.y < -6)
                Destroy(gameObject);

        if (!global.imitate_choose)
        {
            is_click = true;
        }
        else
        {
            is_click = false;
        }
    }

    public void OnClick()
    {
        if (global.process == 1 && !global.ischoose)
        {
            global.process = 2;
            global.卡牌信息.Hide();
            GameWorld.Instance.sound_play(snd_tap[UnityEngine.Random.Range(0, snd_tap.Length)]);
            seedbank.GetComponent<SortingGroup>().sortingLayerName = "layer_longcard2";
        }
    }

    public void OnHoverEnter()
    {
        if (sr)
            sr.enabled = true;
    }

    public void OnHoverExit()
    {
        if(sr)
            sr.enabled = false;
    }

}
