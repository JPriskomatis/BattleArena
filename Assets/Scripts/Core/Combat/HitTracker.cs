using System.Collections.Generic;

namespace BattleArena.Core
{
    // Remembers who was hit during one swing so nobody takes damage twice.
    public class HitTracker
    {
        private readonly HashSet<IDamageable> hits = new HashSet<IDamageable>();

        public int Count => hits.Count;

        public bool TryRegisterHit(IDamageable target) => target != null && hits.Add(target);

        public void Reset() => hits.Clear();
    }
}