using UnityEngine;

public class letadlo : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jetStrength = 50f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate = 0.5f;

    private float fireTimer = 2f;
    private bool gameOver = false;

    void Awake()
    {
        // když zapomeneš pøiøadit v Inspectoru, vezme si Rigidbody2D automaticky
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (gameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // jistý “skok” i pøi pádu
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jetStrength, ForceMode2D.Impulse);
        }

        fireTimer += Time.deltaTime;

        if (Input.GetMouseButton(0) && fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, -90f));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<ptak>() != null)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
}
