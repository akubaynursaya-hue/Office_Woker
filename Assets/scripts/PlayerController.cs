using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    public float jumpForce = 25f;
    public float gravityModifier = 15f;
    public bool isOnGround = true;
    public bool gameOver = false;
    public UIManager uiManager;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    private AudioSource playerAudio;

    private static bool gravityModified = false;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();

        if (!gravityModified)
        {
            Physics.gravity *= gravityModifier;
            gravityModified = true;
        }
    }

    public void OnJump()
    {
        if (isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerAnim.SetTrigger("Jump_trig");
            isOnGround = false;

            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }

            if (playerAudio != null)
            {
                playerAudio.PlayOneShot(jumpSound, 1.0f);
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            if (dirtParticle != null && !dirtParticle.isPlaying)
            {
                dirtParticle.Play();
            }
        }
        else if (other.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            gameOver = true;

            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);

            if (explosionParticle != null)
            {
                explosionParticle.Play();
            }

            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }

            if (playerAudio != null)
            {
                playerAudio.PlayOneShot(crashSound, 1.0f);
            }

            if (uiManager != null)
            {
                uiManager.LoseGame();
            }
        }
        else if (other.gameObject.CompareTag("Win"))
        {
            Debug.Log("WIN TRIGGER HIT");

            if (UIManager.Instance != null)
            {
                UIManager.Instance.WinGame();
            }

            gameOver = true;
            playerRb.velocity = Vector3.zero;
        }
    }

    public void ResetPlayer()
    {
        gameOver = false;
        isOnGround = true;

        playerRb.velocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
        transform.position = Vector3.zero;

        jumpForce = 25f; // Reset jump force

        playerAnim.Rebind();
        playerAnim.Update(0f);
        playerAnim.SetBool("Death_b", false);
        playerAnim.SetInteger("DeathType_int", 0);

        if (dirtParticle != null)
        {
            dirtParticle.Play();
        }

        Time.timeScale = 1f; 
    }
}



