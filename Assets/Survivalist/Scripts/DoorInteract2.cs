using UnityEngine;

public class DoorInteract2 : MonoBehaviour
{
    [Header("UI 提示（共用的）")]
    public GameObject pressEText;

    [Header("门的设置")]
    public Transform door;   // 门本体

    private bool isPlayerInside = false;
    private bool isOpen = false;

    void Update()
    {
        if (isPlayerInside)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleDoor();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            pressEText.SetActive(true); // 显示提示
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            pressEText.SetActive(false); // 隐藏提示
        }
    }

    void ToggleDoor()
    {
        if (!isOpen)
        {
            door.localRotation = Quaternion.Euler(-90, -90, 0);
            isOpen = true;
        }
        else
        {
            door.localRotation = Quaternion.Euler(-90, 0, 0);
            isOpen = false;
        }
    }
}
