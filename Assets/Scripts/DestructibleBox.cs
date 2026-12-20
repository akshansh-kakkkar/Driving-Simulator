using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player"))
        {
           Destroy(gameObject);
        }
    }
}
