using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_win_click : MonoBehaviour,GameWorld.IClickable
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip win;
    
    public Event_win main;
    private BoxCollider boxcollider;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool _is_click = true;
    public int priority => _priority;
    public bool isClickable => _is_click;
    // Start is called before the first frame update
    private void Awake()
    {
        boxcollider = GetComponent<BoxCollider>();
    }
    public void OnClick()
    {
        if (main != null && boxcollider != null)
        {
            main.click = true;
            GameWorld.Instance.sound_play(win);
            main.startPoint = main.transform.position;
            if (main._rigidbody2D)
                Destroy(main._rigidbody2D);
            Destroy(boxcollider);;
        }  
    }
}
