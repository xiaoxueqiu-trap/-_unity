using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Event_mouseonhover : MonoBehaviour, GameWorld.IHoverable
{
    public interface normalobject_onhover
    {
        void OnHoverEnter();
        void OnHoverExit();
    }
    public normalobject_onhover main;
    [Header("鼠标优先级")]
    public int _priority = 1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;

    public void OnHoverEnter()
    {
        main.OnHoverEnter();
    }
    public void OnHoverExit()
    {
        main.OnHoverExit();
    }
}
