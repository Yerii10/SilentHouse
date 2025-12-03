using UnityEngine;
using UnityEngine.EventSystems;

public class PieceRotator : MonoBehaviour, IPointerClickHandler
{
    public Transform scenePiece; // 场景里的对应拼图

    public void OnPointerClick(PointerEventData eventData)
    {
        transform.Rotate(0, 0, 90);
        if (scenePiece != null)
            scenePiece.Rotate(0, 0, 90);
    }
}
