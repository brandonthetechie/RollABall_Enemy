using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // скорость движения нашего шара
    public float speed = 5f;
    private Rigidbody rb;

    // Сработает один раз в начале
    void Start()
    {
        // Подключаем физику шарика
        rb = GetComponent<Rigidbody>();
    }

    // Для правильной физики движения используем FixedUpdate
    void FixedUpdate()
    {
        // Считываем кнопки клавиатуры: Вверх/Вниз, Влево/Вправо (W A S D)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Двигаем шар. Y равно 0, потому что мы не летим вверх
        Vector3 movement = new Vector3(moveX, 0.0f, moveZ);
        rb.AddForce(movement * speed);
    }

    // ТРИГГЕР: Если мы дотронулись до желтого кубика
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Pickup")
        {
            // Прячем (съедаем) кубик!
            other.gameObject.SetActive(false);
        }
    }

    // ФИЗИЧЕСКИЙ УДАР: Если мы врезались в красного Врага
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            // МЫ ПРОИГРАЛИ! Шар игрока разрушается!
            Destroy(gameObject);
        }
    }
}
