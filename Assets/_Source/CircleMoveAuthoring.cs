using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace _Source
{
    public class CircleMoveAuthoring : MonoBehaviour
    {
        public float MoveSpeed = 2f;
        public float Radius = 5f;
        
        class Baker : Baker<CircleMoveAuthoring>
        {
            public override void Bake(CircleMoveAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(entity, new CircleMoveData
                {
                    MoveSpeed = authoring.MoveSpeed,
                    Radius = authoring.Radius,
                    CenterPosition = float3.zero 
                });
            }
        }
    }
}