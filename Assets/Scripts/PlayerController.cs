using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5.0f;
    void Start()
    {
        
    }

    void Update()
    {   
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
