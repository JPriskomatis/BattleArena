
using UnityEngine;
using Unity.Cinemachine;

#if UNITY_EDITOR
using UnityEditor;
#endif
public class LineOfSightDetector : MonoBehaviour
{
    [SerializeField] private LayerMask detectionMask;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float detectionHeight = 3f;
    [SerializeField, Range(1f, 360f)] private float fieldOfView = 90f;

    [Header("Debugging Settings")]
    [SerializeField] private bool showDebugVisuals = true;

    [Range(0f, 1f)]
    [SerializeField] private float alphaValue = 0.25f;


    public GameObject PerformDetection(GameObject potentialTarget)
    {
        if (potentialTarget == null) return null;

        Vector3 origin = transform.position + Vector3.up * detectionHeight;
        Vector3 toTarget = potentialTarget.transform.position - origin;

        // Field of view check (horizontal only, so height difference doesn't matter)
        Vector3 flatToTarget = Vector3.ProjectOnPlane(toTarget, Vector3.up);
        Vector3 flatForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        if (flatToTarget.sqrMagnitude > 0.0001f &&
            Vector3.Angle(flatForward, flatToTarget) > fieldOfView * 0.5f)
        {
            return null; // outside the cone
        }

        Vector3 direction = toTarget.normalized;

        if (Physics.Raycast(origin, direction, out RaycastHit hit,
            detectionRange, detectionMask))
        {
            if (hit.collider.gameObject == potentialTarget)
            {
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


    private void OnDrawGizmosSelected()
    {
        // Start the detection cone at detectionHeight
        Vector3 origin = transform.position + Vector3.up * detectionHeight;

        Vector3 leftPoint = origin +
            Quaternion.Euler(0, -fieldOfView / 2f, 0) *
            transform.forward * detectionRange;

        Vector3 rightPoint = origin +
            Quaternion.Euler(0, fieldOfView / 2f, 0) *
            transform.forward * detectionRange;

#if UNITY_EDITOR
        Color previousColor = Handles.color;

        // Filled semi-transparent red triangle
        Handles.color = new Color(1f, 0f, 0f, alphaValue);
        Handles.DrawAAConvexPolygon(origin, leftPoint, rightPoint);

        // Red outline
        Handles.color = Color.red;
        Handles.DrawLine(origin, leftPoint);
        Handles.DrawLine(origin, rightPoint);
        Handles.DrawLine(leftPoint, rightPoint);

        Handles.color = previousColor;
#endif
    }

}
