using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetCurrentState", story: "Set [CurrentState] to [NewState]", category: "Action", id: "98566424fb56c38faa651d606e5bc4d4")]
public partial class SetCurrentStateAction : Action
{
    [SerializeReference] public BlackboardVariable<AIStates> CurrentState;
    [SerializeReference] public BlackboardVariable<AIStates> NewState;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

