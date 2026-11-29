using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ProceduralClouds.Rendering.Pooling
{
    /// <summary>Grows to the largest cloud count seen and releases everything on dispose.</summary>
    public sealed class CloudObjectPool : IDisposable
    {
        private readonly List<CloudSlot> slots = new List<CloudSlot>();
        private readonly Material material;

        public CloudObjectPool(Material material)
        {
            this.material = material;
        }

        /// <summary>Number of slots in use; they are the first ones.</summary>
        public int ActiveCount { get; private set; }

        /// <summary>Number of slots created so far.</summary>
        public int Capacity => slots.Count;

        public CloudSlot this[int index] => slots[index];

        /// <summary>Creates missing slots and hides surplus ones. New slots start hidden.</summary>
        public void EnsureCount(int count)
        {
            while (slots.Count < count)
            {
                slots.Add(new CloudSlot(material));
            }

            for (var i = count; i < slots.Count; i++)
            {
                slots[i].SetVisible(false);
            }

            ActiveCount = count;
        }

        /// <summary>Marks every mesh, including hidden ones, as outdated.</summary>
        public void InvalidateMeshes()
        {
            for (var i = 0; i < slots.Count; i++)
            {
                slots[i].Signature = null;
            }
        }

        public void Dispose()
        {
            for (var i = 0; i < slots.Count; i++)
            {
                Release(slots[i].GameObject);
                Release(slots[i].Mesh);
            }

            slots.Clear();
            ActiveCount = 0;
        }

        private static void Release(Object target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }
}
