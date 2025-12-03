using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject puzzleUI;        // UI 界面
    public GameObject pressQText;      // Press Q 提示

    [Header("Puzzle Pieces (Scene Objects)")]
    public Transform[] puzzlePieces;   // 场景里的九个拼图块

    private bool puzzleEnabled = false;    // 柜子是否开锁
    private bool isPlayerNearPuzzle = false;  // 是否靠近柜子
    private bool puzzleUIOpen = false; // UI 是否打开

    void Start()
    {
        puzzleUI.SetActive(false);
        pressQText.SetActive(false);
    }

    void Update()
    {
        // 必须：柜子开锁 + 玩家靠近柜子 才显示 Press Q
        if (puzzleEnabled && isPlayerNearPuzzle && !puzzleUIOpen)
        {
            pressQText.SetActive(true);
        }
        else
        {
            pressQText.SetActive(false);
        }

        // 核心条件：柜子开了 + 玩家靠近柜子 才能按 Q
        if (puzzleEnabled && isPlayerNearPuzzle && Input.GetKeyDown(KeyCode.Q))
        {
            TogglePuzzleUI();
        }
    }

    private void TogglePuzzleUI()
    {
        puzzleUIOpen = !puzzleUIOpen;
        puzzleUI.SetActive(puzzleUIOpen);

        if (puzzleUIOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void CancelPuzzleUI()
    {
        puzzleUIOpen = false;
        puzzleUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    // 柜子密码成功后调用
    public void EnablePuzzle()
    {
        puzzleEnabled = true;
    }

    // 触发器进入
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearPuzzle = true;
        }
    }

    // 触发器离开
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearPuzzle = false;
            puzzleUI.SetActive(false);
            puzzleUIOpen = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
