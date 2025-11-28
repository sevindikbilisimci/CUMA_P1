using UnityEngine;

public class Player : MonoBehaviour
{
    CharacterController cc;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 10f;

    [Header("Jump & Gravity")]
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float groundedGravity = -2f;

    [Header("References")]
    [SerializeField] Animator animator;
    public Transform cameraTransform;

    Vector3 velocity;      // dikey hýz (y)
    Vector3 moveDir;       // yatay hareket yönü

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        HandleGravityAndJump();

        // Tüm hareketler toplu þekilde tek Move() ile uygulanýr:
        Vector3 finalMove = (moveDir * moveSpeed + new Vector3(0, velocity.y, 0)) * Time.deltaTime;
        cc.Move(finalMove);
    }

    //---------------------------------------
    //              HAREKET
    //---------------------------------------
    void HandleMovement()
    {
        float v = Input.GetAxisRaw("Vertical");
        float h = Input.GetAxisRaw("Horizontal");

        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            animator.SetBool("isWalking", true);

            // Kamera yönü
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

            camForward.y = 0;
            camRight.y = 0;

            moveDir = (camForward * inputDir.z + camRight * inputDir.x).normalized;

            // Karakteri hareket yönüne döndür
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
        else
        {
            moveDir = Vector3.zero;
            animator.SetBool("isWalking", false);
        }
    }

    //---------------------------------------
    //         YERÇEKÝMÝ & ZIPLAMA
    //---------------------------------------
    void HandleGravityAndJump()
    {
        if (cc.isGrounded)
        {
            if (velocity.y < 0)
                velocity.y = groundedGravity; // zemine yapýþýk hissettirmek için küçük negatif

            if (Input.GetKeyDown(KeyCode.Space))
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); // zýplama kuvveti
        }
        else
        {
            velocity.y += gravity * Time.deltaTime; // havadayken yerçekimi uygula
        }
    }
}
