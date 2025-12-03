using UnityEngine;
using System.Collections.Generic;

public class TileManager : MonoBehaviour
{
    public static TileManager Instance;
    private bool isCompleted = false;

    [Header("按照顺序排列的方块")]
    public List<Tile> tiles = new List<Tile>();

    private int currentIndex = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ResetGame();
    }

    public void ResetGame()
    {
        if (isCompleted)
            return;

        currentIndex = 0;

        foreach (var tile in tiles)
        {
            tile.stepped = false;   // ← 必须重置 stepped
            tile.Hide();
        }

        tiles[0].SetAsTarget();
    }

    public void OnTileStepped(Tile tile)
    {
        // 已经踩过了 → 不再触发（非常重要）
        if (tile.stepped)
            return;

        // 必须踩到当前目标
        if (tile.index != currentIndex)
        {
            ResetGame();
            return;
        }

        // 标记为已踩
        tile.stepped = true;

        // 当前方块变金色
        tile.SetAsFinished();
        currentIndex++;

        // 完成全部
        if (currentIndex >= tiles.Count)
        {
            isCompleted = true;
            Debug.Log("图案完成！");
            return;
        }

        // 下一个方块出现
        tiles[currentIndex].SetAsTarget();
    }
}
