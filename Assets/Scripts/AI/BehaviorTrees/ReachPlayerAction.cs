using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Reach Player", story: "Check if [Agent] reached player", category: "Action", id: "52683973f1b03c94d84328d971d12b3b")]
public partial class ReachPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<AIMovement> Agent;

    protected override Status OnUpdate()
    {
        if (Agent.Value.HasReachedPlayer())
        {
            Agent.Value.StopMovement();
            Debug.Log("GRAPH: reached player");
            return Status.Success;
        }

        Agent.Value.MoveToPlayer();

        return Status.Running;
    }

    //protected override Status OnUpdate()
    //{
    //    return Status.Success;
    //}

    //protected override void OnEnd()
    //{
    //}
}

