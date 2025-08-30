using UnityEngine;
using System.Collections;

public class Square : MonoBehaviour
{
    private bool isMoving = false;
    private System.Action onDestroyCallback;
    private Vector3 targetPos;

    public void StartMovement(Vector3 target, System.Action destroyCallback)
    {
        targetPos = target;
        onDestroyCallback = destroyCallback;

        if (!isMoving)
        {
            StartCoroutine(MoveSquare());
        }
    }

    private IEnumerator MoveSquare()
    {
        isMoving = true;
        Vector3 currentPos = transform.position;
        float timeElapsed = 0;
        float timeToMove = 3;

        while (timeElapsed < timeToMove)
        {
            transform.position = Vector3.Lerp(currentPos, targetPos, timeElapsed / timeToMove);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        onDestroyCallback?.Invoke();

        Destroy(gameObject);
    }
}
