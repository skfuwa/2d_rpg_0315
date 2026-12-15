using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction moveAction;

    [SerializeField]
    private Vector2 moveValue;

    [SerializeField]
    private int movespeed;

    [SerializeField]
    private Animator anim;
    public static Player instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");

        anim = GetComponent<Animator>();
    }

    
    void Update()
    {
        Move();
    }
    private void Move()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue * movespeed;
        anim.SetFloat("MoveX", moveValue.x);
        anim.SetFloat("MoveY", moveValue.y);

        if (moveValue.x == -1f || moveValue.x == 1f || moveValue.y == -1f || moveValue.y == 1f)
        {
            anim.SetFloat("LastMoveX", moveValue.x);
            anim.SetFloat("LastMoveY", moveValue.y);
        }

        ClampPosition();

    }
    private void ClampPosition()
    {
        Vector3 downLeft = MapManager.instance.TheMap.localBounds.min;
        Vector3 topRight = MapManager.instance.TheMap.localBounds.max;

        
        float clampX = Mathf.Clamp(transform.position.x, downLeft.x, topRight.x);
        float clampY = Mathf.Clamp(transform.position.y, downLeft.y, topRight.y);

        transform.position = new Vector3(clampX, clampY, 0f);
    }
}
