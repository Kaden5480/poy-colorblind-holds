using System.Collections.Generic;

using BepInEx.Configuration;
using UnityEngine;

namespace ColorblindHolds {
    internal static class Highlighter {
        private static List<Visual> visuals = new List<Visual>();

        private static Dictionary<string, ConfigEntry<bool>> tags
            = new Dictionary<string, ConfigEntry<bool>>() {
            { "Climbable",          Config.climbable          },
            { "ClimbableMicroHold", Config.climbableMicroHold },
            { "ClimbablePitch",     Config.climbablePitch     },
            { "ClimbableRigidbody", Config.climbableRigidbody },
            { "Crack",              Config.crack              },
            { "Ice",                Config.ice                },
            { "PinchHold",          Config.pinchHold          },
            { "Volume",             Config.volume             },
        };

        private static void UpdateVisual(Visual visual) {
            if (Config.enabled.Value == false) {
                visual.Disable();
                return;
            }

            if (tags.TryGetValue(visual.tag, out ConfigEntry<bool> enabled) == false
                || enabled.Value == false
            ) {
                visual.Disable();
                return;
            }

            visual.Enable();
        }

        internal static void UpdateVisuals() {
            foreach (Visual visual in visuals) {
                UpdateVisual(visual);
            }
        }

        private static void CacheBox(GameObject obj, string tag, BoxCollider collider) {
            GameObject child = GameObject.CreatePrimitive(PrimitiveType.Cube);
            child.name = "Visual";

            GameObject.DestroyImmediate(child.GetComponent<BoxCollider>());
            child.transform.SetParent(obj.transform);
            child.transform.localRotation = Quaternion.identity;
            child.transform.localPosition = collider.center;
            child.transform.localScale = collider.size;

            visuals.Add(new Visual(obj, child, tag));
        }

        private static void CacheCapsule(GameObject obj, string tag, CapsuleCollider collider) {
            GameObject child = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            GameObject.DestroyImmediate(child.GetComponent<CapsuleCollider>());
            child.name = "Visual";

            child.transform.SetParent(obj.transform);
            child.transform.localPosition = collider.center;
            child.transform.localScale = new Vector3(
                collider.radius * 2,
                collider.height / 2,
                collider.radius * 2
            );

            switch (collider.direction) {
                case 0:
                    child.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    break;
                case 1:
                    child.transform.localRotation = Quaternion.identity;
                    break;
                case 2:
                    child.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    break;
            }

            visuals.Add(new Visual(obj, child, tag));
        }

        private static void CacheMesh(GameObject obj, string tag) {
            MeshCollider parentCollider = obj.GetComponent<MeshCollider>();
            MeshFilter parentFilter = obj.GetComponent<MeshFilter>();

            GameObject child = new GameObject("Visual");
            child.transform.SetParent(obj.transform);
            child.transform.localRotation = Quaternion.identity;
            child.transform.localPosition = Vector3.zero;
            child.transform.localScale = Vector3.one;

            MeshFilter filter = child.AddComponent<MeshFilter>();

            if (parentCollider != null) {
                filter.sharedMesh = parentCollider.sharedMesh;
            }
            else if (parentFilter != null) {
                filter.sharedMesh = parentFilter.sharedMesh;
            }

            child.AddComponent<MeshRenderer>();

            visuals.Add(new Visual(obj, child, tag));
        }

        private static void CacheSphere(GameObject obj, string tag, SphereCollider collider) {
            GameObject child = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            child.name = "Visual";

            GameObject.DestroyImmediate(child.GetComponent<SphereCollider>());
            child.transform.SetParent(obj.transform);
            child.transform.localPosition = collider.center;
            child.transform.localScale = 2 * Vector3.one * collider.radius;

            visuals.Add(new Visual(obj, child, tag));
        }

        private static void CacheObject(GameObject obj, string tag) {
            BoxCollider box = obj.GetComponent<BoxCollider>();
            if (box != null) {
                CacheBox(obj, tag, box);
                return;
            }

            CapsuleCollider capsule = obj.GetComponent<CapsuleCollider>();
            if (capsule != null) {
                CacheCapsule(obj, tag, capsule);
                return;
            }

            SphereCollider sphere = obj.GetComponent<SphereCollider>();
            if (sphere != null) {
                CacheSphere(obj, tag, sphere);
                return;
            }

            CacheMesh(obj, tag);
        }

        private static void CacheBranch(GameObject obj) {
            MeshRenderer[] renderers = obj.GetComponentsInChildren<MeshRenderer>();
            if (renderers.Length < 1) {
                CacheObject(obj, obj.tag);
                return;
            }

            foreach (MeshRenderer renderer in renderers) {
                string name = renderer.gameObject.name;

                if (name.StartsWith("bush")
                    || name.StartsWith("ShrubberyObstacle")
                    || name.StartsWith("shrubbery")
                    || name.StartsWith("singlebranch")
                    || name.Contains("bough_leaves")
                ) {
                    continue;
                }

                CacheObject(renderer.gameObject, obj.tag);
            }
        }

        private static void CacheCrumbling(GameObject obj) {
            foreach (MeshRenderer renderer in obj.GetComponentsInChildren<MeshRenderer>()) {
                CacheObject(renderer.gameObject, "Climbable");
            }
        }

        private static bool ShouldIgnoreObject(GameObject obj) {
            if (tags.ContainsKey(obj.tag) == false) {
                return true;
            }

            Transform parent = obj.transform.parent;
            if (parent != null && parent.gameObject.name.Contains("Crumbling") == true) {
                return true;
            }

            return false;
        }

        internal static void CacheRenderers() {
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>()) {
                if (obj.GetComponent<CrumblingHoldRegular>() != null) {
                    CacheCrumbling(obj);
                    continue;
                }

                if (ShouldIgnoreObject(obj) == true) {
                    continue;
                }

                if (LayerMask.NameToLayer("Branch") == obj.layer) {
                    CacheBranch(obj);
                    continue;
                }

                CacheObject(obj, obj.tag);
            }
        }

        internal static void Clear() {
            foreach (Visual visual in visuals) {
                visual.Destroy();
            }

            visuals.Clear();
        }
    }
}
