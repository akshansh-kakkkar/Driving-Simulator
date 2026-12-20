using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
            public GameObject explosionEffect;

    private void OnTriggerEnter(Collider other){


        if(other.CompareTag("Player"))
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
           Destroy(gameObject);
        }
    }
}
