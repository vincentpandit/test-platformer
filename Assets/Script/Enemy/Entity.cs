using UnityEngine;

public class Entity : MonoBehaviour
{

    public EntityScriptable entityScriptable;
    
    private float moveSpeed;
    private float distanceDetection;
    
    public void Start()
    {
        StatData(entityScriptable);
        gameObject.GetComponent<pathfinding>().distance =  distanceDetection;
        gameObject.GetComponent<pathfinding>().agent.speed = moveSpeed;
        
    }

    private void StatData(EntityScriptable entity)
    {
        moveSpeed = entity.move_speed;
        distanceDetection = entity.distance_detection;
    }
}
