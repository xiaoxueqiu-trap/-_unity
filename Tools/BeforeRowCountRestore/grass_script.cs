using JetBrains.Annotations;
using Spine;
using Spine.Unity;
using Spine.Unity.AttachmentTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class grass_script : MonoBehaviour
{
    // Start is called before the first frame update
    public static Vector3 scr_grass(float _x, float _y, bool is_scope = true)
    {
        if (is_scope)
        {
            _x = Mathf.Clamp(_x, 1f, 9f);
            _y = Mathf.Clamp(_y, 1f, global.fight_data.行数);
        }
        var plantx = global.grass_startx + global.grass_dx * _x;
        var planty = global.grass_starty + global.grass_dy * _y;
        var vec = new Vector3(plantx, -planty);
        return vec;
    }

    public static Vector3 scr_grass_setup(float _realx, float _realy, bool is_scope = true)
    {
        var plantx = (_realx - global.grass_startx + global.grass_dx / 2) / global.grass_dx;
        var planty = (-_realy - global.grass_starty + global.grass_dy / 2) / global.grass_dy;
        var vec = scr_grass((int)plantx, (int)planty, is_scope);
        return vec;
    }
    public static Vector3Int scr_grass_reversal(float _realx, float _realy, bool is_scope = true)
    {
        var plantx = (_realx - global.grass_startx + global.grass_dx / 2) / global.grass_dx;
        var planty = (-_realy - global.grass_starty + global.grass_dy / 2) / global.grass_dy;
        if (is_scope)
        {
            plantx = Mathf.Clamp(plantx, 1f, 9f);
            planty = Mathf.Clamp(planty, 1f, global.fight_data.行数);
        }
        var vec = new Vector3Int((int)plantx, (int)planty);
        return vec;
    }
}


