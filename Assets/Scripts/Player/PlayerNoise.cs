using BattleArena.Core;
using UnityEngine;

public class PlayerNoise : MonoBehaviour
{
    [Header("Noise")]
    [SerializeField] private float runNoiseRadius = 8f;
    [SerializeField] private float noiseSpeedMargin = 0.1f;

    public float CurrentNoiseRadius { get; private set; }
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private float emitInterval = 0.2f;

    private float nextEmitTime;
    private readonly Collider[] hits = new Collider[16];

    public void UpdateNoise(float currentSpeed, float walkSpeed)
    {
        CurrentNoiseRadius = NoiseRules.NoiseRadius(currentSpeed, walkSpeed, noiseSpeedMargin, runNoiseRadius);

        if (CurrentNoiseRadius > 0f && Time.time >= nextEmitTime)
        {
            nextEmitTime = Time.time + emitInterval;
            EmitNoise();
        }
    }

    private void EmitNoise()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, CurrentNoiseRadius, hits, enemyMask);

        for (int i = 0; i < count; i++)
        {
            var ear = hits[i].GetComponentInParent<HearingDetector>();
            if (ear != null) ear.OnNoiseHeard(transform.position, CurrentNoiseRadius);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, runNoiseRadius);
    }
}