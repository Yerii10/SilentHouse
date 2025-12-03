using UnityEngine;
using TMPro;

public class ExitDoorHint : MonoBehaviour
{
    public TMP_Text hintText;    // 用来显示提示文字
    public bool hasUpstairsKey = false;   // 默认没有钥匙

    private bool isPlayerInside = false;

    void Start()
    {
        if (hintText != null)
            hintText.text = "";
    }

    void Update()
    {
        if (!isPlayerInside) return;

        if (!hasUpstairsKey)
        {
            hintText.text = "You need the upstairs key.";
        }
        else
        {
            hintText.text = "";
            // 这里以后你可以加开门逻辑
            // door.Rotate(...);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;

            if (!hasUpstairsKey)
            {
                hintText.text = "You need the upstairs key.";
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            hintText.text = "";
        }
    }
}
