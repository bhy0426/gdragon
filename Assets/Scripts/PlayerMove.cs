using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMove : MonoBehaviour
{
    private Vector3 moveDir = Vector3.zero;
    private float speed = 1f;
    private bool isMove = false;
    [SerializeField]
    private float currentTime = 0f;
    private void Update()
    {
        
        if (Time.time - currentTime >= 0.25f)
        {
            currentTime = Time.time;
            transform.position += moveDir * speed; //* Time.deltaTime;
        }
            

    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //isMove = true;
            moveDir = context.ReadValue<Vector3>();
            Debug.Log(context.ReadValue<Vector3>());
        }
        //else if (context.canceled) isMove = false;
    }
}
