using UnityEngine;

public class PSBLayerController : MonoBehaviour
{

    private void Start()
    {
        // 示例：隐藏名为"Layer1"的图层
        SetLayerVisible("困惑", false);
    }

    // 控制指定图层的显隐
    public void SetLayerVisible(string layerName, bool isVisible)
    {
        // 在预制件的子对象中按名称查找
        Transform layer = transform.Find(layerName);
        if (layer != null)
        {
            SpriteRenderer sr = layer.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = isVisible;
        }
        else
        {
            Debug.LogWarning($"找不到图层: {layerName}");
        }
    }

    // 便捷方法：显示图层
    public void ShowLayer(string name) => SetLayerVisible(name, true);
    // 便捷方法：隐藏图层
    public void HideLayer(string name) => SetLayerVisible(name, false);
}