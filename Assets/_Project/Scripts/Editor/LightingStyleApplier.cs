using HouseBuilder.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Applies the stylized look (ambient, fog, sun, post-processing) to the open scene.
    /// Menu: HouseBuilder → Art → Apply Lighting Style. The scene is only marked dirty; saving is up to the user.
    /// </summary>
    public static class LightingStyleApplier
    {
        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string VolumeProfilePath = SettingsFolder + "/StylizedVolume.asset";
        private const string GlobalVolumeName = "Global Volume";
        private const string SunName = "Directional Light";

        private const float FogStart = 30f;
        private const float FogEnd = 120f;
        private const float SunIntensity = 1.9f;

        // Low evening sun from the left of the player's starting view: long shadows, lit front and side.
        private static readonly Vector3 SunRotation = new Vector3(24f, 62f, 0f);
        private const float ShadowStrength = 0.8f;

        // Light from above is between the pink of the sky and white, so greens stay green.
        private const float AmbientWhiteness = 0.35f;

        // Light from below is mostly warm; pure green of the grass made ceilings look olive.
        private const float GroundWarmth = 0.7f;

        private const float Saturation = 18f;
        private const float PostExposure = 0.35f;
        private const float BloomIntensity = 0.7f;
        private const float BloomThreshold = 0.95f;
        private const float VignetteIntensity = 0.22f;

        // Lift/Gamma/Gain trackball values: xyz = color, w = offset. URP keeps only the hue shift of xyz,
        // so small deviations from 1 give a subtle tint.
        private static readonly Vector4 ShadowTint = new Vector4(1f, 0.96f, 1.04f, 0f);  // slightly violet
        private static readonly Vector4 HighlightTint = new Vector4(1.04f, 1f, 0.94f, 0f); // slightly warm

        [MenuItem("HouseBuilder/Art/Apply Lighting Style")]
        public static void Apply()
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            ApplyEnvironment(palette);
            ApplySun(palette);
            VolumeProfile profile = CreateOrUpdateVolumeProfile();
            EnsureGlobalVolume(profile);
            EnablePostProcessingOnCameras();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Styl oświetlenia zastosowany. Zapisz scenę (Ctrl+S).");
        }

        private static void ApplyEnvironment(ArtPalette palette)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(palette.SkyMiddle, Color.white, AmbientWhiteness);
            RenderSettings.ambientEquatorColor = palette.SkyMiddle;
            RenderSettings.ambientGroundColor = Color.Lerp(palette.Ground, palette.SkyMiddle, GroundWarmth);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.SkyHorizon;
            RenderSettings.fogStartDistance = FogStart;
            RenderSettings.fogEndDistance = FogEnd;

            // Also refreshes the sky colors from the palette.
            Material skybox = GradientSkyboxCreator.CreateOrUpdate();
            if (skybox != null)
            {
                RenderSettings.skybox = skybox;
            }

            DynamicGI.UpdateEnvironment();
        }

        private static void ApplySun(ArtPalette palette)
        {
            Light sun = FindDirectionalLight();
            if (sun == null)
            {
                sun = new GameObject(SunName).AddComponent<Light>();
                sun.type = LightType.Directional;
                Undo.RegisterCreatedObjectUndo(sun.gameObject, "Create sun");
            }
            else
            {
                Undo.RecordObjects(new Object[] { sun, sun.transform }, "Apply sun style");
            }

            sun.color = palette.Sun;
            sun.intensity = SunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = ShadowStrength;
            sun.transform.rotation = Quaternion.Euler(SunRotation);
            RenderSettings.sun = sun;
        }

        private static Light FindDirectionalLight()
        {
            if (RenderSettings.sun != null && RenderSettings.sun.type == LightType.Directional)
            {
                return RenderSettings.sun;
            }

            foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional)
                {
                    return light;
                }
            }

            return null;
        }

        private static VolumeProfile CreateOrUpdateVolumeProfile()
        {
            if (!AssetDatabase.IsValidFolder(SettingsFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Settings");
            }

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }

            GetOrAdd<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);

            var colorAdjustments = GetOrAdd<ColorAdjustments>(profile);
            colorAdjustments.saturation.Override(Saturation);
            colorAdjustments.postExposure.Override(PostExposure);

            var bloom = GetOrAdd<Bloom>(profile);
            bloom.intensity.Override(BloomIntensity);
            bloom.threshold.Override(BloomThreshold);

            GetOrAdd<Vignette>(profile).intensity.Override(VignetteIntensity);

            var liftGammaGain = GetOrAdd<LiftGammaGain>(profile);
            liftGammaGain.lift.Override(ShadowTint);
            liftGammaGain.gain.Override(HighlightTint);

            foreach (VolumeComponent component in profile.components)
            {
                EditorUtility.SetDirty(component);
            }

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        // Re-running must update existing overrides instead of adding duplicates.
        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component))
            {
                return component;
            }

            component = profile.Add<T>();
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        private static void EnsureGlobalVolume(VolumeProfile profile)
        {
            Volume volume = null;
            foreach (Volume candidate in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            {
                if (candidate.isGlobal)
                {
                    volume = candidate;
                    break;
                }
            }

            if (volume == null)
            {
                volume = new GameObject(GlobalVolumeName).AddComponent<Volume>();
                volume.isGlobal = true;
                Undo.RegisterCreatedObjectUndo(volume.gameObject, "Create global volume");
            }
            else
            {
                Undo.RecordObject(volume, "Assign volume profile");
            }

            volume.sharedProfile = profile;
        }

        private static void EnablePostProcessingOnCameras()
        {
            foreach (Camera camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
                Undo.RecordObject(data, "Enable post-processing");
                data.renderPostProcessing = true;
                EditorUtility.SetDirty(data);
            }
        }
    }
}
