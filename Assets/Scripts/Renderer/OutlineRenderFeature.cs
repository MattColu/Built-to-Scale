using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

public class OutlineRenderFeature: ScriptableRendererFeature {
    [System.Serializable]
    public class Settings {
        public RenderPassEvent RenderPassEvent = RenderPassEvent.AfterRenderingTransparents;
        public LayerMask LayerMask = 0;
        public RenderingLayerMask RenderingLayerMask = 0;
        public Material OverrideMaterial;
        public Material BlitMaterial;
        public bool ClearDepth;
    }

    [System.Serializable]
    public class OutlineSettings {
        public float OutlineScale = 1f;
        public float NormalThreshold = 0.4f;
        public Color OutlineColor = Color.black;
    }

    public class OutlineData: ContextItem {
        public TextureHandle FilterTextureHandle;

        public override void Reset() {
            FilterTextureHandle = TextureHandle.nullHandle;
        }
    }

    public Settings FeatureSettings;
    public OutlineSettings MaterialSettings;

    private OutlinePassNormals _outlinePassNormals;
    private OutlinePassFinal _outlinePassFinal;

    public override void Create() {
        _outlinePassNormals = new OutlinePassNormals(FeatureSettings);
        _outlinePassFinal = new OutlinePassFinal(FeatureSettings, MaterialSettings);
    }
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) {
        renderer.EnqueuePass(_outlinePassNormals);
        renderer.EnqueuePass(_outlinePassFinal);
    }
}