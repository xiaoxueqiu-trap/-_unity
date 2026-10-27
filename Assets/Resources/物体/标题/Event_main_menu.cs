using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using UnityEngine;
using Spine.Unity;
using Spine;
using Unity.Entities.UniversalDelegates;
using System.Linq;

public class Event_main_menu : MonoBehaviour
{
    private static bool is_move_start = false;
    private Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;

    public GameObject playernameobj;
    public GameObject changenameobj;

    [Header("云出来时间范围")]
    public Vector2 cloud_appear_time = new Vector2(0f,8f);
    private float[] temp_time;
    private bool[] is_over;

    SkeletonAnimation skeletonAnimation;

    [Header("标题音乐")]
    public AudioClip music;

    [SpineAnimation]
    public string ani_open;

    [SpineAnimation]
    public string ani_wood;

    [SpineAnimation]
    public string ani_wood_idle;

    [SpineAnimation]
    public string ani_grass;

    [SpineAnimation]
    public string[] ani_cloud;

    private int is_start = 0;

    private Vector3[] endPoint = new Vector3[2];
    public float totalTime = 0.4f; // 总运动时间
    private float elapsedTime = 0f;
    private Vector3[] startPoint = new Vector3[2];
    private Transform camera_main;
    private void Awake()
    {
        skeletonAnimation = transform.GetChild(0).GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        playernameobj.SetActive(false);
        changenameobj.SetActive(false);
    }
    void Start()
    {
        GameWorld.Instance.music_play(music, 0.5f);
        animation_script.animation_play(spineAnimationState, 1, ani_grass, true, 0.33f);
        camera_main = Camera.main.transform;

        if (!is_move_start)
        {
            animation_script.animation_play(spineAnimationState, 0, ani_open, false, 0);
            startPoint[0] = camera_main.position;
            endPoint[0] = camera_main.position - new Vector3(0, 3.5f, 0);

            startPoint[1] = transform.position;
            endPoint[1] = transform.position + new Vector3(0, 6f, 0);
        }
        else
        {
            is_start = 1;
            camera_main.position -= new Vector3(0, 3.5f, 0);
            transform.position += new Vector3(0, 6f, 0);
            animation_script.animation_play(spineAnimationState, 0, ani_open, false, 1);
        }

        temp_time = Enumerable.Repeat(Random.Range(cloud_appear_time.x, cloud_appear_time.y), ani_cloud.Length).ToArray();
        is_over = Enumerable.Repeat(false, ani_cloud.Length).ToArray();
    }

    void Update()
    {
        switch (is_start)
        {
            case 0:
                float t = Mathf.Clamp01(elapsedTime / totalTime);
                if (camera_main.position != endPoint[0])
                {
                    elapsedTime += Time.deltaTime;
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);
                    camera_main.position = Vector3.Lerp(startPoint[0], endPoint[0], smoothT);
                    transform.position = Vector3.Lerp(startPoint[1], endPoint[1], smoothT);
                }
                else
                {
                    is_start = 1;
                    camera_main.position = endPoint[0];
                    transform.position = endPoint[1];
                    animation_script.animation_play(spineAnimationState, 0, ani_open, false, 1);
                }
                break;
            case 1:
                TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
                if (currentEntry.IsComplete)
                {
                    is_start = 2;
                    is_move_start = true;
                    animation_script.animation_play(spineAnimationState, 2, ani_wood, false, 1f);
                    playernameobj.SetActive(true);
                    changenameobj.SetActive(true);
                }
                break;
            case 2:
                TrackEntry currentEntry2 = spineAnimationState.GetCurrent(2);

                if (currentEntry2.IsComplete)
                {
                    animation_script.animation_play(spineAnimationState, 2, ani_wood_idle, true, 0.33f);
                    is_start = 3;
                }
                break;
        }

        if (is_start > 0)
        {
            for (var i = 0; i < ani_cloud.Length; i++)
            {
                if (is_over[i]) 
                    continue;

                if (temp_time[i] <= 0)
                {
                    is_over[i] = true;
                    animation_script.animation_play(spineAnimationState, 3 + i, ani_cloud[i], true, 0.05f);
                }
                else
                    temp_time[i] -= Time.deltaTime;
            }
        }
    }
}
