using UnityEngine;

public class BubbleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bubblePrefab; // El prefab con el script Bubble
    [SerializeField] private float spawnRate = 1.0f; // Tiempo entre burbujas

    private float timer;
    private float minX = -2.5f, maxX = 2.5f; // Ajustar según el ancho de tu pantalla
    private float spawnY = -5.5f; // Justo debajo del borde inferior

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            Spawn();
            timer = 0;
        }
    }

    private void Spawn()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(randomX, spawnY, 0);
        Instantiate(bubblePrefab, pos, Quaternion.identity); // Crea la instancia [11, 18]
    }
}