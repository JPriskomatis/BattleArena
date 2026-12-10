using System;
using Unity.Behavior;

[BlackboardEnum]
public enum AIStates
{
	Idle,
	Patrol,
	Investigate,
	Chase,
	Attack,
	Hurt,
	Death
}
