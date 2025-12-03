using UnityEngine;
using TMPro;

public class FencePassword : MonoBehaviour
{
    [Header("Fence Movement")]
    public Transform fence;         // 围栏
    public float raiseHeight = 2f;  // 上升高度
    public float speed = 2f;        // 上升速度

    [Header("UI References")]
    public GameObject pressEText;     // 屏幕提示："Press E"
    public GameObject passwordPanel;  // 密码 UI 面板
    public TMP_InputField inputField; // 输入框

    [Header("Password Settings")]
    public string correctPassword = "123";

    private bool isPlayerInside = false;
    private bool isUnlocked = false;
    private Vector3 originalPos;
    private Vector3 targetPos;

    // --- 新增：玩家控制器，用于禁用移动 ---
    private StarterAssets.ThirdPersonController controller;

    void Start()
    {
        originalPos = fence.position;
        targetPos = originalPos + Vector3.up * raiseHeight;

        pressEText.SetActive(false);
        passwordPanel.SetActive(false);

        // 获取玩家控制器
        controller = GameObject.FindWithTag("Player").GetComponent<StarterAssets.ThirdPersonController>();
    }

    void Update()
    {
        // 显示提示按E
        if (isPlayerInside && !isUnlocked && !passwordPanel.activeSelf)
        {
            pressEText.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                ShowPasswordUI();
            }
        }
        else
        {
            pressEText.SetActive(false);
        }

        // 围栏上升动画
        if (isUnlocked)
        {
            fence.position = Vector3.MoveTowards(
                fence.position,
                targetPos,
                Time.deltaTime * speed
            );
        }
    }

    void ShowPasswordUI()
    {
        passwordPanel.SetActive(true);
        inputField.text = "";

        // 禁止角色移动
        controller.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 被 UI 的按钮调用：CheckPassword()
    public void CheckPassword()
    {
        if (inputField.text == correctPassword)
        {
            isUnlocked = true;
            passwordPanel.SetActive(false);

            // 恢复角色移动
            controller.enabled = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            inputField.text = "";  // 清空
        }
    }

    // UI 的取消按钮
    public void CancelPassword()
    {
        passwordPanel.SetActive(false);

        // 恢复角色移动
        controller.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = false;
    }
}
