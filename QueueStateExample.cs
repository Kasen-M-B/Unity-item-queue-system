using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class QueueStateExample : MonoBehaviour, IHandItem
{
    [Header("Assignables")]
    public QueueState queueState;
    public HandManager handManager;
    public string animatorPositionIndex = "Flashlight_Position";

    [Header("Bools")]
    public bool active;

    public void ToggleLight(InputAction.CallbackContext context)
    {
        if (context.performed && QueueState.canChangeState)
        {
            if (active)
                StartCoroutine(PutAway());
            else if (!active)
                StartCoroutine(queueState.Queue(PullOut));
        }
    }

    public IEnumerator PutAway()
    {
        // Tell queue state that we cannot change states because we are putting away a item
        QueueState.canChangeState = false;

        // Visuals
        StartCoroutine(handManager.PutAwayItemInHand());

        // Wait
        yield return new WaitForSeconds(0.5f);

        // Done
        QueueState.canChangeState = true;
        active = false;
    }

    public IEnumerator PullOut()
    {
        // Visuals
        handManager.AnimateHand("Equip", animatorPositionIndex);
        active = true;

        // Wait
        yield return new WaitForSeconds(1f);
    }

    public bool isActive()
    {
        return active;
    }
}