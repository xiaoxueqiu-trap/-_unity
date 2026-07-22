using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Event_fog_tilemap : MonoBehaviour
{
    public Tilemap fogTilemap;
    public TileBase[] fogTile; // 拖入你创建的 Tile Asset

    public int rows = 50;
    public int columns = 50;
    public Vector3Int startOffset = new Vector3Int(-25, -25, 0); // 从哪里开始铺

    [System.Serializable]
    public class light_set
    {
        public Transform tra;
        public float des;
    }
    public List<light_set> revealposdes = new List<light_set>(); // 揭开迷雾的区域，obj为中心点，des为半径
    [Header("alpha降低速度")]
    public float alphaDecreaseSpeed = 5f; // alpha降低速度

    void Start()
    {
        GenerateFog();
    }
    void GenerateFog()
    {
        if (fogTile.Length > 0)
        {
            fogTilemap.ClearAllTiles();

            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    // 计算坐标，这里可以体现你的“间隔”逻辑
                    // 注意：Tilemap 默认是紧凑的，间隔通常在 Grid 组件的 Cell Gap 里设置
                    Vector3Int pos = new Vector3Int(x, y, 0) + startOffset;
                    fogTilemap.SetTile(pos, fogTile[Random.Range(0, fogTile.Length)]);
                }
            }
        }
    }
    private void Update()
    {
        for (int x = 0; x <= fogTilemap.size.x; x++)
        {
            for (int y = 0; y <= fogTilemap.size.y; y++)
            {
                Vector3Int currentPos = new Vector3Int(x, y, 0);
                if (fogTilemap.HasTile(currentPos))
                {
                    bool shouldReveal = false;  // 标记是否应该揭开迷雾

                    // 检查所有区域
                    for (int i = 0; i < revealposdes.Count; i++)
                    {
                        Vector3 center = revealposdes[i].tra.position;
                        Vector3 currentPosnow = fogTilemap.GetCellCenterWorld(currentPos);
                        float dis = Vector3.Distance(center, currentPosnow);

                        if (dis < revealposdes[i].des)
                        {
                            shouldReveal = true;
                            break;  // 只要在任何一个区域内，就揭开迷雾，跳出检查循环
                        }
                    }

                    // 根据标记来更新透明度
                    var tileColor = fogTilemap.GetColor(currentPos);
                    if (shouldReveal)
                    {
                        // 降低透明度（揭开迷雾）
                        if (tileColor.a > 0)
                        {
                            tileColor.a = Mathf.Clamp01(tileColor.a - alphaDecreaseSpeed * Time.deltaTime);
                            fogTilemap.SetColor(currentPos, tileColor);
                        }
                    }
                    else
                    {
                        // 恢复透明度（重新隐藏）
                        if (tileColor.a < 1)
                        {
                            tileColor.a = Mathf.Clamp01(tileColor.a + alphaDecreaseSpeed * Time.deltaTime);
                            fogTilemap.SetColor(currentPos, tileColor);
                        }
                    }
                }
            }
        }
    }
}