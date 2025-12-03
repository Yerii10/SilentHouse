using UnityEngine;

public class GhostRoomTrigger : MonoBehaviour
{
    public GameObject ghost;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ghost.SetActive(true);   // 显示女鬼
            Destroy(gameObject);     // 只触发一次
        }
    }
}
