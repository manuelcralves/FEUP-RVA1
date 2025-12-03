using UnityEngine;

public class PlantGrowth : MonoBehaviour
{
    [Header("Growth Settings")]
    public float growthDuration = 5f;     // seconds to reach full size
    public Vector3 startScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Vector3 endScale = new Vector3(0.1f, 0.5f, 0.1f);

    private float _timer = 0f;

    private void Start()
    {
        // start tiny
        transform.localScale = startScale;
    }

    private void Update()
    {
        if (_timer < growthDuration)
        {
            _timer += Time.deltaTime;
            float t = Mathf.Clamp01(_timer / growthDuration);
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
        }
    }
}
