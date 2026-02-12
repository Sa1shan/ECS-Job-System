using Unity.Entities;
using UnityEngine;

namespace _Source
{
    public class SpawnerAuthoring : MonoBehaviour
    {
        public GameObject PrefabToSpawn;
        public int GridWidth = 225; 
        public int GridHeight = 225;
        public float Spacing = 1.5f;

        class Baker : Baker<SpawnerAuthoring>
        {
            public override void Bake(SpawnerAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new SpawnerConfig
                {
                    Prefab = GetEntity(authoring.PrefabToSpawn, TransformUsageFlags.Dynamic),
                    GridWidth = authoring.GridWidth,
                    GridHeight = authoring.GridHeight,
                    Spacing = authoring.Spacing
                });
            }
        }
    }

    public struct SpawnerConfig : IComponentData
    {
        public Entity Prefab;
        public int GridWidth;
        public int GridHeight;
        public float Spacing;
    }
}