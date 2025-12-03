using UnityEngine;

public class Tile : MonoBehaviour
{
    public int index;
    public bool stepped = false;   // ← 必须加这个，防止重复触发
    private Renderer rend;

    [Header("粒子特效")]
    public GameObject fxPrefab;

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    public void SetAsTarget()
    {
        gameObject.SetActive(true);
        rend.material.color = Color.white;
    }

    public void SetAsFinished()
    {
        rend.material.color = new Color(1f, 0.84f, 0f); // gold

        if (fxPrefab != null)
        {
            Instantiate(fxPrefab, transform.position + Vector3.up * 0.1f, Quaternion.identity);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
