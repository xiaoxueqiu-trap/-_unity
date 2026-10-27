using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Event_main_menu_choose3 : MonoBehaviour, GameWorld.IClickable, GameWorld.IHoverable
{
    private Spine.Skeleton skeleton;
    public Event_main_menu_ui ui;

    [Header("预制体引用")]
    [SerializeField] private AudioClip open_sound;

    public Event_main_menu main_menu;
    public Event_main_menu_choose2 main_menu_choose2;

    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    void Start()
    {
        skeleton = main_menu.skeleton;
    }

    public void OnClick()
    {
        ui.name_set();
    }

    public void OnHoverEnter()
    {
        skeleton.SetAttachment("SelectorScreen_WoodSign2", "SelectorScreen_WoodSign2_press");
        GameWorld.Instance.sound_play(open_sound);
    }

    public void OnHoverExit()
    {
        skeleton.SetAttachment("SelectorScreen_WoodSign2", "SelectorScreen_WoodSign2");
    }
}
