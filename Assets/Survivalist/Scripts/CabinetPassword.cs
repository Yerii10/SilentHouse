using UnityEngine;
using TMPro;

public class CabinetPassword : MonoBehaviour
{
    [Header("UI")]
    public GameObject passwordPanel;
    public TMP_InputField inputField;
    public TextMeshProUGUI hintText;
    public GameObject pressEText;

    [Header("Cabinet Doors")]
    public Transform leftDoor;
    public Transform rightDoor;

    [Header("Password")]
    public string correctPassword = "203";

    private bool isPlayerInside = false;
    private bool isCabinetOpened = false;

    private StarterAssets.ThirdPersonController playerController;

    void Start()
    {
        playerController = GameObject.FindWithTag("Player")
            .GetComponent<StarterAssets.ThirdPersonController>();

        passwordPanel.SetActive(false);
        pressEText.SetActive(false);
    }

    void Update()
    {
        // 柜子开了 → 永远不显示 E
        if (isCabinetOpened)
        {
            pressEText.SetActive(false);
            return;
        }

        // 玩家在触发区 + 密码界面没打开 → 显示 E
        if (isPlayerInside && !passwordPanel.activeSelf)
        {
            pressEText.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                pressEText.SetActive(false);
                OpenPasswordUI();
            }
        }
        else
        {
            pressEText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;

            pressEText.SetActive(false);
            passwordPanel.SetActive(false);

            playerController.enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OpenPasswordUI()
    {
        passwordPanel.SetActive(true);

        playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        inputField.text = "";
        hintText.text = "Correct digits: 0 / 3";
    }

    public void OnConfirmButton()
    {
        string input = inputField.text;

        if (input == correctPassword)
        {
            UnlockCabinet();
        }
        else
        {
            ShowHint(input);
        }
    }

    public void OnCancelButton()
    {
        ClosePasswordUI();
    }

    void ClosePasswordUI()
    {
        passwordPanel.SetActive(false);
        playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        inputField.text = "";
        hintText.text = "";
    }

    void ShowHint(string input)
    {
        int correctCount = 0;

        for (int i = 0; i < correctPassword.Length && i < input.Length; i++)
        {
            if (correctPassword[i] == input[i])
                correctCount++;
        }

        hintText.text = $"Correct digits: {correctCount} / 3";
    }

    void UnlockCabinet()
    {
        passwordPanel.SetActive(false);
        isCabinetOpened = true;

        playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        leftDoor.localRotation = Quaternion.Euler(-90, -90, 0);
        rightDoor.localRotation = Quaternion.Euler(-90, -90, 0);

        PuzzleManager pm = FindObjectOfType<PuzzleManager>();
        if (pm != null)
        {
            pm.EnablePuzzle();
        }
    }
}
