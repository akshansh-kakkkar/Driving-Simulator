using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public InputAction MoveAction;
    public Vector2 MoveInput;
    public float speed = 5.0f;
    public float turnSpeed = 2.0f;
    void Start()
    {
      MoveAction.Enable();  
    }

    void Update()

    {   
        MoveInput = MoveAction.ReadValue<Vector2>();

        transform.Translate(Vector3.forward * Time.deltaTime * speed * MoveInput.y);
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * MoveInput.x) ;
    }
}
