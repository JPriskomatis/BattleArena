
using UnityEngine;

public class LineOfSightDetector : MonoBehaviour
{
    [SerializeField] private LayerMask detectionMask;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float detectionHeight = 3f;

    [SerializeField] private bool showDebugVisuals = true;
    [SerializeField] GameObject detectedObject;


    public GameObject PerformDetection(GameObject potentialTarget)
    {
        if (potentialTarget == null) return null;

        Vector3 origin = transform.position + Vector3.up * detectionHeight;
        Vector3 direction = (potentialTarget.transform.position - origin).normalized;

        if (Physics.Raycast(origin, direction, out RaycastHit hit,
            detectionRange, detectionMask))
        {
            if (hit.collider.gameObject == potentialTarget)
            {
                detectedObject = hit.collider.gameObject;
                if (showDebugVisuals && enabled)
                    Debug.DrawLine(origin, hit.point, Color.green, 0.1f);

                return potentialTarget;
            }

            if (showDebugVisuals && enabled)
                Debug.DrawLine(origin, hit.point, Color.red, 0.1f);

            return null;
        }
        if (showDebugVisuals && enabled)
            Debug.DrawRay(origin, direction * detectionRange, Color.red, 0.1f);

        return null;
    }

}
