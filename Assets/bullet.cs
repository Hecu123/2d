using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 15f;

    void Start()
    {
        // pojistka – kulka nikdy nebude žít vìènì
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        // pohyb doprava
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // trefa ptáka
        if (other.GetComponent<ptak>() != null)
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
