using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    [Header("Тестирование")]
    public bool forceMobileInEditor = true; // Галочка, чтобы тестить джойстики прямо на ПК

    [Header("Интерфейс")]
    public GameObject mobileUI; // Закинь сюда Canvas с джойстиком и зоной обзора

    [Header("Скрипты камеры")]
    public MonoBehaviour pcCameraScript;     // Сюда CameraOrbit
    public MonoBehaviour mobileCameraScript; // Сюда TouchLook

    void Start()
    {
        // Проверяем: это телефон (Android/RuStore/Моб. браузер) ИЛИ мы включили тест в редакторе?
        bool isMobile = Application.isMobilePlatform;

#if UNITY_EDITOR
        isMobile = forceMobileInEditor;
#endif

        if (isMobile)
        {
            // --- ВКЛЮЧАЕМ ТЕЛЕФОН ---
            if (mobileUI != null) mobileUI.SetActive(true);
            if (mobileCameraScript != null) mobileCameraScript.enabled = true;
            if (pcCameraScript != null) pcCameraScript.enabled = false;
        }
        else
        {
            // --- ВКЛЮЧАЕМ КОМПЬЮТЕР ---
            if (mobileUI != null) mobileUI.SetActive(false);
            if (mobileCameraScript != null) mobileCameraScript.enabled = false;
            if (pcCameraScript != null) pcCameraScript.enabled = true;

        }
    }
}