using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InterrupteurManager : MonoBehaviour
{
    
    public List<Interupteur> interrupteurs = new List<Interupteur>();

    public void Update()
    {
        if (PlayerController.pressingE)
        {
            interrupteurSignal();
        }

        if (!PlayerController.pressingE)
        {
            interrupteurSignalClose();
        }
    }

    private void interrupteurSignal()
    {
        Debug.Log("rouge");
            foreach (Interupteur interupteur in interrupteurs)
            {
                if (interupteur.isClose)
                {
                    interupteur.isPressedE = true;
                    interupteur.haspressedE1time = true;
                }
            }
    }
    
    private void interrupteurSignalClose()
    {
        Debug.Log("bleu");
        foreach (Interupteur interupteur in interrupteurs)
        {
            if(interupteur.isClose)
            {
                interupteur.isPressedE = false;
                interupteur.haspressedE1time = false;
            }
        }
    }
}
