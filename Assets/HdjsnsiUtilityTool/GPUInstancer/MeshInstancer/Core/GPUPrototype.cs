using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Jobs;
namespace Hdjsnsi.GPUInstancer
{
    public class GPUPrototype : IDisposable
    {
        public GameObject prefab;
        public HashSet<Transform> InstanceTransforms = new HashSet<Transform>();
        public Mesh prototypeMesh;
        public Material[] prototypeMaterial;
        public RenderParams[] renderParams;
        public NativeArray<Matrix4x4> Matrices = new NativeArray<Matrix4x4>();
        public TransformAccessArray transformAccessArray = new TransformAccessArray();
        private bool needsRebuild = false;
        public void Initialize(GameObject prefab)
        {
            var meshsFilter = prefab.GetComponentsInChildren<MeshFilter>();
            var meshsRender = prefab.GetComponentsInChildren<MeshRenderer>();

            if (meshsRender.Length == 1 && meshsFilter.Length == 1)
            {
                this.prototypeMesh = meshsFilter[0].sharedMesh;
                this.prototypeMaterial = CreateInstancingMaterials(meshsRender[0].sharedMaterials);
                renderParams = new RenderParams[prototypeMaterial.Length];
                for (int i = 0; i < renderParams.Length; i++)
                {
                    renderParams[i] = DefaultRenderParams(prototypeMaterial[i]);
                }
                // GPUPrefab.OnRendering += OnPrefabRendering;
            }
            else
                Debug.LogError("This prefab have 2 MeshRenderer in child");

        }


        RenderParams DefaultRenderParams(Material mat)
        {
            RenderParams rp = new RenderParams(mat);
            rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            rp.receiveShadows = true;
            return rp;
        }

        Material[] CreateInstancingMaterials(Material[] originalMaterials)
        {
            Material[] instancingMaterials = new Material[originalMaterials.Length];
            
            for (int i = 0; i < originalMaterials.Length; i++)
            {
                if (originalMaterials[i] != null)
                {
                    // Tạo copy của material để không ảnh hưởng original
                    instancingMaterials[i] = new Material(originalMaterials[i]);
                    
                    // Check nếu shader hỗ trợ instancing
                    if (instancingMaterials[i].shader.name.Contains("Standard") || 
                        instancingMaterials[i].shader.name.Contains("URP") ||
                        instancingMaterials[i].shader.name.Contains("HDRP"))
                    {
                        // Enable GPU Instancing
                        instancingMaterials[i].enableInstancing = true;
                    }
                    else
                    {
                        Debug.LogWarning($"Shader '{instancingMaterials[i].shader.name}' may not support GPU Instancing. Consider using Standard or URP shaders.");
                    }
                }
            }
            return instancingMaterials;
        }

        void RebuildBuffer()
        {
            Dispose();
            InstanceTransforms.RemoveWhere(item => item == null);
            if (InstanceTransforms.Count > 0)
            {
                transformAccessArray = new TransformAccessArray(InstanceTransforms.ToArray());
                Matrices = new NativeArray<Matrix4x4>(InstanceTransforms.Count, Allocator.Persistent);
            }
        }
        
        // Event này gọi trên toàn cõi Prototype VD: 10 protottype khi trigger event sẽ call 10 lần dù có đúng Instance hay ko
        // void OnPrefabRendering(Transform instance,int prefabhashCode, bool IsRendering)
        // {
        //     if (prefabhashCode != prefab.GetHashCode())
        //     {
        //         Debug.LogError("Not this prefab");
        //         return;
        //     }
        //     if (IsRendering)
        //     {
        //         AddInstance(instance);
        //     }
        //     else
        //     {
        //         RemoveInstance(instance);
        //     }
        // }

        public void Dispose()
        {
            if (Matrices.IsCreated) Matrices.Dispose();
            if (transformAccessArray.isCreated) transformAccessArray.Dispose();
        }

        public override bool Equals(object obj)
        {
            if (obj is GPUPrototype other)
            {
                return prefab == other.prefab;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return prefab != null ? prefab.GetHashCode() : 0;
        }

        public bool AddInstance(Transform t)
        {
            if (InstanceTransforms.Add(t))
            {
                needsRebuild = true;
                return true;
            }
            else return false;
        }

        public void AddInstances(Transform[] t)
        {
            foreach (var item in t)
            {
                InstanceTransforms.Add(item);
            }
            needsRebuild = true;
        }
        public bool RemoveInstance(Transform t)
        {
            if (InstanceTransforms.Remove(t))
            {
                needsRebuild = true;
                return true;
            }
            else return false;
        }

        public void RebuildIfNeed()
        {
            if (needsRebuild)
            {
                RebuildBuffer();
                needsRebuild = false;
            }
        }
        
    }
}




