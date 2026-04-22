using UnityEngine;

public class CoffreFort : MonoBehaviour
{
    private static readonly int IsOpenning = Animator.StringToHash("IsOpenning");
    
    public bool isClose = false;
    public bool hasOpenChest = false;
    
    public static bool key1 = false;
    public static bool key2 = false;
    public static bool key3 = false;
    
    [SerializeField] private GameObject canvasChest;
    
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isClose && PlayerController.pressingE)
        {
            if (key1 && key2 && key3)
            {
                animator.SetBool(IsOpenning, true);
                hasOpenChest = true;
            }

        }

        canvasChest.SetActive(isClose && !hasOpenChest);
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
}
