using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private GameObject projectile;
    private Movement2D movement2D;
    private Vector3 moveInput = Vector2.zero;
    private Vector3 lastDirection = Vector3.zero;
    private float attackRate = 0.1f;
    private float currentTime = 0f;
    private bool isAttack = false;

    private void Awake()
    {
        movement2D = GetComponent<Movement2D>();
    }

    private void Update()
    {
        movement2D.MoveDirection = moveInput;

        if(moveInput.x != 0 || moveInput.y != 0)
        {
            lastDirection = moveInput;
        }

        if(isAttack && Time.time - currentTime > attackRate)
        {
            GameObject clone = Instantiate(projectile, transform.position, Quaternion.identity);
            clone.GetComponent<Movement2D>().MoveDirection = lastDirection;

            currentTime = Time.time;
        } 
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if(context.performed || context.canceled)
        {
            moveInput = context.ReadValue<Vector3>();
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed) isAttack = true; // 스페이스바를 누르면 true
        else if (context.canceled) isAttack = false; // 스페이스바를 떼면 false
    }
}
