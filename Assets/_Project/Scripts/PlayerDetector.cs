using UnityEngine;
using UnityEngine.Events;
public class PlayerDetector : MonoBehaviour
{
    public UnityEvent onPlayerDetect;
    public string subtitleText;
    public float subtitleTime;

    public bool reusable;
    bool used;

    private void OnTriggerEnter(Collider other)
    {
        if(used || other.gameObject != GameControllerScript.instance.player)
        {
            return;
        }
        if(!string.IsNullOrEmpty(subtitleText) && subtitleTime > 0f)
        {
            SubtitileController.instance.DoSubtitle(subtitleText, subtitleTime);
        }
        if (!reusable) {
            used = true;
        }
        onPlayerDetect.Invoke();
    }
}
