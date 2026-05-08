using UnityEngine;
using UnityEngine.EventSystems;

public class UniversalCamera : MonoBehaviour
{
    public Transform playerBody;
    public Transform mainCamera;

    public float mouseSens = 2f;
    public float touchSens = 0.2f;
    public float minAngle = -30f;
    public float maxAngle = 60f;

    public float distance = 1.5f;
    public float height = 1.5f;
    public float rightOffset = 0.6f;

    private float verticalLook = 0f;

    void Update()
    {
        bool isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (Input.GetMouseButtonDown(0) && !isPointerOverUI)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void LateUpdate()
    {
        float inputX = 0f;
        float inputY = 0f;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.position.x > Screen.width / 2 && t.phase == TouchPhase.Moved)
                {
                    inputX = t.deltaPosition.x * touchSens;
                    inputY = t.deltaPosition.y * touchSens;
                    break;
                }
            }
        }
        else
        {
            inputX = Input.GetAxis("Mouse X") * mouseSens;
            inputY = Input.GetAxis("Mouse Y") * mouseSens;
        }

        if (playerBody != null && mainCamera != null)
        {
            playerBody.Rotate(Vector3.up * inputX);

            verticalLook -= inputY;
            verticalLook = Mathf.Clamp(verticalLook, minAngle, maxAngle);

            Quaternion camRot = Quaternion.Euler(verticalLook, playerBody.eulerAngles.y, 0f);
            Vector3 headPos = playerBody.position + Vector3.up * height;

            mainCamera.position = headPos - (camRot * Vector3.forward * distance) + (camRot * Vector3.right * rightOffset);
            mainCamera.rotation = camRot;
        }
    }
}