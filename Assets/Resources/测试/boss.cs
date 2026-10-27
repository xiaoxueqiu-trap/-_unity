using Spine.Unity;
using Spine;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private SpineSkinSwapper skinSwapper;  // Inspector 里拖进来
    SkeletonAnimation skeletonAnimation;
    private void Awake()
    {
        skeletonAnimation = transform.GetChild(1).GetComponent<SkeletonAnimation>();
        var skeleton = skeletonAnimation.Skeleton;

        var combined = new Skin("with_cloak");
        combined.AddSkin(skeleton.Data.DefaultSkin);
        combined.AddSkin(skeleton.Data.FindSkin("cloak_skin"));
        skeleton.SetSkin(combined);
        // 2. 再初始化换图
        skinSwapper.Init();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 血量低于阈值 → 状态 1（破损），否则状态 0（完好）
            skinSwapper.SetPartState("Zombie_boss_head", 1);
        }
    }
}
