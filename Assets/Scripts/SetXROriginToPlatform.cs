using UnityEngine;

public class SetXROriginToPlatform : MonoBehaviour
{
    [SerializeField] private Transform targetPlatform;
    [SerializeField] private bool useTeleportAnchor = false;

    private void Start()
    {
        if (useTeleportAnchor)
        {
            GameObject anchor = GameObject.Find("Teleport Anchor");
            if (anchor != null)
            {
                targetPlatform = anchor.transform;
            }
        }

        if (targetPlatform != null)
        {
            transform.position = targetPlatform.position;
            Vector3 eulerAngles = targetPlatform.eulerAngles;
            transform.rotation = Quaternion.Euler(0, eulerAngles.y, 0);
        }
        else
        {
            Debug.LogWarning("Target platform is not assigned!");
        }
    }
}
