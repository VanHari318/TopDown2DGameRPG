using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerControllerB : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private PlayerControl input;
    private Vector2 movement;
    private float interact;
    private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask InteractableLayer;

    
    private void Awake()
    {
        input = new PlayerControl();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }
    private void OnEnable()
    {
        input.Enable();
    }
    private void Update()
    {
        PlayerInput();
    }
    private void FixedUpdate()
    {
        Move();
        if(interact > 0f)
        {
            Interacted();
        }
        

    }
    private void PlayerInput()
    {
        movement = input.Movement.Move.ReadValue<Vector2>();
        interact = input.Movement.Interact.ReadValue<float>();
        //Debug.Log(interact);
    }
    private void Move()
    {
        if (movement != Vector2.zero)
        {
            Vector2 moveDirection = movement.normalized * (moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + moveDirection);
            animator.SetBool("isMoving", true);
            animator.SetFloat("moveX", movement.x);
            animator.SetFloat("moveY", movement.y);
        }
        else
        {
            Vector2 moveDirection = movement.normalized * (moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + moveDirection);
            animator.SetBool("isMoving", false);
        }

        //animator.SetFloat("Speed", runSpeed);

    }
    private void Interacted()
    {
        var faceDir = new Vector2(animator.GetFloat("moveX")*0.3f, animator.GetFloat("moveY")*0.3f);
        var interactPos = (Vector2)transform.position + faceDir;
        var collider = Physics2D.OverlapCircle(interactPos, 0.2f, InteractableLayer);
        if(collider != null)
        {
            collider.GetComponent<Interactable>()?.Interact();
        }

    }
    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        var faceDir = new Vector2(animator.GetFloat("moveX") * 0.3f, animator.GetFloat("moveY") * 0.3f);
        var interactPos = (Vector2)transform.position + faceDir;
        Gizmos.DrawWireSphere(interactPos, 0.3f);
    }
}


