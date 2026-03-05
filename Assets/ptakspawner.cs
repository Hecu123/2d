using UnityEngine;

public class ptakspawner : MonoBehaviour
{

    public GameObject ptak;
    public float spawnRate = 2;
    private float timer = 0;
    public float minY = -100f;
    public float maxY = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPtak();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPtak();
            timer = 0;
        }

    }

    void spawnPtak()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(
            transform.position.x,
            randomY,
            transform.position.z
        );

        Instantiate(ptak, spawnPos, transform.rotation);
    }

}
