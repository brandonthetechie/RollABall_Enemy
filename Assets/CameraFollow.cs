using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // За кем должна лететь камера
    public Transform player;
    private Vector3 offset;

    void Start()
    {
        // Вычисляем изначальную дистанцию
        if (player != null)
        {
            offset = transform.position - player.position;
        }
    }

    void LateUpdate()
    {
        // ПРАВИЛО: Если игрок ЕЩЕ ЖИВ (не уничтожен врагом)
        if (player != null)
        {
            // Летим за игроком!
            transform.position = player.position + offset;
        }
    }
}
