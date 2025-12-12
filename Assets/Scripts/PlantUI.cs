using UnityEngine;
using UnityEngine.UI;

public class PlantUI : MonoBehaviour
{
    [Header("UI References")]
    public Image fillImage;
    public Canvas canvas;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        fillImage.raycastTarget = false;
        if(TryGetComponent(out Image bg)) bg.raycastTarget = false;
    }

    void Update()
    {
        if (mainCamera != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
        }
    }

    public void UpdateProgress(float value)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = value;
        }
    }

    public void Toggle(bool state)
    {
        if (canvas != null) canvas.enabled = state;
        else gameObject.SetActive(state);
    }
}