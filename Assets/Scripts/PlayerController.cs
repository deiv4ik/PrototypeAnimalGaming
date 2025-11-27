using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform  projectileSpawnPoint;
    private float horizontalInput;
    private float verticalInput;
    public GameObject projectilePrefab;
    private float speedHorizontal = 30.0f;
    private float speedVertical = 15.0f;
    private float xRange = 20.0f;
    private float zRangeUp = 15.0f;
    private float zRangeDown = -1.0f;
    void Start()
    {
        
    }

    void Update()
    {
        
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speedHorizontal);

        if(transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        } else if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * verticalInput * Time.deltaTime * speedVertical);

        if (transform.position.z > zRangeUp)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeUp);
        } else if (transform.position.z < zRangeDown)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeDown);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(projectilePrefab, projectileSpawnPoint.position, projectilePrefab.transform.rotation);
        }
    }
}
