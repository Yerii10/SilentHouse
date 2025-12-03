using UnityEngine;
using TMPro;

public class DoorPassword : MonoBehaviour
{
    [Header("UI")]
    public GameObject passwordPanel;
    public TMP_InputField inputField;
    public GameObject pressEText;

    [Header("Door")]
    public Transform door;
    public string correctPassword = "1110";

    [Header("Player")]
    public GameObject player;

    private bool isPlayerInside = false;
    private bool isDoorOpened = false;
    private StarterAssets.ThirdPersonController playerController;

    void Start()
    {
        // 获取角色控制器（如果没拖 player，不会报错）
        if (player != null)
            playerController = player.GetComponent<StarterAssets.ThirdPersonController>();

        // 保护性关闭，避免 inspector 忘了关 panel 导致报错
        if (passwordPanel != null)
            passwordPanel.SetActive(false);

        if (pressEText != null)
            pressEText.SetActive(false);
    }

    void Update()
    {
        if (isDoorOpened) return;

        // 在触发区 & UI 关闭 → 显示按E提示
        if (isPlayerInside && (passwordPanel == null || !passwordPanel.activeSelf))
        {
            if (pressEText != null)
                pressEText.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
                OpenPasswordUI();
        }
        else
        {
            if (pressEText != null)
                pressEText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInside = false;

        if (pressEText != null) pressEText.SetActive(false);
        if (passwordPanel != null) passwordPanel.SetActive(false);

        // 恢复控制（如果控制器为空，也不会报错）
        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 清空输入框
        if (inputField != null)
            inputField.text = "";
    }

    void OpenPasswordUI()
    {
        if (passwordPanel != null)
            passwordPanel.SetActive(true);

        if (pressEText != null)
            pressEText.SetActive(false);

        // 关闭玩家控制器
        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnConfirmButton()
    {
        if (inputField == null) return;

        if (inputField.text == correctPassword)
            UnlockDoor();
        else
            inputField.text = "";
    }

    public void OnCancelButton()
    {
        ClosePasswordUI();
    }

    void ClosePasswordUI()
    {
        if (passwordPanel != null)
            passwordPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (inputField != null)
            inputField.text = "";
    }

    void UnlockDoor()
    {
        if (passwordPanel != null)
            passwordPanel.SetActive(false);

        isDoorOpened = true;

        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 检查门引用
        if (door != null)
            door.localRotation = Quaternion.Euler(-90, -90, 0);

        if (pressEText != null)
            pressEText.SetActive(false);
    }
}
