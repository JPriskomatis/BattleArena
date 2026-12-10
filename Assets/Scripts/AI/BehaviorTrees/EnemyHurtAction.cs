using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyHurt", story: "[Enemy] got Hit", category: "Action", id: "4a5e366ac21653d77819950f1c11e55d")]
public partial class EnemyHurtAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyAIBrain> Enemy;
    protected override Status OnStart()
    {
        return Status.Running;
    }
}

