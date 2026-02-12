using Unity.Entities;
using Unity.Mathematics;

namespace _Source
{
    public struct CircleMoveData : IComponentData
    {
        public float MoveSpeed;
        public float Radius;
        public float3 CenterPosition; 
    }
}