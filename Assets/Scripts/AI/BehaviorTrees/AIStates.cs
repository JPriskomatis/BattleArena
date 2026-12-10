using System;
using Unity.Behavior;

[BlackboardEnum]
public enum AIStates
{
	Idle,
	Patrol,
	Chase,
	Attack,
	Hurt,
	Death
}
