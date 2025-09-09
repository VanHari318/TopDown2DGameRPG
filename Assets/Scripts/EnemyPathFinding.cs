using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyPathFinding : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    private Rigidbody2D rb;
    private Vector2 moveDir;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    //private void Start()
    //{
    //    StartCoroutine(MoveToPos());
    //}
    //private IEnumerator MoveToPos()
    //{
    //    while (true)
    //    {
            
    //        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    //        animator.SetFloat("Speed", Mathf.Abs(moveDir.x) + Mathf.Abs(moveDir.y));
    //        yield return new WaitForSeconds(1f);
    //    }
    //}
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
        animator.SetFloat("Speed", Mathf.Abs(moveDir.x) + Mathf.Abs(moveDir.y));

    }
    public void MoveTo(Vector2 targetPos)
    {
        moveDir = targetPos;
        
    }

}