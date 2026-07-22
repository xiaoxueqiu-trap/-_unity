using Spine;
using Spine.Unity.Examples;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_wenhao : MonoBehaviour
{
    private Spine.AnimationState spineAnimationState;
    // Start is called before the first frame update
    void Start()
    {
        spineAnimationState = GetComponent<SkeletonAnimation>().AnimationState;
        animation_script.animation_play(spineAnimationState, 0, "anim_idle", false, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);

        if (currentEntry.IsComplete)
            Destroy(gameObject);
    }
}
