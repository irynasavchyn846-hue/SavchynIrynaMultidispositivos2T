using UnityEngine;

public class Bubble : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    [SerializeField] private float speed = 2.5f;   // Velocidad frame-rate independent [30]
    [SerializeField] private float topLimit = 6f;  // Altura límite para Game Over [31]

    [Header("Efectos")]
    [SerializeField] private GameObject explosionParticles; // Prefab de partículas [32]

    private void Update()
    {
        // Mueve la burbuja hacia arriba de forma constante [28, 30]
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Si la burbuja escapa por arriba, termina la partida [21, 31]
        if (transform.position.y > topLimit)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.TriggerGameOver();
            }
        }
    }

    // Se activa al tocar la burbuja (requiere un Collider2D) [33, 34]
    private void OnMouseDown()
    {
        Explode();
    }

    private void Explode()
    {
        // 1. Sumar puntos en el GameManager [3, 35]
        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(10);
        }

        // 2. Instanciar efectos visuales [32]
        if (explosionParticles != null)
        {
            Instantiate(explosionParticles, transform.position, Quaternion.identity);
        }

        // 3. Eliminar la burbuja de la jerarquía [36, 37]
        Destroy(gameObject);
    }
}