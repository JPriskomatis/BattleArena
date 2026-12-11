// Assets/Scripts/Core/Camera/CameraZoom.cs
using UnityEngine;

namespace BattleArena.Core
{
    public static class CameraZoom
    {
        // Positive input zooms in (smaller radius), negative zooms out.
        public static float TargetRadius(float currentRadius, float input, float zoomSpeed,
                                         float minDistance, float maxDistance)
        {
            return Mathf.Clamp(currentRadius - input * zoomSpeed, minDistance, maxDistance);
        }
    }
}