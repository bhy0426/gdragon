using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Vector3 moveDir = Vector3.zero;
    private Vector3 inputDir = Vector3.zero;
    private float moveSize = 5f;
    private float moveTime = 0.2f;
    private bool isMove = false;
    [SerializeField]
    private float currentTime = 0f;

    void Start()
    {
        
    }

    void Update()
    {
        if(isMove && Time.time - currentTime > moveTime) // 0.5초마다 이동 방향으로 moveSize만큼 이동
        {
            currentTime = Time.time;
            transform.position += moveDir * moveSize * Time.deltaTime;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            inputDir = context.ReadValue<Vector3>();
            moveDir = new Vector3(inputDir.x, inputDir.y, 0f) * 4;
            isMove = true;
        }
        else isMove = false;
    }
}
