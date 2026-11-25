using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss5_event : MonoBehaviour
{
    public Event_boss5 bossparent;

    public void anim_event(int _event)
    {
        if (_event != -1)
            bossparent.event_num2 = _event;
        bossparent.anim_event();
    }
}
