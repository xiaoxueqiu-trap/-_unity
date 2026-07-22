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
using Unity.Mathematics;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms;
using UnityEngine.UIElements;

public class animation_script : MonoBehaviour
{
    public static void animation_play(Spine.AnimationState skeletonanimation, int trackindex, string animation, bool loop, float speed, float tracktime = 0)
    {
        var a = skeletonanimation.SetAnimation(trackindex, animation, loop);
        a.TimeScale = speed;
        a.TrackTime = tracktime;
    }

    public static void scr_change_ani_pic(SkeletonAnimation spanim, int serial_number, string 替换前名字, string 替换后名字, float offsetx, float offsety)
    {
        SpineAtlasAsset spineatlasasset = global.SpineAtlasAssets[serial_number];
        Atlas spatlas = spineatlasasset.GetAtlas();

        AtlasRegion atlasreg = spatlas.FindRegion(替换后名字);
        AtlasRegion newatlasreg = atlasreg.Clone();
        newatlasreg.offsetX = offsetx;
        newatlasreg.offsetY = offsety;

        RegionAttachment rweapon = newatlasreg.ToRegionAttachment(newatlasreg.name);

        Slot slot = spanim.skeleton.FindSlot(替换前名字);
        slot.Attachment = rweapon;
        //spanim.skeleton.SetSlotsToSetupPose();
    }
    //指定帧播放
    public static float scr_frame_to_time(float targetFrame, AnimationClip clip)
    {
        float frameRate = clip.frameRate;
        float targetTime = targetFrame / frameRate;
        float normalizedRewindTime = targetTime / clip.length;
        return normalizedRewindTime;
    }
}


