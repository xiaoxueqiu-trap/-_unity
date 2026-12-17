using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss_event : MonoBehaviour
{
    public bossparent bossparent;

    public void anim_event(int _event)
    {
        if (_event != -1)
            bossparent.event_num = _event;
        bossparent.anim_event();
    }

    public void idle_anim_set()
    {
        bossparent.idle_anim_set();
    }
}
