using UnityEngine;
using System.Collections;

public interface IHandItem
{
    IEnumerator PutAway();
    IEnumerator PullOut();
    public bool isActive();
}