using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class MoveSpeedAuthoring : MonoBehaviour
{
    public float value;
    //public Quaternion thisRotation;
    //public Quaternion thisPosition;
    //public Quaternion targetRotation;
    //public Quaternion targetPosition;
    public LocalTransform thisTransform;
    public Transform targetTransform;

    public void Start()
    {
        //thisRotation = localTransform.Rotation;
        //thisPosition = localTransform.Position;
        //thisTransform = localTransform;
        if (targetTransform == null)
        {
            //targetTransform = thisTransform;
            //GameObject go = GameObject.FindGameObjectWithTag("Player");
            //targetTransform = go.transform;
        }
    }

    private class Baker : Baker<MoveSpeedAuthoring>
    {
        public override void Bake(MoveSpeedAuthoring authoring)
        {
            /*GameObject go = GameObject.FindGameObjectWithTag("Player");
            target = go.transform;*/

            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new MoveSpeed {
                value = authoring.value
                //thisTransform = authoring.thisTransform
                //targetTransform = authoring.targetTransform
                //thisRotation = authoring.thisRotation,
                //thisPosition = authoring.thisPosition,
                //targetRotation = authoring.targetRotation,
                //targetPosition = authoring.targetPosition,
            });
            /*AddComponent(entity, new RotateSpeed { Value = authoring.Value});
            AddComponent(entity, new ThisRotation { thisRotation = authoring.thisRotation });
            AddComponent(entity, new ThisPosition { thisPosition = authoring.thisPosition });
            AddComponent(entity, new TargetRotation { targetRotation = authoring.targetRotation });
            AddComponent(entity, new TargetPosition { targetPosition = authoring.targetPosition });*/
        }
    }

}

/*public struct RotateSpeed : IBufferElementData
{
    public float Value;
    public Transform myTransform;
    public Transform target;
}*/

public struct MoveSpeed : IComponentData
{
    public float value;
    //public LocalTransform thisTransform;
    //public Transform targetTransform;
    //public Quaternion thisRotation;
    //public Quaternion thisPosition;
    //public Quaternion targetRotation;
    //public Quaternion targetPosition;
}
/*public struct ThisRotation : IComponentData
{
    public Vector3 thisRotation;
}
public struct ThisPosition : IComponentData
{
    public Vector3 thisPosition;
}
public struct TargetRotation : IComponentData
{
    public Vector3 targetRotation;
}
public struct TargetPosition : IComponentData
{
    public Vector3 targetPosition;
}*/