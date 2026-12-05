using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{

    private bool locked = false;
    public UnityEvent onEnter;

    private void OnTriggerEnter(Collider other)
    {
        if (locked) return;

        StartCoroutine(InvokeWithCD());
    }
    private IEnumerator InvokeWithCD()
    {
        locked = true;
        onEnter?.Invoke();
        yield return null;

        Destroy(gameObject);
    }
}
