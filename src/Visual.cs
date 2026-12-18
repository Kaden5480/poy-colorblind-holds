using System;
using UnityEngine;

namespace ColorblindHolds {
    internal class Visual {
        private GameObject obj;
        private GameObject renderObj;
        private Renderer normalRenderer;
        private Renderer customRenderer;

        internal string tag { get; }

        internal Visual(GameObject obj, GameObject renderObj, string tag) {
            this.obj = obj;
            this.tag = tag;
            this.renderObj = renderObj;

            normalRenderer = obj.GetComponent<Renderer>();
            customRenderer = renderObj.GetComponent<Renderer>();

            if (customRenderer.material == null) {
                customRenderer.material = new Material(Shader.Find("Standard"));
            }
        }

        internal void Destroy() {
            GameObject.DestroyImmediate(renderObj);
            renderObj = null;
            customRenderer = null;
        }

        internal void Enable() {
            renderObj.SetActive(true);
            customRenderer.material.color = Config.color.Value;

            if (normalRenderer != null) {
                normalRenderer.enabled = false;
            }
        }

        internal void Disable() {
            renderObj.SetActive(false);

            if (normalRenderer != null) {
                normalRenderer.enabled = true;
            }
        }
    }
}
