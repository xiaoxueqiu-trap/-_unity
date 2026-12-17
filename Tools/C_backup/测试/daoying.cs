using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class daoying : MonoBehaviour
{
    public SkeletonRenderTexture skeletonRenderTexture;

    void Start()
    {
        skeletonRenderTexture = GetComponent<SkeletonRenderTexture>();
        
        var a = Instantiate(skeletonRenderTexture.quad, transform.position, Quaternion.identity);
        a.transform.SetParent(transform.parent, false);
    }
}
