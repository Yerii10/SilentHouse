using UnityEngine;

public class PuzzlePiece : MonoBehaviour
{
    private float currRotation = 0f;

    private void OnMouseDown()
    {
        currRotation += 90f;
        currRotation %= 360f;

        transform.localEulerAngles = new Vector3(0, 0, currRotation);
    }
}
