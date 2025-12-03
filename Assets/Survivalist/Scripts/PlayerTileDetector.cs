using UnityEngine;

public class PlayerTileDetector : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 尝试获取玩家碰到的物体上的 Tile 脚本
        Tile tile = hit.collider.GetComponent<Tile>();
        if (tile != null)
        {
            TileManager.Instance.OnTileStepped(tile);
        }
    }
}
