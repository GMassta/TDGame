using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

public class ScreenTintFeature  : ScriptableRendererFeature
{
    [SerializeField] ScreenTintFeatureSettings settings;
    ScreenTintFeaturePass m_ScriptablePass;

    public override void Create()
    {
        m_ScriptablePass = new ScreenTintFeaturePass(settings);
        m_ScriptablePass.renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
    }
    
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_ScriptablePass);
    }

    [Serializable]
    public class ScreenTintFeatureSettings
    {
        
    }

    class ScreenTintFeaturePass : ScriptableRenderPass
    {
        readonly ScreenTintFeatureSettings settings;

        public ScreenTintFeaturePass(ScreenTintFeatureSettings settings)
        {
            this.settings = settings;
        }
        
        private class PassData
        {
            
        }
        
        static void ExecutePass(PassData data, RasterGraphContext context)
        {
            
        }
        
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            const string passName = "Render Custom Pass";
            using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData))
            {
                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0);
                builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
            }
        }
    }
}
