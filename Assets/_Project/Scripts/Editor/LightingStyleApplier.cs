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
        // Temporary: these move to ArtPalette once the palette asset exists.
        private static readonly Color SkyTop = FromHex("#8CCBFF");
        private static readonly Color SkyHorizon = FromHex("#FFD9B8");
        private static readonly Color Ground = FromHex("#8FBF7A");
        private static readonly Color SunColor = FromHex("#FFF1D6");

        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string VolumeProfilePath = SettingsFolder + "/StylizedVolume.asset";
        public const string SkyboxMaterialPath = "Assets/_Project/Materials/Stylized/GradientSky.mat";
        private const string GlobalVolumeName = "Global Volume";
        private const string SunName = "Directional Light";

        private const float FogStart = 30f;
        private const float FogEnd = 120f;
        private const float SunIntensity = 1.2f;
        private static readonly Vector3 SunRotation = new Vector3(50f, -30f, 0f);

        private const float Saturation = 20f;
        private const float PostExposure = 0.2f;
        private const float BloomIntensity = 0.4f;
        private const float BloomThreshold = 1f;
        private const float VignetteIntensity = 0.15f;

        // Lift/Gamma/Gain trackball values: xyz = color, w = offset. URP keeps only the hue shift of xyz,
        // so small deviations from 1 give a subtle tint.
        private static readonly Vector4 ShadowTint = new Vector4(1f, 0.96f, 1.04f, 0f);  // slightly violet
        private static readonly Vector4 HighlightTint = new Vector4(1.04f, 1f, 0.94f, 0f); // slightly warm

        [MenuItem("HouseBuilder/Art/Apply Lighting Style")]
        public static void Apply()
        {
            ApplyEnvironment();
            ApplySun();
            VolumeProfile profile = CreateOrUpdateVolumeProfile();
            EnsureGlobalVolume(profile);
            EnablePostProcessingOnCameras();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Styl oświetlenia zastosowany. Zapisz scenę (Ctrl+S).");
        }

        private static void ApplyEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = SkyTop;
            RenderSettings.ambientEquatorColor = SkyHorizon;
            RenderSettings.ambientGroundColor = Ground;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = SkyHorizon;
            RenderSettings.fogStartDistance = FogStart;
            RenderSettings.fogEndDistance = FogEnd;

            var skybox = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMaterialPath);
            if (skybox != null)
            {
                RenderSettings.skybox = skybox;
            }
            else
            {
                Debug.LogWarning($"Brak materiału skyboxa ({SkyboxMaterialPath}), zostaje obecne niebo. " +
                                 "Powstanie w kroku ze skyboxem gradientowym.");
            }

            DynamicGI.UpdateEnvironment();
        }

        private static void ApplySun()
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

            sun.color = SunColor;
            sun.intensity = SunIntensity;
            sun.shadows = LightShadows.Soft;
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

        private static Color FromHex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
