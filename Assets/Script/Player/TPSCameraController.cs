using UnityEngine;
using UnityEngine.InputSystem;

public class TPSCameraController : MonoBehaviour
{
    
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 5.0f;
    [SerializeField] private float sensitivity = 0.2f;
    
    [SerializeField] float verticalMin = -20f;
    [SerializeField] float verticalMax = 80f;
    [SerializeField] Vector3 positionOffSet;
    
    private Vector2 lookInput;
    private float rotationX;
    private float rotationY;
    
    
    void Start()
    {
        // On recupere la rotation initiale de la caméra
      Vector3 angle  = transform.eulerAngles; // euleurAngles le truc dans l'inspecteur , transform.rotation = un quaternion pas un vecteur 3
      
      
      rotationX = angle.y;
      rotationY = angle.x;
      
      Cursor.visible = false;
      Cursor.lockState = CursorLockMode.Locked;
      
    }

    
    void LateUpdate()
    {
        rotationX += lookInput.x *  sensitivity;
        rotationY -= lookInput.y * sensitivity;
        
        rotationY = Mathf.Clamp(rotationY, verticalMin, verticalMax);
        
        Quaternion rotation = Quaternion.Euler(rotationY, rotationX,0);
        transform.rotation = rotation;
        
        Vector3 position =  target.position - (transform.forward * distance);
        
        position = position + (transform.right * positionOffSet.x) + (transform.up * positionOffSet.y);
        
        transform.position = position;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}
