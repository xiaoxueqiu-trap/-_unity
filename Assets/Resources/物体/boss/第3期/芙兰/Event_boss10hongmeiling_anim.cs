using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10hongmeiling_anim : MonoBehaviour
{
    public Event_boss10hongmeiling bossparent;

    public void anim_event(int _event)
    {
        bossparent.anim_event(_event);
    }
}
