using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public InputAction MoveAction;
    public Vector2 MoveInput;
    public float speed = 5.0f;
    public float turnSpeed = 2.0f;
    public AudioSource engineAudio;
    public float idlePitch = 0.8f;
    public float maximumPitch = 1.8f;

    void Start()
    {
      MoveAction.Enable();  
    }

    void Update()

    {   
        MoveInput = MoveAction.ReadValue<Vector2>();
        float targetPitch = Mathf.Lerp(idlePitch, maximumPitch, Mathf.Abs(MoveInput.y));
        engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, Time.deltaTime * 3f);
        transform.Translate(Vector3.forward * Time.deltaTime * speed * MoveInput.y);
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * MoveInput.x);
    }
}
