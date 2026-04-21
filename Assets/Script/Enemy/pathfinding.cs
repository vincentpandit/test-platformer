using UnityEngine;
using UnityEngine.AI;

public class pathfinding : MonoBehaviour
{
    
    [SerializeField] Transform[] target;
    public Transform player;
    
    public NavMeshAgent agent;
    
    public float distance;
    
    Vector3 currentDestination;
    
     private int currentDistanceIndex = 0;
    
    
    void Start()
    {
        currentDestination = target[0].position;
        agent  = GetComponent<NavMeshAgent>();
        
        if(agent != null && target != null)
            agent.SetDestination(currentDestination);
    }

    void Update()
    {
        
        distance = Vector3.Distance(this.transform.position, player.position);

        if (distance < 10)
        {
            agent.destination = player.position;
        }
        else
        {
            agent.SetDestination(currentDestination);
        }
        
        
        if (Vector3.Distance(transform.position, currentDestination) < 0.1f )
        {
            currentDistanceIndex += 1;
            currentDestination = target[currentDistanceIndex % target.Length].position;
            agent.SetDestination(currentDestination);
        }
    }
    
    
    
    
    /* liste des trucs que je peux faire actuellement :
     - game state 
     - level design
     - creation d'une interaction pour ouvrir une porte ou autre
     
     option choisis : 3
     
     */ 
    
}
