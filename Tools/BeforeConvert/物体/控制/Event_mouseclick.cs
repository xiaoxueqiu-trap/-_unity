using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Event_mouseclick : MonoBehaviour, GameWorld.IClickable
{
    public interface normalobject_click
    {
        void OnClick();
    }
    public interface normalobject_onhover
    {
        void OnHoverEnter();
        void OnHoverExit();
    }
    public normalobject_click main;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;

    public void OnClick()
    {
        main.OnClick();
    }
}
