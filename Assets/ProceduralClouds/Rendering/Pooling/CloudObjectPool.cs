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

        /// <summary>
        /// Activates one slot per signature, creating missing ones, and reorders them so that a mesh already
        /// built for a signature moves to its index. Surplus slots are hidden but keep their mesh. New slots
        /// start hidden.
        /// </summary>
        public void Arrange(IReadOnlyList<int> signatures)
        {
            while (slots.Count < signatures.Count)
            {
                slots.Add(new CloudSlot(material));
            }

            for (var i = 0; i < signatures.Count; i++)
            {
                MoveMatchingSlot(i, signatures);
            }

            for (var i = signatures.Count; i < slots.Count; i++)
            {
                slots[i].SetVisible(false);
            }

            ActiveCount = signatures.Count;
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

        // Clouds change index when others appear or vanish, so meshes are matched by content, not position.
        // A linear search stays cheap at the simulation's limit of 512 clouds.
        private void MoveMatchingSlot(int target, IReadOnlyList<int> signatures)
        {
            if (slots[target].Signature == signatures[target])
            {
                return;
            }

            for (var i = 0; i < slots.Count; i++)
            {
                // An earlier slot that matches its own index is already taken.
                var isTaken = i < target && slots[i].Signature == signatures[i];
                if (!isTaken && slots[i].Signature == signatures[target])
                {
                    (slots[i], slots[target]) = (slots[target], slots[i]);
                    return;
                }
            }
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
