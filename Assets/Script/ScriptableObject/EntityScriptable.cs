using UnityEngine;

[CreateAssetMenu(fileName = "EntityScriptable", menuName = "Scriptable Objects/EntityScriptable")]
public class EntityScriptable : ScriptableObject
{
    public float move_speed;
    public float distance_detection;
}
