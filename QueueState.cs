using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;

public class QueueState : MonoBehaviour
{
    public static bool isChangingState = false;
    public List<IHandItem> interfaces = new List<IHandItem>();
    private IHandItem savedItem;

    // Use this bool so you cannot enable any new process
    public static bool canChangeState = true;

    public void Start()
    {
        FindInterfaces();
    }

    // Finds all script instances that include IHandItem interface
    public void FindInterfaces()
    {
        var items = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IHandItem>();
        foreach (IHandItem item in items)
            if (!interfaces.Contains(item))
                interfaces.Add(item);
    }

    public IEnumerator Queue(Func<IEnumerator> method)
    {
        if (isChangingState || !canChangeState)
            yield break;

        // Find items 
        FindInterfaces();

        isChangingState = true;
        foreach (IHandItem item in interfaces)
        {
            if (item.isActive())
            {
                savedItem = item;

                // So if opening a door puts a item away it does not make any sound
                if (method == null && savedItem != null)
                    WeaponManager.doorOpen = true;

                yield return StartCoroutine(item.PutAway());
            }
        }

        if (method != null)
            yield return StartCoroutine(method());

        if (method == null && savedItem != null)
            yield return StartCoroutine(savedItem.PullOut());

        savedItem = null;
        isChangingState = false;
    }
}