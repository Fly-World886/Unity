using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyCanSeeObject : Conditional
{
    public Transform[] targets;//判断是否是在视野内的目标
    public float fieldOfViewAngle = 90;
    public float viewDistance = 7;

    public SharedTransform target;
    public override TaskStatus OnUpdate()
    {
        if (targets == null) return TaskStatus.Failure;

        foreach(var target in targets)
        {
            float distance = (target.position - transform.position).magnitude;
            float angle = Vector3.Angle(transform.forward, target.position - transform.position);
            if (distance < viewDistance && angle < fieldOfViewAngle * 0.5)
            {
                this.target.Value = target;
                return TaskStatus.Success;
            }
        }
        return TaskStatus.Failure;
    }
}
