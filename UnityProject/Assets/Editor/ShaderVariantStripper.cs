using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Build-time shader variant stripper tailored to this project's URP settings.
/// Removes runtime-impossible keyword combinations before Unity invokes the
/// Metal shader compiler, keeping build times tractable on CI runners.
/// </summary>
public sealed class ShaderVariantStripper : IPreprocessShaders
{
    public int callbackOrder
    {
        get { return 0; }
    }

    // Keywords that are never enabled at runtime with this project's settings:
    // - Deferred renderer, no native render pass, no rendering layers, no decals.
    // - SSAO renderer feature is disabled.
    // - All scene lights are Realtime (no mixed lighting / shadowmask).
    // - Accurate GBuffer normals disabled.
    // - All quality assets use 2 shadow cascades and iOS uses per-light soft shadows
    //   (_SHADOWS_SOFT only, never the quality-level keywords).
    // - Additional lights are PerPixel (never vertex).
    // - HDR display output disabled; no FXAA, film grain, dithering, distortion,
    //   chromatic aberration, gamma color space, HDR grading or fast sRGB conversion.
    // - Bloom profiles use low-quality filtering with no dirt texture/intensity.
    // - Terrain detail shaders are unused (no Terrain in any scene/prefab).
    private static readonly HashSet<string> StripWhenEnabled = new HashSet<string>
    {
        "DEBUG_DISPLAY",
        "SCREEN_COORD_OVERRIDE",
        "_FORWARD_PLUS",
        "_LIGHT_LAYERS",
        "_SCREEN_SPACE_OCCLUSION",
        "_RENDER_PASS_ENABLED",
        "_DBUFFER_MRT1",
        "_DBUFFER_MRT2",
        "_DBUFFER_MRT3",
        "_DEFERRED_MIXED_LIGHTING",
        "LIGHTMAP_SHADOW_MIXING",
        "SHADOWS_SHADOWMASK",
        "_MIXED_LIGHTING_SUBTRACTIVE",
        "_GBUFFER_NORMALS_OCT",
        "_MAIN_LIGHT_SHADOWS_SCREEN",
        "_MAIN_LIGHT_SHADOWS",
        "_SHADOWS_SOFT_LOW",
        "_SHADOWS_SOFT_MEDIUM",
        "_SHADOWS_SOFT_HIGH",
        "_ADDITIONAL_LIGHTS_VERTEX",
        "LOD_FADE_CROSSFADE",
        "EVALUATE_SH_MIXED",
        "HDR_INPUT",
        "HDR_ENCODING",
        "HDR_COLORSPACE_CONVERSION",
        "HDR_COLORSPACE_CONVERSION_AND_ENCODING",
        "_EASU_RCAS_AND_HDR_INPUT",
        "_FXAA",
        "_FILM_GRAIN",
        "_DITHERING",
        "_DISTORTION",
        "_CHROMATIC_ABERRATION",
        "_GAMMA_20",
        "_USE_FAST_SRGB_LINEAR_CONVERSION",
        "_HDR_GRADING",
        "_BLOOM_HQ",
        "_BLOOM_LQ_DIRT",
        "_BLOOM_HQ_DIRT",
    };

    private static readonly HashSet<string> StripAllVariantsShaders = new HashSet<string>
    {
        "Hidden/TerrainEngine/Details/UniversalPipeline/WavingDoublePass",
        "Hidden/TerrainEngine/Details/UniversalPipeline/BillboardWavingDoublePass",
        "Hidden/TerrainEngine/Details/UniversalPipeline/Vertexlit",
    };

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        if (data == null || data.Count == 0)
        {
            return;
        }

        string shaderName = shader.name;
        if (StripAllVariantsShaders.Contains(shaderName))
        {
            int removedAll = data.Count;
            data.Clear();
            Debug.Log("[ShaderVariantStripper] " + shaderName + " pass '" + snippet.passName + "': stripped all " + removedAll + " variants");
            return;
        }

        bool isForwardLitPass = IsForwardLitPass(shaderName, snippet);
        bool isReflectionProbePass = IsReflectionProbePass(shaderName, snippet);

        int removed = 0;
        for (int i = data.Count - 1; i >= 0; --i)
        {
            ShaderKeywordSet keywordSet = data[i].shaderKeywordSet;
            ShaderKeyword[] keywords = keywordSet.GetShaderKeywords();
            bool strip = false;
            bool hasAdditionalLights = false;
            bool hasEvaluateShVertex = false;
            bool hasProbeBlending = false;
            bool hasProbeBoxProjection = false;

            for (int k = 0; k < keywords.Length; ++k)
            {
                string keywordName = keywords[k].name;
                if (StripWhenEnabled.Contains(keywordName))
                {
                    strip = true;
                    break;
                }

                if (keywordName == "_ADDITIONAL_LIGHTS")
                {
                    hasAdditionalLights = true;
                }
                else if (keywordName == "EVALUATE_SH_VERTEX")
                {
                    hasEvaluateShVertex = true;
                }
                else if (keywordName == "_REFLECTION_PROBE_BLENDING")
                {
                    hasProbeBlending = true;
                }
                else if (keywordName == "_REFLECTION_PROBE_BOX_PROJECTION")
                {
                    hasProbeBoxProjection = true;
                }
            }

            // ForwardLights.Setup always runs (even with the deferred renderer) and sets
            // these keywords on iOS because all quality assets use PerPixel additional
            // lights, reflection probe blending/box projection and automatic SH (PerVertex
            // on SHADER_API_MOBILE).
            if (!strip && isForwardLitPass && (!hasAdditionalLights || !hasEvaluateShVertex))
            {
                strip = true;
            }
            if (!strip && isReflectionProbePass && (!hasProbeBlending || !hasProbeBoxProjection))
            {
                strip = true;
            }

            if (strip)
            {
                data.RemoveAt(i);
                ++removed;
            }
        }

        if (removed > 0)
        {
            Debug.Log("[ShaderVariantStripper] " + shaderName + " pass '" + snippet.passName + "': stripped " + removed + " of " + (removed + data.Count) + " variants");
        }
    }

    private static bool IsForwardLitPass(string shaderName, ShaderSnippetData snippet)
    {
        if (snippet.passName != "ForwardLit")
        {
            return false;
        }

        return shaderName == "Universal Render Pipeline/Lit"
            || shaderName == "Universal Render Pipeline/Simple Lit"
            || shaderName == "Universal Render Pipeline/Particles/Lit"
            || shaderName == "Universal Render Pipeline/Particles/Simple Lit";
    }

    private static bool IsReflectionProbePass(string shaderName, ShaderSnippetData snippet)
    {
        if (shaderName != "Universal Render Pipeline/Lit"
            && shaderName != "Universal Render Pipeline/Particles/Lit")
        {
            return false;
        }

        return snippet.passName == "ForwardLit" || snippet.passName == "GBuffer";
    }
}
