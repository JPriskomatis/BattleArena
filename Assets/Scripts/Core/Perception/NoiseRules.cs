namespace BattleArena.Core
{
    public static class NoiseRules
    {
        public static float NoiseRadius(float currentSpeed, float walkSpeed, float speedMargin, float runNoiseRadius)
        {
            return currentSpeed > walkSpeed + speedMargin ? runNoiseRadius : 0f;
        }
    }
}