using UnityEngine;
using TMPro;
public class Score : MonoBehaviour
{
    public static Score Instance;
    public TMP_Text scoreText;
    public TMP_Text coinText;
    public int score = 0;
    void Awake()
    {
     Instance = this;   
    }
    void Start(){
        UpdateUI();
    }


    // Update is called once per frame
    public void AddScore(int points)
    {
        score += points;
        UpdateUI(); 
    }


    void UpdateUI(){
        scoreText.text = "Score: " + score;
    }
}
