using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [SerializeField]private float moveSpeed = 5f;
    Vector2 input = Vector2.zero;
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
       Vector3 position = rb.position;
       Vector3 moveDirection  = new Vector3(input.x, 0, input.y);
        Mathf.Clamp()
        rb.MovePosition( position + moveDirection * (moveSpeed * Time.fixedDeltaTime));
    }

    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }
}
