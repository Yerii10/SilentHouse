using UnityEngine;

public class GhostChase : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;

    void Update()
    {
        if (player == null) return;

        // 如果已经抓到玩家 → 停止移动
        if (GameStateManager.Instance != null && GameStateManager.Instance.isGameEnded)
            return;

        transform.LookAt(player);

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
    }
}
