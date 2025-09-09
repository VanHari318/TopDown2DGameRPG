using UnityEngine;

public class YSort : MonoBehaviour
{
    public int sortingOffset = 0; // nếu muốn tinh chỉnh thêm

    void Update()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100) + sortingOffset;
        }
    }
}
