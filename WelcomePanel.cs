using UnityEngine;
using UnityEngine.UI;

public class WelcomePanel : MonoBehaviour
{
    [Header("UI Элементы")]
    public GameObject controlsPanel;
    public Slider sensitivitySlider;

    [Header("Ссылки")]
    public UniversalCamera cameraScript;

    private static bool hasSeenControls = false;
    private bool isMenuOpen = false;

    void Start()
    {
        float savedSens = PlayerPrefs.GetFloat("TouchSensitivity", 0.1f);

        if (cameraScript != null)
        {
            cameraScript.touchSens = savedSens;
            cameraScript.mouseSens = savedSens * 10f;
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0.05f;
            sensitivitySlider.maxValue = 1.0f;
            sensitivitySlider.value = savedSens;
        }

        if (!hasSeenControls)
        {
            OpenMenu();
        }
        else
        {
            CloseMenu();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen) CloseMenu();
            else OpenMenu();
        }
    }

    public void OpenMenu()
    {
        isMenuOpen = true;
        if (controlsPanel != null) controlsPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void CloseMenu()
    {
        hasSeenControls = true;
        isMenuOpen = false;
        if (controlsPanel != null) controlsPanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnSensitivityChanged(float newValue)
    {
        if (cameraScript != null)
        {
            cameraScript.touchSens = newValue;
            cameraScript.mouseSens = newValue * 10f;

            PlayerPrefs.SetFloat("TouchSensitivity", newValue);
            PlayerPrefs.Save();
        }
    }
}
