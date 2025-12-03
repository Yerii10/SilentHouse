using UnityEngine;
using TMPro;

public class ClockController : MonoBehaviour
{
    public Transform hourPivot;
    public Transform minutePivot;
    public TextMeshProUGUI hintText;

    public float rotateAngle = 30f;

    private bool playerInside = false;

    void Start()
    {
        if (hintText != null)
            hintText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!playerInside) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            hourPivot.Rotate(0, 0, -rotateAngle);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            minutePivot.Rotate(0, 0, -rotateAngle);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            if (hintText != null)
                hintText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            if (hintText != null)
                hintText.gameObject.SetActive(false);
        }
    }
}
