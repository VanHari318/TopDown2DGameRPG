using UnityEngine;

public class followcam : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Transform target;
    Vector3 velocity = Vector3.zero;
    [Range(0, 1)]
    public float smoothTime;
    public Vector3 offset;
    [Header("Axis limits")]
    //public Vector2 xLimits;
    public Vector2 yLimits;
    public Vector2 xLimits;
    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Update()
    {
        Vector3 taretpos = target.position + offset;
        taretpos = new Vector3(taretpos.x, taretpos.y, -10);

        transform.position = Vector3.SmoothDamp(transform.position, taretpos, ref velocity, smoothTime);
    }

}