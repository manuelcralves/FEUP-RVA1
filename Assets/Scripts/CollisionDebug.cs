using UnityEngine;

public class CollisionDebug : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
void OnCollisionEnter(Collision c)
{
    Debug.Log("Hit: " + c.gameObject.name);
}
}