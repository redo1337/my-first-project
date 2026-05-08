using UnityEngine;
using UnityEngine.EventSystems;

public class TouchLook : MonoBehaviour, IDragHandler
{
    [Header("Кого крутим?")]
    public Transform playerBody;      // Сюда кидаем самого Игрока
    public Transform cameraTransform; // Сюда кидаем Камеру (которая теперь за спиной)

    [Header("Настройки")]
    public float sensitivity = 0.4f;  // Чувствительность
    public float minViewAngle = -30f; // Насколько высоко можем задрать голову (в небо)
    public float maxViewAngle = 50f;  // Насколько низко можем опустить (в пол)

    private float verticalRotation = 0f;

    void Start()
    {
        // Запоминаем стартовый наклон камеры, чтобы она не дергалась при первом касании
        if (cameraTransform != null)
        {
            verticalRotation = cameraTransform.localEulerAngles.x;
            if (verticalRotation > 180f) verticalRotation -= 360f;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        float touchX = eventData.delta.x * sensitivity;
        float touchY = eventData.delta.y * sensitivity;

        // 1. КРУТИМ ТЕЛО ИГРОКА (влево/вправо)
        // Так как камера теперь висит ВНУТРИ игрока, она будет автоматически крутиться вместе с ним!
        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * touchX);
        }

        // 2. КРУТИМ ТОЛЬКО КАМЕРУ (вверх/вниз)
        // Игрок не может наклонять свое тело в пол, поэтому вверх-вниз "кивает" только сама камера
        if (cameraTransform != null)
        {
            verticalRotation -= touchY;
            verticalRotation = Mathf.Clamp(verticalRotation, minViewAngle, maxViewAngle);
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }
}