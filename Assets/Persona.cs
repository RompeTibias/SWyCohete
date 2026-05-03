using UnityEngine;
using UnityEngine.InputSystem;
public class Persona : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = new InputAction("Move", binding: "<keyboard>/wasd");
        jumpAction = new InputAction("Jump", binding: "<keyboard>/space");
        moveAction.Enable();
        jumpAction.Enable();
    }
    private void FixedUpdate()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        transform.Translate(move * Time.fixedDeltaTime * 30f); // Mover la persona
        if (jumpAction.triggered)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * 5f, ForceMode.Impulse); // Saltar
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
