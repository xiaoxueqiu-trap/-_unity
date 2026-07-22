using UnityEngine;
using System.Collections.Generic;
using Spine.Unity.Examples;

public class UnitAttackSystem : MonoBehaviour
{
    public SkeletonRenderTexture skeletonRenderTexture;

    void Start()
    {
        skeletonRenderTexture =transform.GetChild(0).GetComponent<SkeletonRenderTexture>();

        var a = Instantiate(skeletonRenderTexture.quad, transform.position, Quaternion.identity);
    }
}