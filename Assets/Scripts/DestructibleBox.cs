using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    public GameObject explosionEffect;
    public AudioClip explosionSound;


    private void OnTriggerEnter(Collider other){


        if(other.CompareTag("Player") && !Respawnscript.Instance.gameEnded)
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
            
            Respawnscript.Instance.EndGame(false);

           Destroy(gameObject);
        }
    }
}
