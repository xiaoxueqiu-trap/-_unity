using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TooltipBox : UnitScript
{
    [Header("拖入UI组件")]
    public TextMeshProUGUI nameText;        // 拖入NameText
    public TextMeshProUGUI descriptionText;  // 拖入DescriptionText
    public TextMeshProUGUI warningText;  // 拖入DescriptionText
    public RectTransform panelRect;          // 拖入TooltipPanel物体

    [Header("设置")]
    public float maxWidth = 250f;      // 最大宽度

    private Camera cam;
    private Transform tra;
    private Vector3 position_offset_down;
    private Vector3 position_offset_up;
    private float width;
    private float height;

    protected override void On_Start_Init()
    {
        global.卡牌信息 = this;
        gameObject.SetActive(false); // 一开始隐藏
        cam = Camera.main;
    }
    private void LateUpdate()
    {
        if(tra)
        {
            var pos = tra.position + position_offset_down;
            if (pos.y >= -5)
            {
                var temppos = cam.WorldToScreenPoint(pos);
                var tempx = Mathf.Max(temppos.x - width, 200) + width;
                transform.position = new Vector3(tempx, temppos.y);
            }
            else
            {
                var temppos = cam.WorldToScreenPoint(tra.position + position_offset_up);
                var tempx = Mathf.Max(temppos.x - width, 200) + width;
                transform.position = new Vector3(tempx, temppos.y) + new Vector3(0, height);
            }
        }    
    }

    // 外部调用这个方法，传入名字和介绍
    public TooltipBox Show(string name, string description,string warning, Transform _tra, Vector2 _position_offset_down, Vector2 _position_offset_up)
    {
        // 5. 显示
        gameObject.SetActive(true);

        float padding = 10;
        float spacing = 3;

        float finalWidth = 0;
        float warningHeight = 0;

        if (description != null)
        {
            nameText.enabled = true;
            // 1. 设置文本
            nameText.text = name;
            descriptionText.text = description;

            // 各自算宽度
            float nameWidth = nameText.GetPreferredValues().x;
            float descWidth = descriptionText.GetPreferredValues(maxWidth, 0).x;

            if (warning != null)
            {
                warningText.enabled = true;
                // 1. 设置文本
                warningText.text = warning;

                // 各自算宽度
                float warningWidth = warningText.GetPreferredValues().x;
                finalWidth = Mathf.Min(Mathf.Max(warningWidth,Mathf.Max(nameWidth, descWidth)), maxWidth);

                // 先设置宽度
                warningText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth);

                // 强制更新网格，获取真实渲染后的行数
                warningText.ForceMeshUpdate();

                // 直接读渲染后的真实高度（不要用公式算）
                warningHeight = warningText.preferredHeight + spacing;

                warningText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
                warningText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                warningText.rectTransform.pivot = new Vector2(0.5f, 1f);
            }
            else
            {
                finalWidth = Mathf.Min(Mathf.Max(nameWidth, descWidth), maxWidth);
                warningText.enabled = false;
            }

            // 先设置宽度
            nameText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth);
            descriptionText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth);

            // 强制更新网格，获取真实渲染后的行数
            nameText.ForceMeshUpdate();
            descriptionText.ForceMeshUpdate();

            // 直接读渲染后的真实高度（不要用公式算）
            float nameHeight = nameText.preferredHeight + spacing;
            float descHeight = descriptionText.preferredHeight;

            height = nameHeight + descHeight + padding + warningHeight;
            width = (finalWidth + padding) / 2;

            nameText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            nameText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            nameText.rectTransform.pivot = new Vector2(0.5f, 1f);
            nameText.rectTransform.anchoredPosition = new Vector2(0, -padding / 2);

            descriptionText.rectTransform.anchoredPosition = new Vector2(0, -padding / 2 - nameHeight - warningHeight);

            if(warning != null)
                warningText.rectTransform.anchoredPosition = new Vector2(0, -padding / 2 - nameHeight);
        }
        else
        {
            nameText.enabled = false;
            // 1. 设置文本
            descriptionText.text = name;

            // 各自算宽度
            float nameWidth = descriptionText.GetPreferredValues().x;

            if (warning != null)
            {
                warningText.enabled = true;
                // 1. 设置文本
                warningText.text = warning;

                // 各自算宽度
                float warningWidth = warningText.GetPreferredValues().x;
                finalWidth = Mathf.Min(Mathf.Max(warningWidth, nameWidth), maxWidth);

                // 先设置宽度
                warningText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth);

                // 强制更新网格，获取真实渲染后的行数
                warningText.ForceMeshUpdate();

                // 直接读渲染后的真实高度（不要用公式算）
                warningHeight = warningText.preferredHeight + spacing;

                warningText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
                warningText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                warningText.rectTransform.pivot = new Vector2(0.5f, 1f);
            }
            else
            {
                finalWidth = Mathf.Min(nameWidth, maxWidth);
                warningText.enabled = false;
            }

            // 先设置宽度
            descriptionText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth);

            // 强制更新网格，获取真实渲染后的行数
            descriptionText.ForceMeshUpdate();

            // 直接读渲染后的真实高度（不要用公式算）
            float nameHeight = descriptionText.preferredHeight;

            height = nameHeight + warningHeight + padding;
            width = (finalWidth + padding) / 2;

            descriptionText.rectTransform.anchoredPosition = new Vector2(0, -padding / 2 - warningHeight);

            if (warning != null)
                warningText.rectTransform.anchoredPosition = new Vector2(0, -padding / 2);
        }
        descriptionText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        descriptionText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        descriptionText.rectTransform.pivot = new Vector2(0.5f, 1f);

        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, finalWidth + padding);
        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        panelRect.pivot = new Vector2(0.5f, 1f);

        tra = _tra;
        position_offset_down = _position_offset_down;
        position_offset_up = _position_offset_up;

        return this;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        tra = null;
    }
}
