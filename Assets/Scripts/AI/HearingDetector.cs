using Unity.Behavior;
using UnityEngine;

public class HearingDetector : MonoBehaviour
{
    [SerializeField] private float hearingMultiplier = 1f;

    private BehaviorGraphAgent agent;

    private void Awake() => agent = GetComponent<BehaviorGraphAgent>();

    public void OnNoiseHeard(Vector3 noisePosition, float noiseRadius)
    {
        float effective = noiseRadius * hearingMultiplier;
        if ((noisePosition - transform.position).sqrMagnitude > effective * effective) return;

        Debug.Log($"{name} heard something at {noisePosition}", this);

        if (agent == null) return;

        agent.SetVariableValue("NoisePosition", noisePosition);
        agent.SetVariableValue("HeardNoise", true);
    }
}