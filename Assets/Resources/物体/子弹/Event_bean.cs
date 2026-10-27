using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_bean : shootbulletparent
{
    [Header("‘§÷∆ÃÂ“˝”√")]
    [SerializeField] private GameObject obj_bullet_effect;
    [SerializeField] private GameObject obj_ice_bullet_effect;
    [SerializeField] private AudioClip[] snd_splat;
    [SerializeField] private AudioClip snd_frozen;

    HashSet<Collider> currentFrame = new();
    HashSet<Collider> lastFrame = new();
    List<Collider> currentColliders = new List<Collider>();

    [Header("◊”µØ—’…´")]
    public Color color = Color.white;

    [Header("◊”µØµ»º∂:-1±˘∂π£¨0Õ„∂π£¨1ª∂π£¨2∫Ïª∂π")]
    public int bullet_rank = 0;

    private GameObject[] bullet_list = new GameObject[3];
    private Transform bullet_part;
    private void Awake()
    {
        main = transform.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        spriteRenderer = main.GetChild(2).GetComponent<SpriteRenderer>();
        bullet_list[0] = main.GetChild(0).gameObject;
        bullet_part = bullet_list[0].transform.GetChild(0);
        bullet_list[1] = main.GetChild(1).gameObject;
        bullet_list[2] = main.GetChild(2).gameObject;

        shadow_transform = transform.Find("shadow");
    }
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        bullet_set(bullet_rank);
        if (shadow_transform.localPosition.y >= main.localPosition.y)
        {
            bullet_hit();
            Destroy(gameObject);
            return;
        }
        bullet_rot_set(bullet_rank);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (shadow_transform.localPosition.y >= main.localPosition.y)
        {
            bullet_hit();
            Destroy(gameObject);
            return;
        }

        var count = Physics.OverlapBoxNonAlloc(transform.position, new Vector3(0.2f, 0.1f, 0), _buffer, Quaternion.identity, layer_mask);
        // 1. ËÆ∞ÂΩïÂΩìÂâçÂ∏?
        currentFrame.Clear();
        for(int i = 0; i < count; i++)
            currentFrame.Add(_buffer[i]);

        // 2. ÊâæÊñ∞ËøõÂÖ•ÁöÑÔºàÂΩìÂâçÊúâÔºå‰∏ä‰∏ÄÂ∏ßÊ≤°ÊúâÔºâ
        foreach (var col in currentFrame)
        {
            if (!lastFrame.Contains(col))
            {
                if (collision_script.collision_all.TryGetValue(col, out var component))
                {
                    var dis = dy - component.terrain.y;
                    if (((dis < component.be_throw_setting.y + 0.25f || is_fly > 0 || is_fly_bullet) && dis > 0) || is_track)
                    {
                        if (component is Event_huojushuzhuang huojushuzhuang)
                        {
                            if (bullet_rank < 2)
                            {
                                bullet_rank += 1;
                                bullet_set(bullet_rank);
                            }
                        }
                        else
                        {
                            if (component is plantparent p)
                            {
                                //0Â≠êÂºπÔº?ÂïÉÈ£üÊàñÊäïÊé∑Ôºå2ÁÅ∞ÁÉ¨
                                if (p.is_plant != is_plant && (p.is_fly == is_fly || is_fly_bullet) && p.unhit_rank <= 0 && !p.is_delete_this)
                                {
                                    bullet_hit(component);
                                    penetrate -= 1;
                                }
                            }
                            else if (component is zombieparent z)
                            {
                                //0Áõ¥Á∫øÔº?ÊäïÊé∑Ôº?ÁÅ∞ÁÉ¨
                                if (z.is_plant != is_plant && (z.is_fly == is_fly || is_fly_bullet) && z.unhit_rank <= 0)
                                {
                                    switch (bullet_rank)
                                    {
                                        case -1:
                                            hurt_cal(atk, component,2,c =>
                                            {
                                                if (c.cool <= 0)
                                                    GameWorld.Instance.sound_play(snd_frozen);
                                                c.cool = 8;
                                            });

                                            if (is_no_sound)
                                            {
                                                GameWorld.Instance.sound_play(snd_splat[UnityEngine.Random.Range(0, snd_splat.Length)]);
                                            }
                                            if(!is_def)
                                                death_partical(component);
                                            break;
                                        case 0:
                                            hurt_cal(atk, component, 2);
                                            if (is_no_sound)
                                            {
                                                GameWorld.Instance.sound_play(snd_splat[UnityEngine.Random.Range(0, snd_splat.Length)]);
                                            }
                                            if (!is_def)
                                                death_partical(component);
                                            break;
                                        case 1:
                                            hurt_cal(atk * 2, component,1);
                                            if (is_no_sound)
                                            {
                                                GameWorld.Instance.sound_play(shoot_Bullet_Prefab_Use.snd_ignite[UnityEngine.Random.Range(0, shoot_Bullet_Prefab_Use.snd_ignite.Length)]);
                                            }
                                            if (!is_def)
                                                death_partical(component);
                                            break;
                                        case 2:
                                            hurt_cal(atk * 4, component,1);
                                            if (is_no_sound)
                                            {
                                                GameWorld.Instance.sound_play(shoot_Bullet_Prefab_Use.snd_ignite[UnityEngine.Random.Range(0, shoot_Bullet_Prefab_Use.snd_ignite.Length)]);
                                            }
                                            if (!is_def)
                                                death_partical(component);
                                            break;
                                    }
                                    penetrate -= 1;
                                }
                            }

                            if (penetrate <= -1)
                            {
                                Destroy(gameObject);
                                return;
                            }
                        }
                    }
                }
                //¥´ÀÕ√≈
                else if(Event_portal.portal_all.TryGetValue(col, out var component2))
                {
                    currentColliders.Add(component2.other_portal.this_collider);
                    transform.position = component2.other_portal.transform.position;
                }
            }
        }

        bullet_rot_set(bullet_rank);

        for (int i = 0; i < currentColliders.Count; i++)
            currentFrame.Add(currentColliders[i]);
        currentColliders.Clear();
        // 4. ‰∫§Êç¢ÔºöÂΩìÂâçÂ∏ßÂèòÊàê‰∏ã‰∏ÄÂ∏ßÁöÑ‚Äú‰∏ä‰∏ÄÂ∏ß‚Ä?
        var temp = lastFrame;
        lastFrame = currentFrame;
        currentFrame = temp;
    }

    private void bullet_set(int rank)
    {
        spriteRenderer.color = Color.white;
        for (int i = 0; i < bullet_list.Length; i++) 
        {
            bullet_list[i].gameObject.SetActive(false);
        }
        switch (bullet_rank)
        {
            case -1:
                bullet_list[0].gameObject.SetActive(true);
                break;
            case 0:
                bullet_list[1].gameObject.SetActive(true);
                break;
            case 1:
                bullet_list[2].gameObject.SetActive(true);
                break;
            case 2:
                bullet_list[2].gameObject.SetActive(true);
                spriteRenderer.color = color;
                break;
        }
    }

    private void bullet_rot_set(int rank)
    {
        switch (bullet_rank)
        {
            case -1:
                var _new_angle = rotation_set(1);
                if (is_left_move)
                {
                    main.rotation = Quaternion.AngleAxis(_new_angle - 180, Vector3.forward);
                    if(!is_fu)
                    {
                        is_fu = true;
                        main.localScale = Vector3.Scale(main.localScale,new Vector3(-1,1,1));
                        bullet_part.localScale = Vector3.Scale(main.localScale, new Vector3(-1, 1, 1));
                    }
                }
                else
                {
                    main.rotation = Quaternion.AngleAxis(_new_angle, Vector3.forward);
                    if (is_fu)
                    {
                        is_fu = false;
                        main.localScale = Vector3.Scale(main.localScale, new Vector3(-1, 1, 1));
                        bullet_part.localScale = Vector3.Scale(main.localScale, new Vector3(-1, 1, 1));
                    }
                }
                break;
            case 0:
                main.rotation = Quaternion.Euler(Vector3.zero);
                main.localScale = Vector3.one;
                break;
            case 1:
            case 2:
                var _new_angle2 = rotation_set(1);
                if (is_left_move)
                {
                    main.rotation = Quaternion.AngleAxis(_new_angle2 - 180, Vector3.forward);
                    if (!is_fu)
                    {
                        is_fu = true;
                        main.localScale = Vector3.Scale(main.localScale, new Vector3(-1, 1, 1));
                    }
                }
                else
                {
                    main.rotation = Quaternion.AngleAxis(_new_angle2, Vector3.forward);
                    if (is_fu)
                    {
                        is_fu = false;
                        main.localScale = Vector3.Scale(main.localScale, new Vector3(-1, 1, 1));
                    }
                }
                break;
        }
    }

    private void death_partical(gongyuan_parent obj = null)
    {
        var pos = main.position;
        var _layer_id = layer_id;
        var _layer_num = 0;
        if (obj)
        {
            pos = obj.bullet_get_pos_offset + obj.view_pos;
        }
        var d = new Vector3(UnityEngine.Random.Range(-0.07f, 0.07f), UnityEngine.Random.Range(-0.07f, 0.07f));

        switch (bullet_rank)
        {
            case -1:
                global.instance_create(obj_ice_bullet_effect, pos + d, Quaternion.identity, _layer_id, _layer_num);
                break;
            case 0:
                global.instance_create(obj_bullet_effect, pos + d, Quaternion.identity, _layer_id, _layer_num);
                break;
            case 1:
            case 2:
                var a = global.instance_create(global.obj_partical, pos + d, Quaternion.identity, _layer_id, _layer_num).GetComponent<Event_partical>();
                a.anim_name = "ªµØª";
                a.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
                break;
        }
    }

    private void bullet_hit(gongyuan_parent component = null)
    {
        switch (bullet_rank)
        {
            case -1:
                if (component)
                {
                    p_and_z_script.scr_hurt_calculate(atk, component, obj_self, 0, 0);
                    if (component.cool <= 0)
                        GameWorld.Instance.sound_play(snd_frozen);
                    component.cool = 8;
                }
                GameWorld.Instance.sound_play(snd_splat[UnityEngine.Random.Range(0, snd_splat.Length)]);
                death_partical(component);
                break;
            case 0:
                if (component)
                {
                    p_and_z_script.scr_hurt_calculate(atk, component, obj_self, 0, 0);
                }
                GameWorld.Instance.sound_play(snd_splat[UnityEngine.Random.Range(0, snd_splat.Length)]);
                death_partical(component);
                break;
            case 1:
                if (component)
                {
                    p_and_z_script.scr_hurt_calculate(atk * 2, component, obj_self, 0, 0);
                }
                GameWorld.Instance.sound_play(shoot_Bullet_Prefab_Use.snd_ignite[UnityEngine.Random.Range(0, shoot_Bullet_Prefab_Use.snd_ignite.Length)]);
                death_partical(component);
                break;
            case 2:
                if (component)
                {
                    p_and_z_script.scr_hurt_calculate(atk * 4, component, obj_self, 0, 0);
                }
                GameWorld.Instance.sound_play(shoot_Bullet_Prefab_Use.snd_ignite[UnityEngine.Random.Range(0, shoot_Bullet_Prefab_Use.snd_ignite.Length)]);
                death_partical(component);
                break;
        }
    }
}
