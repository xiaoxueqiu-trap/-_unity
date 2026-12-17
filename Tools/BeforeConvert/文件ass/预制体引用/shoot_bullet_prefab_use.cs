using UnityEngine;

[CreateAssetMenu(fileName = "prefab_use", menuName = "prefab_use/shoot_bullet_prefab_use")]
public class shoot_bullet_prefab_use : ScriptableObject
{
    [Header("预制体引用")]
    public AudioClip[] snd_ignite;
}
