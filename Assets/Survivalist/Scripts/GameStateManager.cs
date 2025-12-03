using UnityEngine;
using System.Collections;
using StarterAssets;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    [Header("References")]
    public Transform player;
    public Transform cageInsidePoint;
    public Transform cageOutsidePoint;
    public ThirdPersonController playerController;
    public GameObject ghost;

    public bool isGameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    public void CaughtByGhost()
    {
        if (isGameEnded) return;

        isGameEnded = true;
        StartCoroutine(CaughtSequence());
    }

    private IEnumerator CaughtSequence()
    {
        playerController.enabled = false;

        yield return new WaitForSecondsRealtime(1f);

        // 停用 CharacterController 以防回弹
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;

        // 玩家进笼子
        player.position = cageInsidePoint.position;
        player.rotation = cageInsidePoint.rotation;

        cc.enabled = true;

        // 鬼传送到笼子外
        ghost.transform.position = cageOutsidePoint.position;

        // 关键：旋转 90 度
        ghost.transform.rotation = Quaternion.Euler(
            cageOutsidePoint.eulerAngles.x,
            cageOutsidePoint.eulerAngles.y - 90f,
            cageOutsidePoint.eulerAngles.z
        );

        // 停止鬼的追逐
        GhostChase chase = ghost.GetComponent<GhostChase>();
        if (chase != null)
            chase.enabled = false;

        playerController.enabled = true;
    }
}
