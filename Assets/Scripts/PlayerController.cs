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
    public AudioSource tyreAudio;
    public float fallLimit = -5f;
    void Start()
    {
      MoveAction.Enable();  
    }

    void Update()

    {   
        if(transform.position.y < fallLimit){
            Respawnscript.Instance.EndGame(false);
            return;
        }
        MoveInput = MoveAction.ReadValue<Vector2>();
        float targetPitch = Mathf.Lerp(idlePitch, maximumPitch, Mathf.Abs(MoveInput.y));
        engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, Time.deltaTime * 3f);
        if(Mathf.Abs(MoveInput.x) > 0.1f && Mathf.Abs(MoveInput.y) > 0.1f){
            if(!tyreAudio.isPlaying){
                tyreAudio.Play();
            }
        }else{
            tyreAudio.Stop();
        }
        transform.Translate(Vector3.forward * Time.deltaTime * speed * MoveInput.y);
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * MoveInput.x);
    }
}
