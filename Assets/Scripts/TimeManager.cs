using UnityEngine;
using System.Collections.Generic;

public class TimeManager : MonoBehaviour
{
    private List<ITimeTracker> timeListeners = new List<ITimeTracker>();

    public static TimeManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void RegisterTracker(ITimeTracker tracker)
    {
        if (!timeListeners.Contains(tracker))
        {
            timeListeners.Add(tracker);
        }
    }

    public void UnregisterTracker(ITimeTracker tracker)
    {
        if (timeListeners.Contains(tracker))
        {
            timeListeners.Remove(tracker);
        }
    }

    private void Update()
    {
        for (int i = timeListeners.Count - 1; i >= 0; i--)
        {
            timeListeners[i].OnTimeTick(Time.deltaTime);
        }
    }
}