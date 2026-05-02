using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Tasks.Movement;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//这个任务脚本的作用就是控制游戏物体到达目标位置
public class MySeek : Action // 这个任务的调用是由behavior designer行为是控制的
{
    public SharedTransform target; // 这个是我们要到达的目的地
    public float Speed = 6f;
    public float arriveDistance = 0.1f;
    private float aqrArriveDistance;

    public override void OnStart()
    {
        aqrArriveDistance = arriveDistance * arriveDistance;
    }
    public override TaskStatus OnUpdate() //调用频率和unity里面的帧率保持一致
    {
        if(target == null)
        {
            return TaskStatus.Failure;
        }

        transform.LookAt(target.Value.position); //直接朝向目标位置
        transform.position =  Vector3.MoveTowards(transform.position, target.Value.position, Speed * Time.deltaTime);
        if ((target.Value.position - transform.position).sqrMagnitude < aqrArriveDistance)
        {
            //如果 距离目标位置的距离比较小，认为到达了目标位置，直接return成功
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
