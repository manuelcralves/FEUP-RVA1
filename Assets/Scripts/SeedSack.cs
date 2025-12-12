using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SeedSack : MonoBehaviour
{
    [Header("Seed Setup")]
    public GameObject seedPrefab;
    public int maxSeeds = -1;

    private int _spawnedCount = 0;
    private XRSimpleInteractable m_SackInteractable;

    private void Awake()
    {
        m_SackInteractable = GetComponent<XRSimpleInteractable>();
    }

    public void SpawnSeed(SelectEnterEventArgs args)
    {
        if (seedPrefab == null) return;
        if (maxSeeds >= 0 && _spawnedCount >= maxSeeds) return;

        var interactor = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor;
        if (interactor == null)
        {
            Debug.LogWarning("SeedSack: interactor não é IXRSelectInteractor.");
            return;
        }

        var manager = args.manager;
        if (manager == null)
        {
            Debug.LogWarning("SeedSack: manager é null.");
            return;
        }

        Transform interactorTransform = interactor.transform;

        GameObject newSeed = Instantiate(
            seedPrefab,
            interactorTransform.position,
            interactorTransform.rotation
        );
        _spawnedCount++;

        var grab = newSeed.GetComponent<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogWarning("SeedSack: o prefab da seed não tem XRGrabInteractable.");
            return;
        }

        IXRSelectInteractable seedInteractable = grab;
        IXRSelectInteractable sackInteractable = args.interactableObject;

        manager.SelectExit(interactor, sackInteractable);
        manager.SelectEnter(interactor, seedInteractable);

        if (m_SackInteractable != null)
            StartCoroutine(DisableSackOneFrame());
    }

    private IEnumerator DisableSackOneFrame()
    {
        m_SackInteractable.enabled = false;
        yield return null;
        m_SackInteractable.enabled = true;
    }
}
