using UnityEngine;

public class GhostCatch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.CaughtByGhost();
        }
    }
}
