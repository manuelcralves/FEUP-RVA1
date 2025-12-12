using UnityEngine;

public class CollisionDebug : MonoBehaviour
{
void OnCollisionEnter(Collision c)
{
    Debug.Log("Hit: " + c.gameObject.name);
}
}