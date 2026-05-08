using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public FloatingJoystick joystick;

    private CharacterController controller;
    private Animator anim;
    private Vector3 velocity;
    private float gravity = -9.81f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        if (joystick != null)
        {
            x += joystick.Horizontal;
            z += joystick.Vertical;
        }

        x = Mathf.Clamp(x, -1f, 1f);
        z = Mathf.Clamp(z, -1f, 1f);

        Vector3 inputDir = new Vector3(x, 0f, z).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 moveDir = (transform.right * inputDir.x + transform.forward * inputDir.z).normalized;
            controller.Move(moveDir * speed * Time.deltaTime);

            if (anim != null) anim.SetBool("isRunning", true);
        }
        else
        {
            if (anim != null) anim.SetBool("isRunning", false);
        }

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}