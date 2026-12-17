using UnityEngine;

[CreateAssetMenu(fileName = "prefab_use", menuName = "prefab_use/zombie_normal_prefab_use")]
public class zombie_normal_prefab_use : ScriptableObject
{
    [Header("预制体引用")]
    public GameObject obj_boss8fuhuopartical;
    public GameObject zombie_death;
    public GameObject obj_zombieboom;
    public GameObject obj_ice_break;
    public GameObject gameover_screen;
    public GameObject obj_stuff_throw;
    public AudioClip[] la_sound;
    public AudioClip[] inwater_sound;
}
