using System;
using Unity.Collections;
using Unity.Burst;
using UnityEngine;
using UnityEngine.Jobs;
namespace Hdjsnsi.GPUInstancer.Jobs
{
    [BurstCompile]
    public struct GPUInstanceTransformJob : IJobParallelForTransform
    {
        [WriteOnly] public NativeArray<Matrix4x4> instanceMatrices;
        public void Execute(int index, TransformAccess transform)
        {
            instanceMatrices[index] = transform.localToWorldMatrix;
        }
    }
}

