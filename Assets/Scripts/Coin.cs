using UnityEngine;

public class Coin : MonoBehaviour
{
    public float RotationSpeed=100f;
    private bool isCollected = false;
    public AudioClip CollectSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     transform.Rotate(Vector3.up * RotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player") && !isCollected && !Respawnscript.Instance.gameEnded){
            isCollected = true;
            Score.Instance.AddScore(10);
            Respawnscript.Instance.CollectCoins();
            if(CollectSound != null){
                AudioSource.PlayClipAtPoint(
                    CollectSound,
                    transform.position
                );
            }
            Destroy(gameObject);
        }
    }
}
