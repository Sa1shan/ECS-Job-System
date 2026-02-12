using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace _Source
{
    public partial struct SpawnerSystem : ISystem
    {
        public void OnCreate(ref SystemState state) 
        { 
            state.RequireForUpdate<SpawnerConfig>();
        }

        public void OnUpdate(ref SystemState state)
        {
            state.Enabled = false; 
            var config = SystemAPI.GetSingleton<SpawnerConfig>();
            var totalCount = config.GridWidth * config.GridHeight;
            var entities = new NativeArray<Entity>(totalCount, Allocator.Temp);
            state.EntityManager.Instantiate(config.Prefab, entities);
            
            int index = 0;
            for (int x = 0; x < config.GridWidth; x++)
            {
                for (int z = 0; z < config.GridHeight; z++)
                {
                    Entity entity = entities[index];
                    float3 spawnPos = new float3(x * config.Spacing, 0, z * config.Spacing);
                    
                    state.EntityManager.SetComponentData(entity, LocalTransform.FromPosition(spawnPos));
                    var moveData = state.EntityManager.GetComponentData<CircleMoveData>(entity);
                    moveData.CenterPosition = spawnPos; 
                    state.EntityManager.SetComponentData(entity, moveData);

                    index++;
                }
            }
            entities.Dispose(); 
        }
    }
}