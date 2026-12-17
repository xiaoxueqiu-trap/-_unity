using UnityEngine;

[CreateAssetMenu(fileName = "prefab_use", menuName = "prefab_use/boss_prefab_use")]
public class boss_prefab_use : ScriptableObject
{
    [Header("预制体引用")]
    public GameObject obj_boss_image;
    public GameObject obj_afterimage;
    public GameObject obj_spark_obj;
    public AudioClip dazhao;
}
