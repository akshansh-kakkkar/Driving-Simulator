using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Respawnscript : MonoBehaviour
{
    public static Respawnscript Instance;
    public GameObject resultPanel;
    public TMP_Text resultText;
    public NewMonoBehaviourScript player;
    public int totalCoins;
    public int collectedCoins;
    public bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
     totalCoins = FindObjectsByType<Coin>(
        FindObjectsSortMode.None
     ).Length;

     resultPanel.SetActive(false);

    }
    
    public void CollectCoins(){
        if(gameEnded) return;
        collectedCoins++;
        if(collectedCoins >= totalCoins){
            EndGame(true);
        }
    }
    public void EndGame(bool won){
        if(gameEnded) return;
        gameEnded = true;
        player.enabled = false;
        if(player.engineAudio != null){
            player.engineAudio.Stop();
        }
        if(player.tyreAudio != null){
            player.tyreAudio.Stop();
        }
        resultPanel.SetActive(true);

        if(won){
            resultText.text = "You Win!";
            Invoke(nameof(RestartGame), 3f);

        }else {
            resultText.text = "You loose!";
        }
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
