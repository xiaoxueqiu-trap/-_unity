using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Event_zombie_death : MonoBehaviour
{
    public bool is_fuhuo;
    private MaterialPropertyBlock _propBlock;
    private SpriteRenderer SpriteRenderer;
    private Vector3 scale;
    private float alpha;

    public int zhanwei_select;
    public int zhanwei_id;
    // Start is called before the first frame update
    void Awake()
    {
        _propBlock = new MaterialPropertyBlock();
        alpha = 1;
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        scale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (is_fuhuo)
        {
            transform.localScale -= scale * 2 * Time.deltaTime;
            if (transform.localScale.y <= 0)
                Destroy(gameObject);
        }
        else
        {
            alpha -= 3 * Time.deltaTime;
            if (alpha <= 0)
                Destroy(gameObject);

            if (SpriteRenderer != null)
            {
                SpriteRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetVector("_Color", new Vector4(1,1,1,alpha));
                SpriteRenderer.SetPropertyBlock(_propBlock);
            } 
        }
    }

    public void draw_event(float r, float g, float b, bool is_mask,float mask_y, bool is_fuhuo,bool is_imitate, Vector2 color_multipal = default)
    {
        var _propBlock = new MaterialPropertyBlock();
        var _renderer = GetComponent<SpriteRenderer>();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("RedMult", r);
            _propBlock.SetFloat("GreenMult", g);
            _propBlock.SetFloat("BlueMult", b);

            //∞Î±ﬂªÊ÷∆
            if (is_mask)
            {
                _propBlock.SetFloat("_EnableClip", 1);
                _propBlock.SetFloat("_ClipBottomY", mask_y);
            }
            else
                _propBlock.SetFloat("_EnableClip", 0);

            if (is_fuhuo)
                _propBlock.SetFloat("_IsWhite", 1);

            if (is_imitate)
            {
                _propBlock.SetFloat("_isGray", 1);
                _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _propBlock.SetFloat("_Grayscale", color_multipal.x);
                _propBlock.SetFloat("GrayIntensity", color_multipal.y);
                _propBlock.SetFloat("_RValue", 0.7f);
                _propBlock.SetFloat("_GValue", 0.7f);
                _propBlock.SetFloat("_BValue", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray", 0);

            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
            return;

        global.zhanwei_remove(zhanwei_select, zhanwei_id);
    }
}
