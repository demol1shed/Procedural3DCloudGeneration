using UnityEngine;

namespace ProceduralClouds.Rendering.Pooling
{
    /// <summary>One pooled cloud: a hidden scene object with a mesh that is refilled, never replaced.</summary>
    public sealed class CloudSlot
    {
        internal const string ObjectName = "Pooled Cloud";
        internal const string MeshName = "Pooled Cloud Mesh";

        internal CloudSlot(Material material)
        {
            Mesh = new Mesh { name = MeshName, hideFlags = HideFlags.DontSave };
            Mesh.MarkDynamic();

            // A root object, never saved: Unity refuses to destroy children while their parent is deactivating.
            GameObject = new GameObject(ObjectName) { hideFlags = HideFlags.HideAndDontSave };
            GameObject.AddComponent<MeshFilter>().sharedMesh = Mesh;
            GameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            GameObject.SetActive(false);
            Transform = GameObject.transform;
        }

        public GameObject GameObject { get; }

        public Transform Transform { get; }

        public Mesh Mesh { get; }

        /// <summary>Identifies the blueprint the mesh was built from. Null while it has to be rebuilt.</summary>
        public int? Signature { get; set; }

        public void SetVisible(bool isVisible)
        {
            if (GameObject.activeSelf != isVisible)
            {
                GameObject.SetActive(isVisible);
            }
        }
    }
}
