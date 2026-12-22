using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FloppyBird.EditorTools
{
    /// <summary>
    /// Editor-only project builder. It creates every generated asset (materials, animator,
    /// prefabs, the Game scene and the whole UI hierarchy) from code so the project can be
    /// rebuilt from scratch at any time.
    ///
    /// Menu: Tools > Floppy Bird > Rebuild Everything
    /// CLI : FloppyBird.EditorTools.FloppyBirdProjectBuilder.BuildAll();
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class FloppyBirdProjectBuilder
    {
        // ------------------------------------------------------------------
        // Constants
        // ------------------------------------------------------------------
        private const int PipeLayer = 8;
        private const int GroundLayer = 9;
        private const int BirdLayer = 10;

        private const float GroundTopY = -3.8f;
        private const float LayerWidth = 15.36f;        // 1536 px / 100 PPU
        private const float BirdStartX = -1.2f;
        private const float BirdStartY = 0.5f;

        private const string ScenePath = "Assets/Scenes/Game.unity";
        private const string PipePrefabPath = "Assets/Prefabs/Pipe.prefab";
        private const string BirdPrefabPath = "Assets/Prefabs/Bird.prefab";
        private const string ControllerPath = "Assets/Animations/Bird.controller";
        private const string SpriteMaterialPath = "Assets/Materials/SpriteUnlit.mat";
        private const string ParticleMaterialPath = "Assets/Materials/ParticleSpark.mat";
        private const string OutlineMaterialPath = "Assets/UI/Materials/TMP_Outline.mat";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        private static TMP_FontAsset s_font;
        private static Material s_spriteMat;
        private static Material s_particleMat;
        private static Material s_outlineMat;
        private static Sprite s_uiRound;
        private static Sprite s_uiCircle;
        private static Sprite s_iconPause;

        // Palette
        private static readonly Color Yellow = Hex("FFD140");
        private static readonly Color DarkBrown = Hex("4A2E0A");
        private static readonly Color Navy = Hex("22355C");
        private static readonly Color DeepNavy = Hex("1A2947");
        private static readonly Color Blue = Hex("3D8FD9");
        private static readonly Color Slate = Hex("384D73");
        private static readonly Color Cream = Hex("FFF7E3");
        private static readonly Color Coral = Hex("E0503A");
        private static readonly Color MutedLabel = Hex("8A7A62");

        // ------------------------------------------------------------------
        // Entry point
        // ------------------------------------------------------------------

        [MenuItem("Tools/Floppy Bird/Rebuild Everything")]
        public static void BuildAll()
        {
            AssetDatabase.Refresh();
            EnsureFolders();
            ConfigureTagsAndLayers();
            ConfigureTextureImporters();
            ConfigureAudioImporters();
            CreateMaterials();
            CreateBirdAnimator();
            RemoveTemplateFiles();

            s_uiRound = LoadSprite("Assets/UI/ui_round.png");
            s_uiCircle = LoadSprite("Assets/UI/ui_circle.png");
            s_iconPause = LoadSprite("Assets/UI/icon_pause.png");

            Sprite pipeBody = LoadSprite("Assets/Sprites/Pipes/pipe_body.png");
            Sprite pipeCap = LoadSprite("Assets/Sprites/Pipes/pipe_cap.png");
            Sprite birdUp = LoadSprite("Assets/Sprites/Bird/bird_up.png");
            Sprite birdMid = LoadSprite("Assets/Sprites/Bird/bird_mid.png");
            Sprite birdDown = LoadSprite("Assets/Sprites/Bird/bird_down.png");

            GameObject pipePrefab = CreatePipePrefab(pipeBody, pipeCap);
            GameObject birdPrefab = CreateBirdPrefab(birdMid, birdUp, birdDown);

            CreateGameScene(pipePrefab, birdPrefab);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.productName = "Floppy Bird";
            PlayerSettings.companyName = "FloppyBird";
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[FloppyBirdBuilder] Project rebuilt successfully: " + ScenePath);
        }

        // ------------------------------------------------------------------
        // Folders / project settings / import settings
        // ------------------------------------------------------------------

        private static void EnsureFolders()
        {
            string[] folders =
            {
                "Assets/Animations", "Assets/Audio", "Assets/Materials", "Assets/Prefabs",
                "Assets/Resources", "Assets/Scenes", "Assets/Scripts", "Assets/Sprites",
                "Assets/UI", "Assets/UI/Materials", "Assets/Editor", "Assets/TextMesh Pro"
            };

            foreach (string folder in folders)
            {
                EnsureFolder(folder);
            }

            AssetDatabase.SaveAssets();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string name = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void ConfigureTagsAndLayers()
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                throw new Exception("TagManager.asset not found");
            }

            SerializedObject so = new SerializedObject(assets[0]);
            SerializedProperty tags = so.FindProperty("tags");

            AddTag(tags, "Pipe");
            AddTag(tags, "Ground");
            AddTag(tags, "Bird");
            AddTag(tags, "ScoreZone");

            SerializedProperty layers = so.FindProperty("layers");
            layers.GetArrayElementAtIndex(PipeLayer).stringValue = "Pipe";
            layers.GetArrayElementAtIndex(GroundLayer).stringValue = "Ground";
            layers.GetArrayElementAtIndex(BirdLayer).stringValue = "Bird";

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(assets[0]);
            AssetDatabase.SaveAssets();
        }

        private static void AddTag(SerializedProperty tags, string tag)
        {
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    return;
                }
            }

            tags.arraySize++;
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        }

        private static void ConfigureTextureImporters()
        {
            string[] roots = { "Assets/Sprites", "Assets/UI" };
            foreach (string root in roots)
            {
                if (!Directory.Exists(root))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
                {
                    string assetPath = file.Replace('\\', '/');
                    TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                    if (importer == null)
                    {
                        Debug.LogWarning("[FloppyBirdBuilder] No TextureImporter for " + assetPath);
                        continue;
                    }

                    float ppu = assetPath.Contains("/Pipes/") ? 32f : 100f;
                    Vector4 border = assetPath.EndsWith("ui_round.png") ? new Vector4(40f, 40f, 40f, 40f) : Vector4.zero;

                    TextureImporterSettings settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.textureType = TextureImporterType.Sprite;
                    settings.spriteMode = (int)SpriteImportMode.Single;
                    settings.spriteMeshType = SpriteMeshType.FullRect; // required for Tiled / Sliced draw modes
                    settings.spritePixelsPerUnit = ppu;
                    settings.spriteBorder = border;
                    settings.spriteAlignment = (int)SpriteAlignment.Center;
                    settings.spritePivot = new Vector2(0.5f, 0.5f);
                    settings.mipmapEnabled = false;
                    settings.alphaIsTransparency = true;
                    settings.filterMode = FilterMode.Bilinear;
                    settings.wrapMode = TextureWrapMode.Clamp;
                    settings.npotScale = TextureImporterNPOTScale.None;
                    importer.SetTextureSettings(settings);

                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = ppu;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 2048;
                    importer.SaveAndReimport();
                }
            }
        }

        private static void ConfigureAudioImporters()
        {
            if (!Directory.Exists("Assets/Audio"))
            {
                return;
            }

            foreach (string file in Directory.GetFiles("Assets/Audio", "*.wav"))
            {
                string assetPath = file.Replace('\\', '/');
                AudioImporter importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
                if (importer == null)
                {
                    Debug.LogWarning("[FloppyBirdBuilder] No AudioImporter for " + assetPath);
                    continue;
                }

                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.PCM; // no codec padding -> seamless music loop
                settings.preloadAudioData = true;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = true;
                importer.SaveAndReimport();
            }
        }

        private static void CreateMaterials()
        {
            s_spriteMat = CreateOrUpdateColoredMaterial(
                SpriteMaterialPath, "Universal Render Pipeline/2D/Sprite-Unlit-Default", Color.white);
            s_particleMat = CreateOrUpdateColoredMaterial(
                ParticleMaterialPath, "Universal Render Pipeline/2D/Sprite-Unlit-Default", Color.white);

            string source = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath) == null)
            {
                AssetDatabase.CopyAsset(source, OutlineMaterialPath);
            }

            s_outlineMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath);
            if (s_outlineMat == null)
            {
                throw new Exception("Could not create TMP outline material. Did TMP Essentials import correctly?");
            }

            s_outlineMat.SetColor("_FaceColor", Color.white);
            s_outlineMat.SetColor("_OutlineColor", new Color(0.10f, 0.16f, 0.28f, 1f));
            s_outlineMat.SetFloat("_OutlineWidth", 0.2f);
            s_outlineMat.SetFloat("_OutlineSoftness", 0.05f);
            EditorUtility.SetDirty(s_outlineMat);
        }

        private static Material CreateOrUpdateColoredMaterial(string path, string shaderName, Color color)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                throw new Exception("Shader not found: " + shaderName);
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        // ------------------------------------------------------------------
        // Bird animator (Glide <-> Flap)
        // ------------------------------------------------------------------

        private static void CreateBirdAnimator()
        {
            Sprite birdUp = LoadSprite("Assets/Sprites/Bird/bird_up.png");
            Sprite birdMid = LoadSprite("Assets/Sprites/Bird/bird_mid.png");
            Sprite birdDown = LoadSprite("Assets/Sprites/Bird/bird_down.png");

            string glidePath = "Assets/Animations/BirdGlide.anim";
            string flapPath = "Assets/Animations/BirdFlap.anim";
            DeleteAssetIfExists(glidePath);
            DeleteAssetIfExists(flapPath);
            DeleteAssetIfExists(ControllerPath);

            const float fps = 14f;
            AnimationClip glideClip = CreateSpriteAnimation(
                glidePath,
                new[] { new KeyValuePair<float, Sprite>(0f, birdMid) },
                loop: true,
                frameRate: 12f);
            AnimationClip flapClip = CreateSpriteAnimation(
                flapPath,
                new[]
                {
                    new KeyValuePair<float, Sprite>(0f, birdUp),
                    new KeyValuePair<float, Sprite>(1f / fps, birdMid),
                    new KeyValuePair<float, Sprite>(2f / fps, birdDown)
                },
                loop: false,
                frameRate: fps);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Flap", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine root = controller.layers[0].stateMachine;

            AnimatorState glide = root.AddState("Glide");
            glide.motion = glideClip;

            AnimatorState flap = root.AddState("Flap");
            flap.motion = flapClip;

            root.defaultState = glide;

            // Any State -> Flap : fires instantly whenever the "Flap" trigger is set.
            AnimatorStateTransition toFlap = root.AddAnyStateTransition(flap);
            toFlap.hasExitTime = false;
            toFlap.hasFixedDuration = true;
            toFlap.duration = 0f;
            toFlap.offset = 0f;
            toFlap.canTransitionToSelf = true; // lets rapid taps restart the wing animation
            toFlap.AddCondition(AnimatorConditionMode.If, 0f, "Flap");

            // Flap -> Glide : returns to the single-frame glide pose once the wing cycle finished.
            AnimatorStateTransition toGlide = flap.AddTransition(glide);
            toGlide.hasExitTime = true;
            toGlide.exitTime = 0.9f;
            toGlide.hasFixedDuration = true;
            toGlide.duration = 0.04f;
            toGlide.offset = 0f;

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        private static AnimationClip CreateSpriteAnimation(string path, KeyValuePair<float, Sprite>[] frames, bool loop, float frameRate)
        {
            AnimationClip clip = new AnimationClip
            {
                frameRate = frameRate,
                name = Path.GetFileNameWithoutExtension(path)
            };

            EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];

            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = frames[i].Key,
                    value = frames[i].Value
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void RemoveTemplateFiles()
        {
            DeleteAssetIfExists("Assets/Scenes/SampleScene.unity");
            DeleteAssetIfExists("Assets/Readme.asset");
            DeleteAssetIfExists("Assets/TutorialInfo");
        }

        private static void DeleteAssetIfExists(string path)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null || File.Exists(path) || Directory.Exists(path))
            {
                AssetDatabase.DeleteAsset(path);
            }
        }

        // ------------------------------------------------------------------
        // Prefabs
        // ------------------------------------------------------------------

        private static GameObject CreatePipePrefab(Sprite bodySprite, Sprite capSprite)
        {
            GameObject root = new GameObject("Pipe");
            root.layer = PipeLayer;
            SetTag(root, "Pipe");

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.simulated = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            GameObject topCap = MakePipePart("TopCap", root.transform, capSprite);
            GameObject topBody = MakePipePart("TopBody", root.transform, bodySprite);
            GameObject bottomCap = MakePipePart("BottomCap", root.transform, capSprite);
            GameObject bottomBody = MakePipePart("BottomBody", root.transform, bodySprite);

            GameObject scoreZone = new GameObject("ScoreZone");
            scoreZone.transform.SetParent(root.transform, false);
            scoreZone.layer = PipeLayer;
            SetTag(scoreZone, "ScoreZone");
            BoxCollider2D triggerCollider = scoreZone.AddComponent<BoxCollider2D>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = new Vector2(0.2f, 2.65f);
            ScoreTrigger trigger = scoreZone.AddComponent<ScoreTrigger>();

            Pipe pipe = root.AddComponent<Pipe>();
            SerializedObject so = new SerializedObject(pipe);
            P(so, "topCap").objectReferenceValue = topCap.GetComponent<SpriteRenderer>();
            P(so, "topBody").objectReferenceValue = topBody.GetComponent<SpriteRenderer>();
            P(so, "bottomCap").objectReferenceValue = bottomCap.GetComponent<SpriteRenderer>();
            P(so, "bottomBody").objectReferenceValue = bottomBody.GetComponent<SpriteRenderer>();
            P(so, "topCapCollider").objectReferenceValue = topCap.GetComponent<BoxCollider2D>();
            P(so, "topBodyCollider").objectReferenceValue = topBody.GetComponent<BoxCollider2D>();
            P(so, "bottomCapCollider").objectReferenceValue = bottomCap.GetComponent<BoxCollider2D>();
            P(so, "bottomBodyCollider").objectReferenceValue = bottomBody.GetComponent<BoxCollider2D>();
            P(so, "scoreTrigger").objectReferenceValue = trigger;
            P(so, "speed").floatValue = 2.6f;
            P(so, "destroyX").floatValue = -8f;
            P(so, "topExitY").floatValue = 6.6f;
            P(so, "bottomExitY").floatValue = -6.6f;
            P(so, "capOverlap").floatValue = 0.04f;
            P(so, "colliderWidthPadding").floatValue = 0.06f;
            so.ApplyModifiedPropertiesWithoutUndo();

            // Give the prefab a sensible default layout so it looks right in the Project window preview.
            pipe.Initialize(0f, 2.65f, 2.6f, -8f);

            SerializedObject triggerSo = new SerializedObject(trigger);
            P(triggerSo, "_pipe").objectReferenceValue = pipe;
            triggerSo.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(pipe);
            EditorUtility.SetDirty(trigger);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PipePrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject MakePipePart(string name, Transform parent, Sprite sprite)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = PipeLayer;
            SetTag(go, "Pipe");

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = s_spriteMat;
            sr.sortingOrder = 0;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = sprite.bounds.size;

            BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
            collider.size = sprite.bounds.size;
            collider.offset = Vector2.zero;
            return go;
        }

        private static GameObject CreateBirdPrefab(Sprite birdMid, Sprite birdUp, Sprite birdDown)
        {
            GameObject root = new GameObject("Bird");
            root.layer = BirdLayer;
            SetTag(root, "Bird");

            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = birdMid;
            sr.sharedMaterial = s_spriteMat;
            sr.sortingOrder = 10;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.mass = 1f;
            rb.gravityScale = 3f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.simulated = false; // hovering until the round begins
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.radius = 0.24f;
            collider.offset = new Vector2(0.03f, -0.02f);

            Animator animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.Normal;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            Bird bird = root.AddComponent<Bird>();
            SerializedObject so = new SerializedObject(bird);
            P(so, "flapVelocity").floatValue = 6.2f;
            P(so, "gravityScale").floatValue = 3f;
            P(so, "maxFallSpeed").floatValue = -9.5f;
            P(so, "deathBounceVelocity").floatValue = 2f;
            P(so, "upwardAngle").floatValue = 28f;
            P(so, "downwardAngle").floatValue = -78f;
            P(so, "fallTiltMultiplier").floatValue = 8.5f;
            P(so, "rotationSpeedUp").floatValue = 16f;
            P(so, "rotationSpeedDown").floatValue = 5.5f;
            P(so, "startPosition").vector2Value = new Vector2(BirdStartX, BirdStartY);
            P(so, "idleBobSpeed").floatValue = 3.6f;
            P(so, "idleBobHeight").floatValue = 0.14f;
            P(so, "idleTiltDegrees").floatValue = 7f;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(bird);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, BirdPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // ------------------------------------------------------------------
        // Scene
        // ------------------------------------------------------------------

        private static void CreateGameScene(GameObject pipePrefab, GameObject birdPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ---------- Main Camera ----------
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.transform.position = new Vector3(0f, 0f, -10f);

            Camera cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.36f, 0.72f, 0.93f, 1f);
            cam.allowHDR = false;
            cam.allowMSAA = false;

            camGO.AddComponent<AudioListener>();
            camGO.AddComponent<UniversalAdditionalCameraData>();
            CameraShake cameraShake = camGO.AddComponent<CameraShake>();
            SerializedObject shakeSo = new SerializedObject(cameraShake);
            P(shakeSo, "magnitude").floatValue = 0.26f;
            P(shakeSo, "duration").floatValue = 0.3f;
            shakeSo.ApplyModifiedPropertiesWithoutUndo();

            // ---------- Background ----------
            GameObject background = new GameObject("Background");

            CreateSpriteObject(
                "Sky", background.transform,
                LoadSprite("Assets/Sprites/Background/sky_gradient.png"),
                new Vector3(0f, 0.65f, 0f), new Vector3(200f, 2.2f, 1f), -100);

            GameObject clouds = new GameObject("Clouds");
            clouds.transform.SetParent(background.transform, false);
            clouds.transform.position = new Vector3(0f, 2.35f, 0f);
            AddScroller(clouds, 0.32f);
            Sprite cloudsSprite = LoadSprite("Assets/Sprites/Background/clouds.png");
            CreateSpriteObject("Clouds_A", clouds.transform, cloudsSprite, Vector3.zero, Vector3.one, -80);
            CreateSpriteObject("Clouds_B", clouds.transform, cloudsSprite, new Vector3(LayerWidth, 0f, 0f), Vector3.one, -80);

            GameObject city = new GameObject("City");
            city.transform.SetParent(background.transform, false);
            city.transform.position = new Vector3(0f, GroundTopY + 1.62f, 0f);
            city.transform.localScale = new Vector3(1f, 1.35f, 1f);
            AddScroller(city, 0.75f);
            Sprite citySprite = LoadSprite("Assets/Sprites/Background/city.png");
            CreateSpriteObject("City_A", city.transform, citySprite, Vector3.zero, Vector3.one, -60);
            CreateSpriteObject("City_B", city.transform, citySprite, new Vector3(LayerWidth, 0f, 0f), Vector3.one, -60);

            GameObject ground = new GameObject("Ground");
            ground.transform.SetParent(background.transform, false);
            ground.transform.position = new Vector3(0f, GroundTopY - 0.65f, 0f);
            ground.layer = GroundLayer;
            SetTag(ground, "Ground");
            AddScroller(ground, 2.6f);
            Sprite groundSprite = LoadSprite("Assets/Sprites/Background/ground.png");
            // Sorting order 5: the ground strip is drawn IN FRONT of the pipes (order 0) so pipe bodies
            // disappear behind the grass, but BEHIND the bird (order 10).
            CreateSpriteObject("Ground_A", ground.transform, groundSprite, Vector3.zero, Vector3.one, 5);
            CreateSpriteObject("Ground_B", ground.transform, groundSprite, new Vector3(LayerWidth, 0f, 0f), Vector3.one, 5);

            BoxCollider2D groundCollider = ground.AddComponent<BoxCollider2D>();
            groundCollider.size = new Vector2(44f, 1.3f);
            groundCollider.offset = Vector2.zero;

            // ---------- Gameplay ----------
            GameObject gameplay = new GameObject("Gameplay");

            GameObject birdGO = (GameObject)PrefabUtility.InstantiatePrefab(birdPrefab);
            birdGO.name = "Bird";
            birdGO.transform.SetParent(gameplay.transform, false);
            birdGO.transform.position = new Vector3(BirdStartX, BirdStartY, 0f);
            Bird bird = birdGO.GetComponent<Bird>();

            GameObject spawnerGO = new GameObject("PipeSpawner");
            spawnerGO.transform.SetParent(gameplay.transform, false);
            PipeSpawner spawner = spawnerGO.AddComponent<PipeSpawner>();
            SerializedObject spawnerSo = new SerializedObject(spawner);
            P(spawnerSo, "pipePrefab").objectReferenceValue = pipePrefab.GetComponent<Pipe>();
            P(spawnerSo, "spawnInterval").floatValue = 1.35f;
            P(spawnerSo, "pipeSpeed").floatValue = 2.6f;
            P(spawnerSo, "gapSize").floatValue = 2.65f;
            P(spawnerSo, "minGapY").floatValue = -1.05f;
            P(spawnerSo, "maxGapY").floatValue = 2.35f;
            P(spawnerSo, "maxGapShift").floatValue = 1.45f;
            P(spawnerSo, "spawnMargin").floatValue = 1.7f;
            P(spawnerSo, "destroyMargin").floatValue = 2.4f;
            P(spawnerSo, "worldCamera").objectReferenceValue = cam;
            spawnerSo.ApplyModifiedPropertiesWithoutUndo();

            ParticleSystem hitParticles = CreateHitParticles(gameplay.transform);

            // ---------- Managers ----------
            GameObject managers = new GameObject("Managers");

            GameObject musicGO = new GameObject("MusicSource");
            musicGO.transform.SetParent(managers.transform, false);
            AudioSource musicSource = musicGO.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.volume = 0.38f;

            GameObject sfxGO = new GameObject("SfxSource");
            sfxGO.transform.SetParent(managers.transform, false);
            AudioSource sfxSource = sfxGO.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.volume = 0.85f;

            AudioManager audioManager = managers.AddComponent<AudioManager>();
            AudioClip musicClip = LoadClip("Assets/Audio/music.wav");
            musicSource.clip = musicClip;

            SerializedObject audioSo = new SerializedObject(audioManager);
            P(audioSo, "sfxSource").objectReferenceValue = sfxSource;
            P(audioSo, "musicSource").objectReferenceValue = musicSource;
            P(audioSo, "wingClip").objectReferenceValue = LoadClip("Assets/Audio/wing.wav");
            P(audioSo, "pointClip").objectReferenceValue = LoadClip("Assets/Audio/point.wav");
            P(audioSo, "hitClip").objectReferenceValue = LoadClip("Assets/Audio/hit.wav");
            P(audioSo, "gameOverClip").objectReferenceValue = LoadClip("Assets/Audio/gameover.wav");
            P(audioSo, "countdownClip").objectReferenceValue = LoadClip("Assets/Audio/countdown.wav");
            P(audioSo, "goClip").objectReferenceValue = LoadClip("Assets/Audio/go.wav");
            P(audioSo, "musicClip").objectReferenceValue = musicClip;
            P(audioSo, "sfxVolume").floatValue = 0.85f;
            P(audioSo, "musicVolume").floatValue = 0.38f;
            P(audioSo, "soundPrefKey").stringValue = "SoundEnabled";
            P(audioSo, "musicPrefKey").stringValue = "MusicEnabled";
            audioSo.ApplyModifiedPropertiesWithoutUndo();

            ScoreManager scoreManager = managers.AddComponent<ScoreManager>();
            SerializedObject scoreSo = new SerializedObject(scoreManager);
            P(scoreSo, "highScoreKey").stringValue = "HighScore";
            scoreSo.ApplyModifiedPropertiesWithoutUndo();

            // ---------- UI ----------
            UIManager uiManager = BuildUI();

            // ---------- EventSystem ----------
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<InputSystemUIInputModule>();

            // ---------- GameManager wiring ----------
            GameManager gameManager = managers.AddComponent<GameManager>();
            SerializedObject gameSo = new SerializedObject(gameManager);
            P(gameSo, "bird").objectReferenceValue = bird;
            P(gameSo, "pipeSpawner").objectReferenceValue = spawner;
            P(gameSo, "scoreManager").objectReferenceValue = scoreManager;
            P(gameSo, "audioManager").objectReferenceValue = audioManager;
            P(gameSo, "uiManager").objectReferenceValue = uiManager;
            P(gameSo, "cameraShake").objectReferenceValue = cameraShake;
            P(gameSo, "hitParticles").objectReferenceValue = hitParticles;
            P(gameSo, "countdownStep").floatValue = 0.62f;
            P(gameSo, "deathDelay").floatValue = 0.85f;
            gameSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void AddScroller(GameObject layer, float speed)
        {
            BackgroundScroller scroller = layer.AddComponent<BackgroundScroller>();
            SerializedObject so = new SerializedObject(scroller);
            P(so, "layerWidth").floatValue = LayerWidth;
            P(so, "speed").floatValue = speed;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateSpriteObject(string name, Transform parent, Sprite sprite, Vector3 localPosition, Vector3 localScale, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = s_spriteMat;
            sr.sortingOrder = sortingOrder;
            return go;
        }

        private static ParticleSystem CreateHitParticles(Transform parent)
        {
            GameObject go = new GameObject("HitParticles");
            go.transform.SetParent(parent, false);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.25f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.28f, 0.52f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.6f, 5.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.35f, 1f), new Color(1f, 0.6f, 0.15f, 1f));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 1.1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 60;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.08f;
            shape.radiusThickness = 1f;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.15f)));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = s_particleMat;
            renderer.sortingOrder = 20;

            return ps;
        }

        // ------------------------------------------------------------------
        // UI
        // ------------------------------------------------------------------

        private static UIManager BuildUI()
        {
            s_font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (s_font == null)
            {
                throw new Exception("TMP font not found at " + FontPath + ". Import TMP Essential Resources first.");
            }

            GameObject canvasGO = new GameObject("UICanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGO.AddComponent<GraphicRaycaster>();

            UIManager ui = canvasGO.AddComponent<UIManager>();
            Transform root = canvasGO.transform;

            // ================= MAIN MENU =================
            RectTransform mainRT = CreateUI("MainMenu", root);
            Stretch(mainRT);
            CanvasGroup mainGroup = mainRT.gameObject.AddComponent<CanvasGroup>();

            Image veil = CreateImage("Veil", mainRT, null, new Color(0.05f, 0.14f, 0.28f, 0.20f), false);
            Stretch(veil.rectTransform);

            CreateText("TitleTop", mainRT, "FLOPPY", 180f, Color.white, true, new Vector2(0f, 690f), new Vector2(1000f, 240f), 4f);
            TextMeshProUGUI titleBottom = CreateText("TitleBottom", mainRT, "BIRD", 235f, Yellow, true, new Vector2(0f, 500f), new Vector2(1000f, 270f), 8f);
            titleBottom.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -3f);

            CreateText("Tagline", mainRT, "Tap. Flap. Survive.", 44f, Color.white, true, new Vector2(0f, 332f), new Vector2(900f, 70f), 3f);

            Image bestPill = CreateRoundedPanel("BestPill", mainRT, new Vector2(0f, 238f), new Vector2(430f, 108f), new Color(0.05f, 0.11f, 0.22f, 0.62f));
            TextMeshProUGUI menuHighScoreText = CreateText("BestText", bestPill.transform, "BEST  0", 54f, Color.white, false, Vector2.zero, new Vector2(420f, 90f), 2f);

            Button playButton = CreateButton("PlayButton", mainRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(560f, 168f), Yellow, s_uiRound, true);
            CreateText("Label", playButton.transform, "PLAY", 78f, DarkBrown, false, new Vector2(0f, 2f), new Vector2(500f, 130f), 4f);

            Button quitButton = CreateButton("QuitButton", mainRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -280f), new Vector2(440f, 130f), Slate, s_uiRound, true);
            CreateText("Label", quitButton.transform, "QUIT", 54f, Color.white, false, new Vector2(0f, 2f), new Vector2(400f, 100f), 3f);

            Button menuSoundButton = CreateTogglePill(
                "SoundToggle", mainRT, new Vector2(-150f, -480f), new Vector2(270f, 100f),
                LoadSprite("Assets/UI/icon_sound_on.png"), "SOUND", out Image menuSoundIcon);
            Button menuMusicButton = CreateTogglePill(
                "MusicToggle", mainRT, new Vector2(150f, -480f), new Vector2(270f, 100f),
                LoadSprite("Assets/UI/icon_music_on.png"), "MUSIC", out Image menuMusicIcon);

            CreateText("Hint", mainRT, "SPACE / CLICK TO FLAP", 30f, new Color(1f, 1f, 1f, 0.92f), true, new Vector2(0f, -610f), new Vector2(900f, 50f), 3f);

            // ================= HUD =================
            RectTransform hudRT = CreateUI("HUD", root);
            Stretch(hudRT);
            CanvasGroup hudGroup = hudRT.gameObject.AddComponent<CanvasGroup>();

            TextMeshProUGUI scoreText = CreateText("ScoreText", hudRT, "0", 150f, Color.white, true, new Vector2(0f, 760f), new Vector2(500f, 220f), 2f);

            Button pauseButton = CreateButton("PauseButton", hudRT, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-95f, -95f), new Vector2(112f, 112f), new Color(0.06f, 0.12f, 0.24f, 0.66f), s_uiCircle, false);
            Image pauseIcon = CreateImage("Icon", pauseButton.transform, s_iconPause, Color.white, false);
            CenterIcon(pauseIcon.rectTransform, 56f);

            // ================= COUNTDOWN =================
            RectTransform countdownRT = CreateUI("Countdown", root);
            Stretch(countdownRT);
            CanvasGroup countdownGroup = countdownRT.gameObject.AddComponent<CanvasGroup>();
            TextMeshProUGUI countdownText = CreateText("CountdownText", countdownRT, "3", 300f, Color.white, true, Vector2.zero, new Vector2(900f, 420f), 4f);

            // ================= PAUSE PANEL =================
            RectTransform pauseRT = CreateUI("PausePanel", root);
            Stretch(pauseRT);
            CanvasGroup pauseGroup = pauseRT.gameObject.AddComponent<CanvasGroup>();

            Image pauseDim = CreateImage("Dim", pauseRT, null, new Color(0.04f, 0.08f, 0.16f, 0.62f), false);
            Stretch(pauseDim.rectTransform);
            pauseDim.raycastTarget = true;

            CreateRoundedPanel("Shadow", pauseRT, new Vector2(0f, -14f), new Vector2(800f, 960f), new Color(0.03f, 0.06f, 0.14f, 0.35f));
            Image pauseCardImage = CreateRoundedPanel("Card", pauseRT, Vector2.zero, new Vector2(780f, 940f), Cream);
            pauseCardImage.raycastTarget = true;
            RectTransform pauseCard = pauseCardImage.rectTransform;

            CreateText("Title", pauseCard, "PAUSED", 100f, Navy, false, new Vector2(0f, 325f), new Vector2(700f, 140f), 4f);

            Button resumeButton = CreateButton("ResumeButton", pauseCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(580f, 150f), Yellow, s_uiRound, true);
            CreateText("Label", resumeButton.transform, "RESUME", 68f, DarkBrown, false, new Vector2(0f, 2f), new Vector2(520f, 115f), 3f);

            Button pauseRestartButton = CreateButton("RestartButton", pauseCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(580f, 150f), Blue, s_uiRound, true);
            CreateText("Label", pauseRestartButton.transform, "RESTART", 64f, Color.white, false, new Vector2(0f, 2f), new Vector2(520f, 115f), 3f);

            Button pauseMenuButton = CreateButton("MenuButton", pauseCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -225f), new Vector2(580f, 124f), Slate, s_uiRound, true);
            CreateText("Label", pauseMenuButton.transform, "MAIN MENU", 48f, Color.white, false, new Vector2(0f, 2f), new Vector2(520f, 95f), 2f);

            Button pauseSoundButton = CreateTogglePill(
                "SoundToggle", pauseCard, new Vector2(-145f, -380f), new Vector2(260f, 96f),
                LoadSprite("Assets/UI/icon_sound_on.png"), "SOUND", out Image pauseSoundIcon, 0.96f);
            Button pauseMusicButton = CreateTogglePill(
                "MusicToggle", pauseCard, new Vector2(145f, -380f), new Vector2(260f, 96f),
                LoadSprite("Assets/UI/icon_music_on.png"), "MUSIC", out Image pauseMusicIcon, 0.96f);

            // ================= GAME OVER PANEL =================
            RectTransform gameOverRT = CreateUI("GameOverPanel", root);
            Stretch(gameOverRT);
            CanvasGroup gameOverGroup = gameOverRT.gameObject.AddComponent<CanvasGroup>();

            Image gameOverDim = CreateImage("Dim", gameOverRT, null, new Color(0.04f, 0.08f, 0.16f, 0.58f), false);
            Stretch(gameOverDim.rectTransform);
            gameOverDim.raycastTarget = true;

            CreateRoundedPanel("Shadow", gameOverRT, new Vector2(0f, -14f), new Vector2(840f, 1030f), new Color(0.03f, 0.06f, 0.14f, 0.35f));
            Image gameOverCardImage = CreateRoundedPanel("Card", gameOverRT, Vector2.zero, new Vector2(820f, 1010f), Cream);
            gameOverCardImage.raycastTarget = true;
            RectTransform gameOverCard = gameOverCardImage.rectTransform;

            CreateText("Title", gameOverCard, "GAME OVER", 96f, Coral, false, new Vector2(0f, 385f), new Vector2(760f, 140f), 3f);

            RectTransform badgeRT = CreateUI("NewBestBadge", gameOverCard);
            badgeRT.anchorMin = badgeRT.anchorMax = new Vector2(0.5f, 0.5f);
            badgeRT.pivot = new Vector2(0.5f, 0.5f);
            badgeRT.anchoredPosition = new Vector2(0f, 268f);
            badgeRT.sizeDelta = new Vector2(310f, 74f);
            badgeRT.localRotation = Quaternion.Euler(0f, 0f, 5f);
            Image badgeImage = badgeRT.gameObject.AddComponent<Image>();
            badgeImage.sprite = s_uiRound;
            badgeImage.type = Image.Type.Sliced;
            badgeImage.color = Yellow;
            badgeImage.raycastTarget = false;
            CreateText("BadgeText", badgeRT, "NEW BEST!", 38f, DarkBrown, false, Vector2.zero, new Vector2(300f, 60f), 1f);
            badgeRT.gameObject.SetActive(false);

            CreateText("ScoreLabel", gameOverCard, "SCORE", 36f, MutedLabel, false, new Vector2(0f, 190f), new Vector2(400f, 54f), 8f);
            TextMeshProUGUI gameOverScoreText = CreateText("ScoreValue", gameOverCard, "0", 112f, Navy, false, new Vector2(0f, 92f), new Vector2(500f, 130f), 2f);

            CreateText("BestLabel", gameOverCard, "BEST", 34f, MutedLabel, false, new Vector2(0f, -5f), new Vector2(400f, 50f), 8f);
            TextMeshProUGUI gameOverBestText = CreateText("BestValue", gameOverCard, "0", 84f, Navy, false, new Vector2(0f, -78f), new Vector2(500f, 110f), 2f);

            Button restartButton = CreateButton("RestartButton", gameOverCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -215f), new Vector2(580f, 145f), Yellow, s_uiRound, true);
            CreateText("Label", restartButton.transform, "RESTART", 66f, DarkBrown, false, new Vector2(0f, 2f), new Vector2(520f, 110f), 3f);

            Button gameOverMenuButton = CreateButton("MenuButton", gameOverCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -363f), new Vector2(540f, 116f), Blue, s_uiRound, true);
            CreateText("Label", gameOverMenuButton.transform, "MAIN MENU", 50f, Color.white, false, new Vector2(0f, 2f), new Vector2(480f, 90f), 2f);

            // ================= INITIAL VISIBILITY =================
            ApplyCanvasGroup(mainGroup, 1f, true);
            ApplyCanvasGroup(hudGroup, 0f, false);
            ApplyCanvasGroup(pauseGroup, 0f, false);
            ApplyCanvasGroup(gameOverGroup, 0f, false);
            ApplyCanvasGroup(countdownGroup, 0f, false);

            // ================= WIRE UIManager =================
            SerializedObject uiSo = new SerializedObject(ui);
            P(uiSo, "mainMenuGroup").objectReferenceValue = mainGroup;
            P(uiSo, "menuHighScoreText").objectReferenceValue = menuHighScoreText;
            P(uiSo, "playButton").objectReferenceValue = playButton;
            P(uiSo, "quitButton").objectReferenceValue = quitButton;

            P(uiSo, "hudGroup").objectReferenceValue = hudGroup;
            P(uiSo, "scoreText").objectReferenceValue = scoreText;
            P(uiSo, "pauseButton").objectReferenceValue = pauseButton;

            P(uiSo, "countdownGroup").objectReferenceValue = countdownGroup;
            P(uiSo, "countdownText").objectReferenceValue = countdownText;
            P(uiSo, "countdownColor").colorValue = Color.white;
            P(uiSo, "goColor").colorValue = Yellow;

            P(uiSo, "pauseGroup").objectReferenceValue = pauseGroup;
            P(uiSo, "resumeButton").objectReferenceValue = resumeButton;
            P(uiSo, "pauseRestartButton").objectReferenceValue = pauseRestartButton;
            P(uiSo, "pauseMenuButton").objectReferenceValue = pauseMenuButton;

            P(uiSo, "gameOverGroup").objectReferenceValue = gameOverGroup;
            P(uiSo, "gameOverCard").objectReferenceValue = gameOverCard;
            P(uiSo, "gameOverScoreText").objectReferenceValue = gameOverScoreText;
            P(uiSo, "gameOverBestText").objectReferenceValue = gameOverBestText;
            P(uiSo, "newBestBadge").objectReferenceValue = badgeRT.gameObject;
            P(uiSo, "gameOverRestartButton").objectReferenceValue = restartButton;
            P(uiSo, "gameOverMenuButton").objectReferenceValue = gameOverMenuButton;

            SetObjectArray(P(uiSo, "soundButtons"), new UnityEngine.Object[] { menuSoundButton, pauseSoundButton });
            SetObjectArray(P(uiSo, "musicButtons"), new UnityEngine.Object[] { menuMusicButton, pauseMusicButton });
            SetObjectArray(P(uiSo, "soundIcons"), new UnityEngine.Object[] { menuSoundIcon, pauseSoundIcon });
            SetObjectArray(P(uiSo, "musicIcons"), new UnityEngine.Object[] { menuMusicIcon, pauseMusicIcon });

            P(uiSo, "soundOnSprite").objectReferenceValue = LoadSprite("Assets/UI/icon_sound_on.png");
            P(uiSo, "soundOffSprite").objectReferenceValue = LoadSprite("Assets/UI/icon_sound_off.png");
            P(uiSo, "musicOnSprite").objectReferenceValue = LoadSprite("Assets/UI/icon_music_on.png");
            P(uiSo, "musicOffSprite").objectReferenceValue = LoadSprite("Assets/UI/icon_music_off.png");
            P(uiSo, "panelFadeDuration").floatValue = 0.3f;
            uiSo.ApplyModifiedPropertiesWithoutUndo();

            return ui;
        }

        private static void SetObjectArray(SerializedProperty property, UnityEngine.Object[] values)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        private static void ApplyCanvasGroup(CanvasGroup group, float alpha, bool interactive)
        {
            group.alpha = alpha;
            group.interactable = interactive;
            group.blocksRaycasts = interactive;
        }

        private static RectTransform CreateUI(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void CenterElement(RectTransform rt, Vector2 anchoredPosition, Vector2 size)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
        }

        private static void CenterIcon(RectTransform rt, float size)
        {
            CenterElement(rt, Vector2.zero, new Vector2(size, size));
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color, bool sliced)
        {
            RectTransform rt = CreateUI(name, parent);
            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            if (sliced)
            {
                image.type = Image.Type.Sliced;
            }

            return image;
        }

        private static Image CreateRoundedPanel(string name, Transform parent, Vector2 anchoredPosition, Vector2 size, Color color)
        {
            Image image = CreateImage(name, parent, s_uiRound, color, true);
            CenterElement(image.rectTransform, anchoredPosition, size);
            return image;
        }

        private static TextMeshProUGUI CreateText(
            string name, Transform parent, string content, float fontSize, Color color, bool outline,
            Vector2 anchoredPosition, Vector2 size, float spacing = 0f)
        {
            RectTransform rt = CreateUI(name, parent);
            CenterElement(rt, anchoredPosition, size);

            TextMeshProUGUI text = rt.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = s_font;
            if (outline)
            {
                text.fontSharedMaterial = s_outlineMat;
            }

            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = FontStyles.Bold;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.characterSpacing = spacing;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(
            string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition,
            Vector2 size, Color backgroundColor, Sprite sprite, bool sliced)
        {
            RectTransform rt = CreateUI(name, parent);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;

            Image image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = backgroundColor;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.raycastTarget = true;

            Button button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;

            UIButtonEffects effects = rt.gameObject.AddComponent<UIButtonEffects>();
            SerializedObject fxSo = new SerializedObject(effects);
            P(fxSo, "hoverScale").floatValue = 1.07f;
            P(fxSo, "pressScale").floatValue = 0.94f;
            P(fxSo, "hoverTilt").floatValue = 2.2f;
            P(fxSo, "animationSpeed").floatValue = 16f;
            fxSo.ApplyModifiedPropertiesWithoutUndo();

            return button;
        }

        /// <summary>Small pill-shaped toggle button with an icon on the left and a label on the right.</summary>
        private static Button CreateTogglePill(
            string name, Transform parent, Vector2 anchoredPosition, Vector2 size,
            Sprite iconSprite, string label, out Image iconImage, float backgroundAlpha = 0.78f)
        {
            Button button = CreateButton(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                anchoredPosition, size, new Color(0.06f, 0.12f, 0.24f, backgroundAlpha), s_uiRound, true);

            iconImage = CreateImage("Icon", button.transform, iconSprite, Color.white, false);
            CenterElement(iconImage.rectTransform, new Vector2(-78f, 0f), new Vector2(56f, 56f));

            CreateText("Label", button.transform, label, 32f, Color.white, false, new Vector2(30f, 2f), new Vector2(140f, 50f), 1f);
            return button;
        }

        // ------------------------------------------------------------------
        // Small helpers
        // ------------------------------------------------------------------

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new Exception("[FloppyBirdBuilder] Sprite not found: " + path);
            }

            return sprite;
        }

        private static AudioClip LoadClip(string path)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null)
            {
                throw new Exception("[FloppyBirdBuilder] AudioClip not found: " + path);
            }

            return clip;
        }

        private static SerializedProperty P(SerializedObject so, string name)
        {
            SerializedProperty property = so.FindProperty(name);
            if (property == null)
            {
                throw new Exception("[FloppyBirdBuilder] Serialized field '" + name + "' not found on " + so.targetObject.GetType().Name);
            }

            return property;
        }

        private static void SetTag(GameObject go, string tag)
        {
            SerializedObject so = new SerializedObject(go);
            so.FindProperty("m_TagString").stringValue = tag;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Color Hex(string hex)
        {
            return new Color32(
                Convert.ToByte(hex.Substring(0, 2), 16),
                Convert.ToByte(hex.Substring(2, 2), 16),
                Convert.ToByte(hex.Substring(4, 2), 16),
                255);
        }
    }
}
