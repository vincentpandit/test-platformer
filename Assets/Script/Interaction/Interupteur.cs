using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Interupteur : MonoBehaviour
{
    public bool isPressedE = false;
    public bool haspressedE1time = false;
    public bool isClose = false;
    public bool DoorIsOpen = false;
    
    public GameObject targetDoor;
    public GameObject canvasDoor;
    
    private Animation _animation;
    

    public void Awake()
    {
        _animation = GetComponent<Animation>();
    }

    public void Update()
    {
        Debug.Log(isClose);
        Debug.Log(isPressedE);
        if (isClose && isPressedE)
        {
            Debug.Log("push interrupteur");
            OpenningDoor();
            _animation.Play();
            
        }

        if (isClose)
        {
            canvasDoor.SetActive(true);
        }
        else
        {
            canvasDoor.SetActive(false);
        }
    }
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            isClose = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isClose = false;
        }
    }

    private void OpenningDoor()
    {
        PlayerController.pressingE = false;
        DoorIsOpen = !DoorIsOpen;
        if (DoorIsOpen)
        {
            targetDoor.transform.Translate(0,4,0,Space.World);
            PlayerController.pressingE = false;
        }

        else
        {
            targetDoor.transform.Translate(0,-4,0,Space.World);
            PlayerController.pressingE = false;
        }
    }
    
    
    
    

}
