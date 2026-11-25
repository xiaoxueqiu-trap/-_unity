using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Event_pause_button : MonoBehaviour, GameWorld.IClickable
{
    public pause_menu main;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = -1;
    private bool is_click = true;
    public int priority => _priority;
    public bool isClickable => is_click;
    // Start is called before the first frame update
    private void Update()
    {
        transform.position = global.main_camera_pos + new Vector3(4, 3, 10);
    }
    // Update is called once per frame
    public void OnClick()
    {
        if (pause_menu.game_is_pause == 0)
        {
            main.Pause();
        }
    }
}
