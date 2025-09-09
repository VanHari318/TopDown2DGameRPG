using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    public int sceneIndex;
    private PlayerControl control;
    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private string spritePath = "Sprites/MainCharacter/Image/MainCharacter";
    private int spriteIndex = 0;
    private Sprite[] sprites;
    private Sword sword;
    private void Awake()
    {
        control = new PlayerControl();
        rb = GetComponent<Rigidbody2D>();
        //animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sprites = Resources.LoadAll<Sprite>(spritePath);
        sword = GetComponentInChildren<Sword>();
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
    }
    private void OnEnable()
    {
        control.Enable();
    }
    private void Update()
    {
        PlayerInput();
    }
    private void FixedUpdate()
    {
        Move();
        FaceCharToMouse();
    }
    private void PlayerInput()
    {
        movement = control.Movement.Move.ReadValue<Vector2>();
    }
    private void Move()
    {
        Vector2 moveDirection = movement.normalized * (moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + moveDirection);
        float runSpeed = Mathf.Abs(movement.x) + Mathf.Abs(movement.y);
        //animator.SetFloat("Speed", runSpeed);

    }
    private void FaceCharToMouse()
    {
        Vector3 mousepos = Mouse.current.position.ReadValue(); 

        Vector3 playerScreenPos = Camera.main.WorldToScreenPoint(transform.position);
        Vector2 dir = mousepos - playerScreenPos;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;
        //angle += 22.5f;
        spriteIndex = Mathf.FloorToInt(angle / 22.5f);
        switch(spriteIndex)
        {
            case 0: spriteIndex = 6; break; // 0-22.5
            case 1: spriteIndex = 7; break; // 22.5-45
            case 2: spriteIndex = 7; break; // 45-67.5
            case 3: spriteIndex = 0; break; // 67.5-90
            case 4: spriteIndex = 0; break; // 90-112.5
            case 5: spriteIndex = 1; break; // 112.5-135
            case 6: spriteIndex = 1; break; // 135-157.5
            case 7: spriteIndex = 2; break; // 157.5-180
            case 8: spriteIndex = 2; break; // 180-202.5
            case 9: spriteIndex = 3; break; // 202.5-225
            case 10: spriteIndex = 3; break; //225-247.5
            case 11: spriteIndex = 4; break; //247.5-270
            case 12: spriteIndex = 4; break; //270-292.5
            case 13: spriteIndex = 5; break; //292.5-315
            case 14: spriteIndex = 5; break; //315-337.5
            default: spriteIndex = 6; break;//337.5-360
        }
        Debug.Log(spriteIndex);
        if(sprites == null || sprites.Length == 0)
        {
            Debug.LogError("No sprites found at path: " + spritePath);
        }
        if (spriteIndex < sprites.Length)
        {
            spriteRenderer.sprite = sprites[spriteIndex];
        }
        //sword.dirSword(spriteIndex);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // Giữ lại Enemy
            DontDestroyOnLoad(collision.gameObject);
            SceneManager.LoadScene(0);
            Debug.LogError("Enter Combat");
        }
    }
}
