using UnityEngine;

public class FloorReset : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TileManager.Instance.ResetGame();
        }
    }
}
