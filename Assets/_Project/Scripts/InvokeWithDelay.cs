using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class InvokeWithDelay : MonoBehaviour
{
    [SerializeField] float delay;
    public UnityEvent unityEvent;

    public void InvokeDelay()
    {
        unityEvent?.Invoke();
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(delay);
        unityEvent?.Invoke();
    }
}
