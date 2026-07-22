using UnityEngine;

[CreateAssetMenu(fileName = "prefab_use", menuName = "prefab_use/plant_prefab_use")]
public class plant_prefab_use : ScriptableObject
{
    [Header("预制体引用")]
    public GameObject obj_ice_break;
    public GameObject obj_plant_squash;
    public AudioClip[] squash_sound;
}
