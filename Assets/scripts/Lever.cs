using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Lever : MonoBehaviour, IPointerDownHandler
{
    public SlotMachine slotMachine;      // the SlotMachine object
    public float pullDistance = 2.7f;    // how far the lever travels down (Unity units)
    public float pullTime = 0.25f;       // seconds to pull down
    public float returnTime = 0.5f;      // seconds to come back up

    Vector3 startPos;
    Coroutine moving;

    void Awake()
    {
        startPos = transform.position;
    }

    // Runs when the player clicks the lever
    public void OnPointerDown(PointerEventData eventData)
    {
        slotMachine.Spin();
    }

    public void PullDown()
    {
        MoveTo(startPos + Vector3.down * pullDistance, pullTime);
    }

    public void ReleaseUp()
    {
        MoveTo(startPos, returnTime);
    }

    void MoveTo(Vector3 target, float time)
    {
        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(MoveRoutine(target, Mathf.Max(time, 0.01f)));
    }

    IEnumerator MoveRoutine(Vector3 target, float time)
    {
        Vector3 from = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / time;
            // SmoothStep makes it start and end gently instead of moving at a constant speed
            transform.position = Vector3.Lerp(from, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.position = target;
    }
}