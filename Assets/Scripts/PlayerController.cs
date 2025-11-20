using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float jumpSpeed = 12f;
    public float moveSpeed = 8f;

    public AudioSource jumpAudio;
    public AudioClip gameOverClip;

    Rigidbody rb;
    bool isDead = false;

    GameOverUI gameOverUI;
    Camera cam;
    Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        gameOverUI = FindObjectOfType<GameOverUI>();
        anim = GetComponent<Animator>();

        if (!jumpAudio)
            jumpAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDead) return;

        float inputX = Input.GetAxis("Horizontal");
        Vector3 v = rb.linearVelocity;
        v.x = inputX * moveSpeed;
        rb.linearVelocity = v;

        if (cam && transform.position.y < cam.transform.position.y - 10f)
        {
            GameOver();
        }
        WrapHorizontal();
    }

    void WrapHorizontal()
    {
        if (!cam) return;

    
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        Vector3 pos = transform.position;
        float camX = cam.transform.position.x;

        if (pos.x < camX - halfWidth)
        {
        pos.x = camX + halfWidth;
        }
        else if (pos.x > camX + halfWidth)
        {
            pos.x = camX - halfWidth;
        }

        transform.position = pos;
    }


    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Platform") && rb.linearVelocity.y <= 0f)
        {
            Vector3 v = rb.linearVelocity;
            v.y = jumpSpeed;
            rb.linearVelocity = v;

            if (jumpAudio)
                jumpAudio.Play();

            if (anim != null)
            {
                anim.SetTrigger("Squash");
            }
        }
        if (other.CompareTag("Enemy"))
        {
            GameOver();
        }
    }


    void GameOver()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("GAME OVER");

        Vector3 v = rb.linearVelocity;
        v.x = 0f;
        rb.linearVelocity = v;

        if (gameOverClip)
            AudioSource.PlayClipAtPoint(gameOverClip, transform.position);

        if (gameOverUI != null)
            gameOverUI.Show();
    }
}
