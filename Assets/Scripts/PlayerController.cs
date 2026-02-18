using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 direction;
    public float forwardSpeed;
    private int desiredLane = 1; //0: LEFT 1: MIDDLE 2: RIGHT
    public float laneDistance = 4; //the distance between two lanes.
    public float jumpForce;
    public float gravity = -20;
    public float slideDuration = 0.8f;
    public float slideHeight = 1f;
    private float normalHeight;
    private Vector3 normalCenter;
    private bool isSliding;
    private float slideTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        normalHeight = controller.height;
        normalCenter = controller.center;
    }

    // Update is called once per frame
    void Update()
    {
        direction.z = forwardSpeed;

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            desiredLane++;
            if (desiredLane == 3)
                desiredLane = 2;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            desiredLane--;
            if(desiredLane == -1)
                desiredLane = 0;
        }

        //smooth lane switching - all through Controller.Move()
        float targetX = (desiredLane - 1) * laneDistance;
        direction.x = (targetX - transform.position.x) * 10f;

        //player jump
        if (controller.isGrounded && !isSliding) {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
            // else
            // {
            //     direction.y = -1; //this causes a delay when jumping
            // }
        }
        else
        {
            direction.y += gravity * Time.deltaTime;
        }

        //player slides/ducks
        if (Input.GetKeyDown(KeyCode.DownArrow) && controller.isGrounded && !isSliding)
        {
            StartSlide();
        }

        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0)
            {
                stopSlide();
            }
        }

        controller.Move(direction * Time.deltaTime);
    }

    private void Jump()
    {
        direction.y = jumpForce;
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        controller.height = slideHeight;
        controller.center = new Vector3(
            0, 
            slideHeight / 2f, 
            0
        );

        //prevent upward velocity while sliding
        direction.y = 0;
    }

    private void stopSlide()
    {
        isSliding = false;

        controller.height = normalHeight;
        controller.center = normalCenter;
    }

    // Called when CharacterController hits a collider
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if we hit an obstacle
        if (hit.transform.tag == "Obstacle")
        {
            // Trigger game over state
            PlayerManager.gameOver = true;
        }
    }

    //FixedUpdate was causing the Player to jitter.
    // private void FixedUpdate()
    // {
    //     controller.Move(direction * Time.deltaTime);
    // }
}
