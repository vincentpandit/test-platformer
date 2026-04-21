using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private static readonly int IsCrouching = Animator.StringToHash("IsCrouching");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int CrouchedWalking = Animator.StringToHash("CrouchedWalking");
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");

    [SerializeField] float currentMoveSpeed = 5f;
    [SerializeField] float initialMoveSpeed = 5f;
    [SerializeField] float runMoveSpeed = 8f;
    [SerializeField] float crouchedWalking  = 2f;
    
    [SerializeField] float rotationDelay = 5f;
    [SerializeField] float rotationSpeed = 500f;
    [SerializeField] float jumpingForce = 5f;
    
    private float raycastDistance = 0.8f;
    
    private Vector2 _moveInput;
    private Transform CameraTransform;
    private Animator animatorRef;
    private Animation animation;
    private Rigidbody rb;
    
    
    public GameObject interrupteur;
    
    public static bool pressingE = false;
    
    public LayerMask layerMask;
    
    


    void Start()
    {
        CameraTransform = Camera.main.transform;
        animatorRef = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        animation = GetComponent<Animation>();
    }


    void FixedUpdate()
    {
        Vector3 forward =  CameraTransform.forward;
        Vector3 right =  CameraTransform.right;
        
        forward.y = 0;
        right.y = 0;
        
        forward.Normalize();
        right.Normalize();
        
        
        Vector3 direction = forward * _moveInput.y + right * _moveInput.x;
        
        

        if (direction.magnitude > 0.001f)
        {
            transform.Translate( direction * (currentMoveSpeed * Time.deltaTime), Space.World);
        
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationDelay);
            
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            
            animatorRef.SetBool(IsWalking, true);

            if (animatorRef.GetBool(IsWalking) && animatorRef.GetBool(IsCrouching))
            {

                animatorRef.SetBool(CrouchedWalking, true);
            }


                
            
        }
        else
        {
            animatorRef.SetBool(IsWalking, false);
            animatorRef.SetBool(IsRunning, false);
            animatorRef.SetBool(CrouchedWalking, false);
            
        }
        
        
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && Physics.Raycast(transform.position, Vector3.down, raycastDistance, layerMask))
        {
            Debug.Log("Jumping");
            animatorRef.SetBool(IsJumping, true);
            rb.AddForce(Vector3.up * jumpingForce, ForceMode.Impulse);
        }

        if (context.canceled)
        {
            animatorRef.SetBool(IsJumping, false);
        }
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        
        if (context.performed)
        {
            animatorRef.SetBool(IsCrouching, true);
            currentMoveSpeed = animatorRef.GetBool(CrouchedWalking) ? crouchedWalking : initialMoveSpeed;
        }
        
        if (context.canceled)
        {
            animatorRef.SetBool(IsCrouching, false);
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            currentMoveSpeed = runMoveSpeed;
            if (animatorRef.GetBool(IsWalking))
            {
                animatorRef.SetBool(IsRunning, true);
            }
            
        }

        if (context.canceled)
        {
            currentMoveSpeed = initialMoveSpeed;
            animatorRef.SetBool(IsRunning, false);


        }
        
    }



    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Interrupteur"))
        {
            interrupteur = other.gameObject;
        }
    }
    
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Interrupteur"))
        {
            interrupteur = null;
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * raycastDistance);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Debug.Log("Interacts");
        if (context.started)
        {
            Debug.Log("Interact");
            pressingE = true;
        }
    }
}
