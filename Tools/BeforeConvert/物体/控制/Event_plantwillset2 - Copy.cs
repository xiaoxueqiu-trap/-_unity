using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plantwillset2 : MonoBehaviour
{
    private MaterialPropertyBlock _propBlock;
    private void Awake()
    {
        _propBlock = new MaterialPropertyBlock();
        var sprre = GetComponent<SpriteRenderer>();
        sprre.GetPropertyBlock(_propBlock);
        _propBlock.SetVector("_Color", new Vector4(1f, 1f, 1f, 0.5f));
        // Ó¦ÓÃÐÞ¸Ä
        sprre.SetPropertyBlock(_propBlock);
    }

}
