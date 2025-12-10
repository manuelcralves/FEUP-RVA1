using UnityEngine;

public class ChickenMoveInSquare : MonoBehaviour
{
    [Header("Movement")]
    public float minMoveSpeed = 1.2f;
    public float maxMoveSpeed = 1.8f;
    public float rotationSpeed = 5f;

    [Header("Area Settings")]
    public Transform sharedAreaCenter;
    public Vector2 areaSize = new Vector2(6f, 6f);

    [Header("Behaviour")]
    public float minWaitTime = 0.5f;
    public float maxWaitTime = 2f;
    public float arriveDistance = 0.2f;

    private Vector3 areaCenter;
    private Vector3 targetPosition;
    private float waitTimer;
    private bool isWaiting;
    private float moveSpeed;

    void Awake()
    {
        moveSpeed = Random.Range(minMoveSpeed, maxMoveSpeed);

        if (sharedAreaCenter != null)
            areaCenter = sharedAreaCenter.position;
        else
            areaCenter = transform.position;
    }

    void Start()
    {
        PickNewTargetPosition();
    }

    void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                PickNewTargetPosition();
            }
            return;
        }

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance < arriveDistance)
        {
            isWaiting = true;
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
            return;
        }

        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    void PickNewTargetPosition()
    {
        float halfWidth = areaSize.x * 0.5f;
        float halfDepth = areaSize.y * 0.5f;

        float randomX = Random.Range(-halfWidth, halfWidth);
        float randomZ = Random.Range(-halfDepth, halfDepth);

        targetPosition = new Vector3(
            areaCenter.x + randomX,
            transform.position.y,
            areaCenter.z + randomZ
        );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center;

        if (sharedAreaCenter != null)
            center = sharedAreaCenter.position;
        else
            center = Application.isPlaying ? areaCenter : transform.position;

        center.y = transform.position.y;

        Gizmos.DrawWireCube(center, new Vector3(areaSize.x, 0.1f, areaSize.y));
    }
}
