using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    public GameObject explosionEffect;
    public AudioClip explosionSound;


    private void OnTriggerEnter(Collider other){


        if(other.CompareTag("Player"))
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position
            );

           Destroy(gameObject);
        }
    }
}
