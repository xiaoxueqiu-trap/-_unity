using System;
using Spine;
using Spine.Unity;
using UnityEngine;

[Serializable]
public class SwapPart
{
    [SpineSlot(dataField: "skeletonAnimation")]
    public string slotName;

    [SpineSkin(dataField: "skeletonAnimation", includeNone = true)]
    [Tooltip("破损图所在的皮肤名。留空则从 DefaultSkin 查找")]
    public string sourceSkinName;

    [Tooltip("各状态的附件名，下标 0 通常是完好图，也是动画关键帧引用的占位名")]
    public string[] attachmentNames;

    [HideInInspector] public int slotIndex = -1;
    [HideInInspector] public int currentState;
    //注意：用 disabled 表达，老数据里没有这个字段时默认 false（= 启用）
    [HideInInspector] public bool disabled = false;
}

[RequireComponent(typeof(SkeletonAnimation))]
public class SpineSkinSwapper : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation skeletonAnimation;
    [SerializeField] private SwapPart[] parts;

    private Skin lastAppliedSkin;
    private bool initialized;

    void Awake()
    {
        if (skeletonAnimation == null)
            skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    /// <summary>外部叠加皮肤之后调用（或靠 Start 顺序保证）。</summary>
    public void Init()
    {
        if (initialized) return;
        initialized = true;

        var skeleton = skeletonAnimation.Skeleton;

        foreach (var part in parts)
        {
            var slotData = skeleton.Data.FindSlot(part.slotName);
            if (slotData == null)
            {
                Debug.LogError($"[SpineSkinSwapper] 找不到插槽: {part.slotName}");
                continue;
            }
            part.slotIndex = slotData.Index;
            part.currentState = 0;
        }

        // 以当前皮肤（外部已叠加好的）为底，叠上各部位覆盖
        RebuildFromCurrentSkin();
    }

    void LateUpdate()
    {
        if (!initialized) return;
        // 外部换过皮肤，才重建
        if (skeletonAnimation.Skeleton.Skin != lastAppliedSkin)
            RebuildFromCurrentSkin();
    }

    public void SetPartState(string slotName, int stateIndex)
    {
        if (!initialized) return;

        var part = FindPart(slotName);
        if (part == null || part.disabled) return;
        if (stateIndex < 0 || stateIndex >= part.attachmentNames.Length) return;
        if (part.currentState == stateIndex) return;

        part.currentState = stateIndex;

        // 外部已经换过皮肤，先重建一次
        if (skeletonAnimation.Skeleton.Skin != lastAppliedSkin)
        {
            RebuildFromCurrentSkin();
            return;
        }

        // 直接改映射，不重建
        OverwritePartOnSkin(lastAppliedSkin, part);
        RefreshSlot(part);
    }

    //开关某个部位（比如没加 shuicao 皮肤时关掉水草部位）
    public void SetPartActive(string slotName, bool on)
    {
        var part = FindPart(slotName);
        if (part == null) return;
        part.disabled = !on;
    }

    public int GetPartState(string slotName)
    {
        var part = FindPart(slotName);
        return part != null ? part.currentState : -1;
    }

    private SwapPart FindPart(string slotName)
    {
        foreach (var p in parts)
            if (p.slotName == slotName) return p;
        return null;
    }

    private void OverwritePartOnSkin(Skin skin, SwapPart part)
    {
        //部位所属的皮肤没被 AddSkin 到当前皮肤时直接跳过（属于正常情况，例如普通僵尸没叠加 shuicao）
        bool is_base_skin = string.IsNullOrEmpty(part.sourceSkinName)
                            || part.sourceSkinName == "main"
                            || part.sourceSkinName == "default";
        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
            return;

        var skeleton = skeletonAnimation.Skeleton;

        Skin sourceSkin = string.IsNullOrEmpty(part.sourceSkinName)
            ? skeleton.Data.DefaultSkin
            : skeleton.Data.FindSkin(part.sourceSkinName) ?? skeleton.Data.DefaultSkin;

        string targetName = part.attachmentNames[part.currentState];
        Attachment target = sourceSkin.GetAttachment(part.slotIndex, targetName);

        //状态图在当前皮肤里不存在时退回状态 0，避免报错并保持显示
        if (target == null && part.currentState != 0)
        {
            part.currentState = 0;
            targetName = part.attachmentNames[0];
            target = sourceSkin.GetAttachment(part.slotIndex, targetName);
        }

        if (target == null)
        {
            Debug.LogError($"[SpineSkinSwapper] 找不到附件: {targetName} " +
                           $"(插槽 {part.slotName}, 皮肤 {sourceSkin.Name})");
            return;
        }

        skin.SetAttachment(part.slotIndex, part.attachmentNames[0], target);
    }

    private void RefreshSlot(SwapPart part)
    {
        var skeleton = skeletonAnimation.Skeleton;
        var slot = skeleton.FindSlot(part.slotName);
        if (slot == null || slot.Attachment == null) return;

        Attachment target = lastAppliedSkin.GetAttachment(part.slotIndex, part.attachmentNames[0]);
        if (target != null)
            slot.Attachment = target;
    }

    private void RebuildFromCurrentSkin()
    {
        var skeleton = skeletonAnimation.Skeleton;
        var baseSkin = skeleton.Skin ?? skeleton.Data.DefaultSkin;

        var newSkin = new Skin("runtime_" + GetInstanceID());
        newSkin.AddSkin(baseSkin);

        foreach (var part in parts)
        {
            if (part.slotIndex < 0 || part.disabled) continue;
            OverwritePartOnSkin(newSkin, part);
        }

        lastAppliedSkin = newSkin;
        skeleton.SetSkin(newSkin);
        skeleton.SetSlotsToSetupPose();
    }
}
