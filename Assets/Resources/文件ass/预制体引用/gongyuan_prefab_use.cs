using UnityEngine;

[CreateAssetMenu(fileName = "prefab_use", menuName = "prefab_use/gongyuan_prefab_use")]
public class gongyuan_prefab_use : ScriptableObject
{
    [Header("“Ù–ß")]
    public AudioClip[] meihuo_sound;
    public GameObject meihuopart;

    [Header("Ω© ¨ø– ≥“Ù–ß")]
    public AudioClip[] eat_sound;
    public AudioClip eat_over_sound;
}
