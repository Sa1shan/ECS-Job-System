using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace _Source
{
    public class DebugGizmos : MonoBehaviour
    {
        public int DrawCount = 100;

        private void OnDrawGizmos()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null)
            {
                return;
            }
            var entityManager = world.EntityManager;
            var query = entityManager.CreateEntityQuery(typeof(LocalTransform), typeof(CircleMoveData));

            if (query.IsEmptyIgnoreFilter)
            {
                return;
            }
            var transforms = query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
            var moveDatas = query.ToComponentDataArray<CircleMoveData>(Allocator.Temp);

            Gizmos.color = Color.yellow;
            int count = Mathf.Min(DrawCount, transforms.Length);
            for (int i = 0; i < count; i++)
            {
                var pos = transforms[i].Position;
                var center = moveDatas[i].CenterPosition;
                Gizmos.DrawLine(center, pos);
                Gizmos.DrawWireSphere(center, 0.2f);
            }

            transforms.Dispose();
            moveDatas.Dispose();
        }
    }
}