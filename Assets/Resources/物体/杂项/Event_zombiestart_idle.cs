using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_zombiestart_idle : UnitScript,Event_mouseonhover.normalobject_onhover
{
    public Zombie_data zombie_data;
    SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    private Spine.AnimationState spineAnimationState;
    private float jump_speed = 3f;
    private float jump_a = 6f;
    private Transform spinetra;
    private float nomal_speed = 3;
    private bool is_set_skin = false;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        skeletonAnimation = SkeletonAnimation.NewSkeletonAnimationGameObject(zombie_data.spineanimation);
        spinetra = skeletonAnimation.transform;
        spinetra.SetParent(transform);
        spinetra.localPosition = Vector3.zero;
        var sortinggroup = skeletonAnimation.gameObject.AddComponent<SortingGroup>();
        sortinggroup.sortingLayerName = "layer_zombie_start";
        var order = (int)(-transform.position.y * 1000);
        sortinggroup.sortingOrder = order;
        spineAnimationState = skeletonAnimation.AnimationState;
        var skeleton = skeletonAnimation.Skeleton;

        var mouseclick = transform.Find("obj_mouseonhover");
        var m = mouseclick.GetComponent<Event_mouseonhover>();
        m.main = this;
        m._priority = order;

        var shadow = transform.Find("shadow");
        if (zombie_data.is_shadow)
        {
            shadow.localScale = zombie_data.shadow_scale;
        }
        else
        {
            Destroy(shadow.gameObject);
        }

        bool[] is_tongue = { false, true };
        string[] _idle = { "anim_idle", "anim_idle2" };
        var ani_idle = _idle[UnityEngine.Random.Range(0, _idle.Length)];
        var characterSkin = new Skin("yibian");
        var skeletonData = skeleton.Data;
        switch (zombie_data.½©Ê¬Ãû³Æ)
        {
            case "ÆÕÍ¨½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_cone1").Attachment = null;
                skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                skeleton.FindSlot("Zombie_screendoor1").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "ÆìÖÄ½©Ê¬":
                characterSkin.AddSkin(skeletonData.FindSkin("flag"));
                is_set_skin = true;
                animation_script.animation_play(spineAnimationState, 3, "anim_flag", true, 1f);
                animation_script.animation_play(spineAnimationState, 0, "anim_idle2", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_cone1").Attachment = null;
                skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                skeleton.FindSlot("Zombie_screendoor1").A = 0;
                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "Â·ÕÏ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                skeleton.FindSlot("Zombie_screendoor1").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "ÌúÍ°½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_cone1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                skeleton.FindSlot("Zombie_screendoor1").A = 0;
                skeleton.FindSlot("Zombie_innerarm_screendoor").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "ÌúÃÅ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_cone1").Attachment = null;
                skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "Â·ÕÏÌúÃÅ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "ÌúÍ°ÌúÃÅ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                skeleton.FindSlot("Zombie_cone1").Attachment = null;
                skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
                skeleton.FindSlot("Zombie_flaghand").Attachment = null;
                if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                break;
            case "ÎèÍõ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, "anim_moonwalk", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                break;
            case "±ù³µ½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, "anim_drive", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                break;
            case "ÌøÌø½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, "anim_pogo", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                break;
            case "Ð¡¹í½©Ê¬":
                animation_script.animation_play(spineAnimationState, 0, "anim_walk", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                break;
            default:
                animation_script.animation_play(spineAnimationState, 0, "anim_idle", true, Random.Range(zombie_data.idle_speed_scope.x, zombie_data.idle_speed_scope.y));
                break;
        }
        //Æ¤·ô
        Skin baseSkin = skeleton.Data.FindSkin("main"); // ÀýÈç "hero_base"
        if (baseSkin != null)
        {
            characterSkin.AddSkin(baseSkin);
            is_set_skin = true;
        }
        if(is_set_skin)
            skeleton.SetSkin(characterSkin);
    }


    // Update is called once per frame
    void Update()
    {
        if (global.process >= 6)
        {
            Destroy(gameObject);
        }
        else if (zombie_data.½©Ê¬Ãû³Æ == "ÌøÌø½©Ê¬")
        {
            if (nomal_speed < -jump_speed)
            {
                spinetra.localPosition = Vector3.zero;
                nomal_speed = jump_speed;
            }
            else
            {
                spinetra.localPosition += new Vector3(0, nomal_speed) * Time.deltaTime;
                nomal_speed -= jump_a * Time.deltaTime;
            }
        }
    }
    public void OnHoverEnter()
    {
        if (!global.¿¨ÅÆÐÅÏ¢ && !zombie_data)
            return;

        global.¿¨ÅÆÐÅÏ¢.Show(zombie_data.½©Ê¬Ãû³Æ, null, null, transform, new Vector3(0,0), new Vector3(0, 0));
    }

    public void OnHoverExit()
    {
        if (!global.¿¨ÅÆÐÅÏ¢)
            return;

        global.¿¨ÅÆÐÅÏ¢.Hide();
    }
}
