using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using Hdjsnsi.GPUInstancer.Jobs;

namespace Hdjsnsi.GPUInstancer
{
    public static class GPUManager
    {
        readonly static HashSet<GPUPrototype> prototypes = new HashSet<GPUPrototype>();
        private static bool isInitialized = false;
        static void Rendering(Camera cam)
        {
            // Safety check in case materials were destroyed
            if (!Application.isPlaying) return;

            foreach (var prototype in prototypes)
            {
                if (prototype != null)
                {
                    RenderPerPrototype(prototype);
                }
            }
        }

        static void RenderPerPrototype(GPUPrototype prototype)
        {
            prototype.RebuildIfNeed();
            if (prototype.Matrices.Length == 0 || !prototype.transformAccessArray.isCreated || prototype.transformAccessArray.length == 0)
            {
                return;
            }

            var job = new GPUInstanceTransformJob
            {
                instanceMatrices = prototype.Matrices,
            }.Schedule(prototype.transformAccessArray);
            job.Complete();

            for (int i = 0; i < prototype.prototypeMesh.subMeshCount; i++)
            {
                Graphics.RenderMeshInstanced(prototype.renderParams[i], prototype.prototypeMesh, i, prototype.Matrices);
            }
        }

        static void AwakeRendering()
        {
            if (!isInitialized)
            {
                Camera.onPreCull -= Rendering;
                Camera.onPreCull += Rendering;
                isInitialized = true;

                // Đăng ký cleanup khi exit Play Mode
#if UNITY_EDITOR
                UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
#endif
            }
        }

#if UNITY_EDITOR
        private static void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange state)
        {
            if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode)
            {
                Shutdown();
            }
        }
#endif

        public static void Shutdown()
        {
            if (isInitialized)
            {
                // Unregister camera event
                Camera.onPreCull -= Rendering;
                isInitialized = false;

                // Dispose all prototypes
                foreach (var prototype in prototypes)
                {
                    prototype?.Dispose();
                }
                prototypes.Clear();

#if UNITY_EDITOR
                UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
#endif

                Debug.Log("GPUManager: Cleaned up successfully");
            }
        }
        static GPUPrototype GetOrCreatePrototype(GameObject prefab)
        {
            GPUPrototype newPrototype = new GPUPrototype { prefab = prefab };

            if (prototypes.Add(newPrototype))
            {
                newPrototype.Initialize(prefab);
                return newPrototype;
            }
            else
            {
                prototypes.TryGetValue(newPrototype, out var existingPrototype);
                newPrototype.Dispose(); // Dispose temporary prototype
                return existingPrototype;
            }
        }
        static void DisableRenderComponent(GameObject Instance)
        {
            Instance.GetComponentInChildren<MeshRenderer>().enabled = false;
        }


        public static GameObject Instantiate(GameObject prefab)
        {
            GPUPrototype newPrototype = GetOrCreatePrototype(prefab);

            GameObject newInstance = GameObject.Instantiate(prefab);
            var gpuPrefab = newInstance.AddComponent<GPUPrefab>();
            gpuPrefab.SetPrefabPrototype(prefab);
            DisableRenderComponent(newInstance);
            newPrototype.AddInstance(newInstance.transform);
            AwakeRendering();
            return newInstance;
        }

        public static GameObject[] Instantiate(GameObject prefab, int count)
        {
            GPUPrototype newPrototype = GetOrCreatePrototype(prefab);
            GameObject[] newInstances = new GameObject[count];
            for (int i = 0; i < count; i++)
            {
                newInstances[i] = GameObject.Instantiate(prefab);
                var gpuPrefab = newInstances[i].AddComponent<GPUPrefab>();
                gpuPrefab.SetPrefabPrototype(prefab);
                DisableRenderComponent(newInstances[i]);
                newPrototype.AddInstance(newInstances[i].transform);
            }
            AwakeRendering();
            return newInstances;
        }

        //Tránh tạo new liên tục
        private static GPUPrototype queryPrototype = new GPUPrototype();
        public static void OnRenderingEvent(GameObject prefab, Transform instance, bool IsRendering)
        {
            queryPrototype.prefab = prefab;
            if (!prototypes.TryGetValue(queryPrototype, out var existing))
            {
                if (Application.isPlaying)
                {
                    Debug.LogError($"PlayMode Error OnRenderingEvent null {IsRendering}");
                }
                return;
            }

            if (IsRendering)
            {
                existing.AddInstance(instance);
            }
            else
            {
                existing.RemoveInstance(instance);
            }
        }

    }
}



