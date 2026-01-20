using UnityEngine;


public class MoveLeft : MonoBehaviour
{
    private PlayerController playerControllerScript;
    public float speed = 5f;
    private float leftBound = -15f;

    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!playerControllerScript.gameOver)
        {
            
            speed += Time.deltaTime / 10;
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }

          
        if (transform.position.x >= leftBound || !gameObject.CompareTag("Obstacle"))
        {
            return;
        }
        Destroy(gameObject);
    }
}   