using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int lives = 3;
    [SerializeField] private int scores = 0;
    void Start()
    {
        Debug.Log($"You have Lives = {lives} and Score = 0");
    }

    void Update()
    {   
            
    }


    public void AddLives(int value)
    {
        lives += value;

        if (lives <= 0)
        {
            Debug.Log("Game Over");
            lives = 0;
        }
        Debug.Log("Lives: " + lives);
    }

    public void AddScore(int value)
    {
        scores += value;
        Debug.Log("Scores: " + scores);
    }
   
}
