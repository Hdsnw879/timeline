using Hdjsnsi.StateMachine.Sample.Enemy;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public Transform player;
    public Skeleton[] enemies;
    public bool UseManage;

    NativeArray<Vector3> enemyPositions;
    NativeArray<float> distances;

    void Start()
    {
        enemies = FindObjectsByType<Skeleton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        enemyPositions = new NativeArray<Vector3>(enemies.Length, Allocator.Persistent);
        distances = new NativeArray<float>(enemies.Length, Allocator.Persistent);
    }

    void Update()
    {
        if (!UseManage) return;
        // Copy positions
        for (int i = 0; i < enemies.Length; i++)
            enemyPositions[i] = enemies[i].transform.position;

        // Job tính khoảng cách song song
        var job = new DistanceJob
        {
            playerPos = player.position,
            enemyPositions = enemyPositions,
            distances = distances
        };

        JobHandle handle = job.Schedule(enemies.Length, 64);
        handle.Complete();

        // Apply kết quả
        for (int i = 0; i < enemies.Length; i++)
        {
            float d = distances[i];
            if (d < enemies[i].aggroRange)
            {
                enemies[i].agent.SetDestination(player.position);
            }
        }
    }

    void OnDestroy()
    {
        if (enemyPositions.IsCreated) enemyPositions.Dispose();
        if (distances.IsCreated) distances.Dispose();
    }

    [BurstCompile]
    struct DistanceJob : IJobParallelFor
    {
        public Vector3 playerPos;
        [ReadOnly] public NativeArray<Vector3> enemyPositions;
        public NativeArray<float> distances;

        public void Execute(int index)
        {
            distances[index] = Vector3.Distance(enemyPositions[index], playerPos);
        }
    }
}
