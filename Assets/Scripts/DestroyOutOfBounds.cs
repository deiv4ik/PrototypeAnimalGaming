using Unity.Collections;
using UnityEditor.Build.Content;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBorder = 30.0f;
    private float lowerBorder = -10.0f;
    private float sideBorder = 30.0f;
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find(nameof(GameManager)).GetComponent<GameManager>();
    }

    void Update()
    {
        if (transform.position.z > topBorder)
        {
            Destroy(gameObject);
        } else if (transform.position.z < lowerBorder)
        {
            gameManager.AddLives(-1);
            Destroy(gameObject);
        } else if (transform.position.x > sideBorder)
        {
            gameManager.AddLives(-1);
            Destroy(gameObject);
        } else if (transform.position.x < -sideBorder)
        {
            gameManager.AddLives(-1);
            Destroy(gameObject);
        }
    }
}
