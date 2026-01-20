using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    public static int score = 0;
    public AudioClip collisionSound; 
    private AudioSource audioSource;

    private void Start()
    {
        
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Food"))
        {
            
            if (collisionSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(collisionSound);
            }

            Destroy(other.gameObject);
        }
    }
}
