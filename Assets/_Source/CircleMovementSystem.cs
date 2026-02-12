using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace _Source
{
    [BurstCompile]
    public partial struct CircleMovementSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float elapsedTime = (float)SystemAPI.Time.ElapsedTime;
            
            new MoveJob
            {
                Time = elapsedTime
            }.ScheduleParallel(); 
        }
    }

    [BurstCompile]
    public partial struct MoveJob : IJobEntity
    {
        public float Time;
        private void Execute(ref LocalTransform transform, in CircleMoveData moveData)
        {
            float x = math.cos(Time * moveData.MoveSpeed) * moveData.Radius;
            float z = math.sin(Time * moveData.MoveSpeed) * moveData.Radius;
            transform.Position = moveData.CenterPosition + new float3(x, 0, z);
        }
    }
}