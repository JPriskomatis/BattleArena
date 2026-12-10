using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RangeDetector", story: "Update [Detect] Player and assign [Target]", category: "Action", id: "a42daadd271703f7b7606c8e9c09f06e")]
public partial class RangeDetectorAction : Action
{
    [SerializeReference] public BlackboardVariable<DetectPlayer> Detect;
    [SerializeReference] public BlackboardVariable<GameObject> Target;


    protected override Status OnUpdate()
    {
        Target.Value = Detect.Value.UpdateDetector();
        return  Target.Value == null ? Status.Failure : Status.Success;
    }

}

