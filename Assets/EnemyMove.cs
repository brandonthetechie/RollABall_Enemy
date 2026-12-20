using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    // Сюда мы перетащим нашего Игрока, чтобы враг знал, за кем гнаться
    public Transform player;
    // скорость преследования
    public float speed = 3f;
    private Rigidbody rb;

    // один раз при старте
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Постоянное математическое преследование Игрока
    void FixedUpdate()
    {
        // Проверяем: жив ли еще игрок?
        if (player != null)
        {
            // Математика вектора: рисуем стрелку от врага до Игрока
            Vector3 targetDirection = (player.position - transform.position).normalized;

            // Толкаем шар Врага по этому направлению!
            rb.AddForce(targetDirection * speed);
        }
    }
}
