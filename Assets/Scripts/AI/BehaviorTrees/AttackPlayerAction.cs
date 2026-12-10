using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackPlayer", story: "Agent [attacks] Player", category: "Action", id: "bd265f3e97173a3c3f04cb17a8c9d05c")]
public partial class AttackPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<AttackAction> Attacks;
    protected override Status OnStart()
    {
        Attacks.Value.TryAttack();
        return Status.Success;
    }

}

