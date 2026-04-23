using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [SerializeField]private float moveSpeed = 5f;
    [SerializeField] private float xClamp = 3f;
    [SerializeField] private float zClamp = 2f;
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
        Vector3 newPostion = position + moveDirection * (moveSpeed * Time.fixedDeltaTime);

        newPostion.x = Mathf.Clamp(newPostion.x, -xClamp, xClamp);
        newPostion.z = Mathf.Clamp(newPostion.z, -zClamp, zClamp);

        rb.MovePosition(newPostion);
    }

    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }
}
