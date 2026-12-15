using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityCoder.CameraControllers.Editor
{
    public sealed class ControllerSetupWizard : EditorWindow
    {
        private ControllerPreset[] presets;
        private int selected;
        private string search = "", group = "All";
        private Vector2 scroll, listScroll;
        private GameObject character;
        private Camera camera;
        private bool useExistingCamera = true, useSelection = true;
        [MenuItem("Tools/UnityCoder/Camera & Character Controllers/Setup Wizard")]
        public static void Open() => GetWindow<ControllerSetupWizard>("Controller Setup");
        private void OnEnable() { presets = ControllerPresets.Create(); minSize = new Vector2(510, 550); }
        private string layoutSearch = "", layoutGroup = "All";
        private int layoutSelected;
        private bool layoutUseSelection = true, layoutUseExistingCamera = true;
        private bool actionPending;

        private void OnGUI()
        {
            if (presets == null || presets.Length == 0) presets = ControllerPresets.Create();
            // Keep the control tree identical between Layout and subsequent GUI events.
            if (Event.current.type == EventType.Layout)
            {
                layoutSearch = search;
                layoutGroup = group;
                layoutSelected = Mathf.Clamp(selected, 0, presets.Length - 1);
                layoutUseSelection = useSelection;
                layoutUseExistingCamera = useExistingCamera;
            }
            EditorGUILayout.LabelField("Camera & Character Controllers", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Select a preset, configure an existing scene, or generate a standalone test scene. Existing controller conflicts are reported rather than removed.", MessageType.Info);
            search = EditorGUILayout.TextField("Search", search);
            string[] groups = new[] { "All" }.Concat(presets.Select(p => p.Group).Distinct()).ToArray();
            group = groups[EditorGUILayout.Popup("Category", Mathf.Max(0, Array.IndexOf(groups, group)), groups)];
            using (var list = new EditorGUILayout.ScrollViewScope(listScroll, GUILayout.Height(Mathf.Clamp(position.height * .32f, 140, 280))))
            {
                listScroll = list.scrollPosition;
                for (int i = 0; i < presets.Length; i++)
                {
                    var p = presets[i];
                    if (layoutGroup != "All" && p.Group != layoutGroup || !string.IsNullOrEmpty(layoutSearch) && (p.Name + " " + p.Description).IndexOf(layoutSearch, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (GUILayout.Toggle(selected == i, p.Name + "  [" + p.Group + "]", "Button")) selected = i;
                }
            }
            var preset = presets[Mathf.Clamp(layoutSelected, 0, presets.Length - 1)];
            Action requestedAction = null;
            using (var details = new EditorGUILayout.ScrollViewScope(scroll))
            {
                scroll = details.scrollPosition;
                EditorGUILayout.LabelField(preset.Name, EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(preset.Description, MessageType.None);
                EditorGUILayout.LabelField("Movement", preset.Motor.ToString());
                EditorGUILayout.LabelField("Camera", preset.Camera.ToString());
                useSelection = EditorGUILayout.Toggle("Use selected scene object", useSelection);
                if (!layoutUseSelection) character = (GameObject)EditorGUILayout.ObjectField("Character / target", character, typeof(GameObject), true);
                GameObject target = layoutUseSelection ? Selection.activeGameObject : character;
                if (layoutUseSelection) EditorGUILayout.LabelField("Target", target ? target.name : "Create new / no target");
                useExistingCamera = EditorGUILayout.Toggle("Reuse existing camera", useExistingCamera);
                if (layoutUseExistingCamera) camera = (Camera)EditorGUILayout.ObjectField("Camera (optional)", camera, typeof(Camera), true);
                EditorGUILayout.HelpBox(Controls(preset), MessageType.Info);
                using (new EditorGUI.DisabledScope(actionPending || EditorApplication.isPlayingOrWillChangePlaymode))
                {
                    if (GUILayout.Button("Set Up in Current Scene", GUILayout.Height(32)))
                    {
                        Camera chosenCamera = layoutUseExistingCamera ? (camera ? camera : Camera.main) : null;
                        requestedAction = () => Setup(preset, target, chosenCamera, false);
                    }
                    if (GUILayout.Button("Create Playable Sample Level", GUILayout.Height(36))) requestedAction = () => CreateSample(preset);
                }
                EditorGUILayout.LabelField("Manual setup: Add Component > Camera Controllers. Assign the input, target and movement references in the Inspector.", EditorStyles.wordWrappedLabel);
            }
            if (requestedAction != null) QueueAction(requestedAction);
        }
        private void QueueAction(Action action)
        {
            if (actionPending) return;
            actionPending = true;
            // Scene changes, dialogs and imports must not interrupt an active layout group.
            EditorApplication.delayCall += () =>
            {
                if (!this) return;
                try
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode) action();
                }
                catch (Exception ex) when (!(ex is ExitGUIException))
                {
                    Debug.LogException(ex);
                    EditorUtility.DisplayDialog("Controller Setup", ex.Message, "OK");
                }
                finally
                {
                    actionPending = false;
                    if (this) Repaint();
                }
            };
        }
        private static bool Is2D(ControllerPreset p) => p.Motor == MotorKind.Character2D || p.Camera == CameraStyle.SideScroll || p.Camera == CameraStyle.TopDown2D || p.Camera == CameraStyle.Pan2D;
        private static bool RequiresTarget(CameraStyle s) => s != CameraStyle.FreeFly && s != CameraStyle.Strategy && s != CameraStyle.Pan2D && s != CameraStyle.Fixed && s != CameraStyle.Rail;
        private static T Add<T>(GameObject obj) where T : Component => obj.GetComponent<T>() ? obj.GetComponent<T>() : Undo.AddComponent<T>(obj);
        private static void Validate(GameObject target, Camera cam, ControllerPreset p)
        {
            if (target && (!target.scene.IsValid() || EditorUtility.IsPersistent(target))) throw new InvalidOperationException("Select an object in a loaded scene, not a prefab asset.");
            if (cam && (!cam.gameObject.scene.IsValid() || EditorUtility.IsPersistent(cam))) throw new InvalidOperationException("Choose a scene camera.");
            if (target && cam && target == cam.gameObject && p.Motor != MotorKind.None) throw new InvalidOperationException("Choose a separate character and camera.");
            if (!target || p.Motor == MotorKind.None) return;
            if ((target.GetComponent<CharacterMotor3D>() && p.Motor != MotorKind.Character3D) || (target.GetComponent<CharacterMotor2D>() && p.Motor != MotorKind.Character2D) || (target.GetComponent<VehicleMotor>() && p.Motor != MotorKind.Vehicle) || (target.GetComponent<FlightMotor>() && p.Motor != MotorKind.Flight)) throw new InvalidOperationException("Another package motor is attached. Remove it manually or select a different object.");
            if ((p.Motor == MotorKind.Character3D && target.GetComponent<Rigidbody>()) || (p.Motor != MotorKind.Character3D && target.GetComponent<CharacterController>())) throw new InvalidOperationException("Incompatible Rigidbody / CharacterController on the target. Remove or replace it manually.");
            if ((p.Motor != MotorKind.Character2D && target.GetComponent<Rigidbody2D>()) || (p.Motor == MotorKind.Character2D && target.GetComponent<Rigidbody>())) throw new InvalidOperationException("Incompatible 2D / 3D Rigidbody on the target.");
        }
        private static void Setup(ControllerPreset p, GameObject target, Camera cam, bool sample)
        {
            Validate(target, cam, p);
            bool createdTarget = !target && (p.Motor != MotorKind.None || RequiresTarget(p.Camera));
            if (createdTarget) target = CreateTarget(p);
            if (cam && target && cam.transform.IsChildOf(target.transform) && target != cam.gameObject) throw new InvalidOperationException("Move the camera outside the character hierarchy before setup, or create a separate camera.");
            if (cam && target == cam.gameObject && RequiresTarget(p.Camera)) throw new InvalidOperationException("Camera and tracking target must be separate objects.");
            if (!cam)
            {
                var go = new GameObject("Controller Camera"); Undo.RegisterCreatedObjectUndo(go, "Create camera");
                cam = Undo.AddComponent<Camera>(go);
                if (!FindAnyObjectByType<AudioListener>()) Undo.AddComponent<AudioListener>(go);
                if (!Camera.main) go.tag = "MainCamera";
            }
            GameObject inputOwner = p.Motor != MotorKind.None ? target : cam.gameObject;
            var input = Add<ControllerInput>(inputOwner); Undo.RecordObject(input, "Configure input");
            input.touch = true; input.drawTouchControls = p.Mobile; input.touchTapOnly = p.Name.Contains("Tap to Move"); input.touchPanOnly = p.Camera == CameraStyle.Pan2D || p.Camera == CameraStyle.Strategy && p.Mobile;
            if (p.Motor == MotorKind.Character3D)
            {
                var m = Add<CharacterMotor3D>(target); Undo.RecordObject(m, "Configure character");
                m.input = input; m.view = cam.transform; m.style = (CharacterStyle3D)p.MotorStyle; m.speed = p.Speed; m.sprintSpeed = p.Speed * 1.6f;
                m.allowJump = m.style != CharacterStyle3D.TopDown && m.style != CharacterStyle3D.Isometric && m.style != CharacterStyle3D.ClickToMove && m.style != CharacterStyle3D.TwinStick && m.style != CharacterStyle3D.FreeFly;
                m.allowCrouch = m.style == CharacterStyle3D.FirstPerson || m.style == CharacterStyle3D.ThirdPerson;
                m.acceleration = p.Name.Contains("Souls") ? 11 : p.Name.Contains("Mario") ? 32 : 22;
                m.airAcceleration = p.Name.Contains("Quake") ? 20 : 8;
                m.jumpHeight = p.Name.Contains("Mario") ? 2.4f : 1.4f;
                if ((sample || createdTarget) && p.Camera == CameraStyle.FirstPerson) foreach (var renderer in target.GetComponentsInChildren<Renderer>()) renderer.enabled = false;
            }
            if (p.Motor == MotorKind.Character2D)
            {
                var m = Add<CharacterMotor2D>(target); Undo.RecordObject(m, "Configure character");
                m.input = input; m.style = (CharacterStyle2D)p.MotorStyle; m.speed = p.Speed; m.acceleration = m.style == CharacterStyle2D.Swimming ? 8 : 45;
                m.extraJumps = p.Name.Contains("Metroidvania") ? 1 : 0;
                if (!m.visual && target.transform.childCount > 0 && (sample || target.transform.GetChild(0).name == "Visual")) m.visual = target.transform.GetChild(0);
                var rb = target.GetComponent<Rigidbody2D>(); Undo.RecordObject(rb, "Configure 2D body"); rb.bodyType = RigidbodyType2D.Dynamic; rb.gravityScale = m.style == CharacterStyle2D.Platformer || m.style == CharacterStyle2D.AutoRunner ? m.gravityScale : 0;
            }
            if (p.Motor == MotorKind.Vehicle)
            {
                var m = Add<VehicleMotor>(target); Undo.RecordObject(m, "Configure vehicle");
                m.input = input; m.style = (VehicleStyle)p.MotorStyle; m.maxSpeed = p.Speed;
                m.grip = m.style == VehicleStyle.Drift ? 2.2f : m.style == VehicleStyle.Hovercraft || m.style == VehicleStyle.Boat ? 3 : 9;
                m.steering = m.style == VehicleStyle.Kart ? 145 : m.style == VehicleStyle.Tank ? 70 : 105;
                if (!m.visual && target.transform.childCount > 0 && (sample || target.transform.GetChild(0).name == "Visual")) m.visual = target.transform.GetChild(0);
                EnsureCollider(target);
            }
            if (p.Motor == MotorKind.Flight)
            {
                var m = Add<FlightMotor>(target); Undo.RecordObject(m, "Configure flight"); m.input = input; m.style = (FlightStyle)p.MotorStyle; m.speed = p.Speed; EnsureCollider(target);
            }
            var rig = Add<CameraRig>(cam.gameObject); Undo.RecordObject(rig, "Configure camera rig"); Undo.RecordObject(cam, "Configure camera"); Undo.RecordObject(cam.transform, "Position camera");
            rig.input = input; rig.style = p.Camera; rig.target = target ? target.transform : null;
            rig.distance = p.Distance; rig.yaw = p.Yaw; rig.pitch = p.Pitch; rig.useOrthographic = p.Orthographic;
            rig.orthographicSize = Is2D(p) ? 6 : 8; rig.maxDistance = 60;
            rig.lockCursor = !p.Mobile && (p.Motor == MotorKind.Flight || p.Camera == CameraStyle.FirstPerson || p.Camera == CameraStyle.Orbit || p.Camera == CameraStyle.Shoulder || p.Camera == CameraStyle.FreeFly);
            rig.rotateOnlyWhileHeld = p.Camera == CameraStyle.Strategy; rig.edgeScroll = p.Camera == CameraStyle.Strategy;
            rig.avoidObstacles = !Is2D(p) && p.Camera != CameraStyle.TopDown && p.Camera != CameraStyle.Isometric;
            rig.targetOffset = Is2D(p) ? Vector3.zero : p.Camera == CameraStyle.FirstPerson ? new Vector3(0, .65f, 0) : new Vector3(0, .5f, 0);
            if (target && p.Camera == CameraStyle.FirstPerson && target.TryGetComponent<CharacterController>(out var cc)) rig.targetOffset = cc.center + Vector3.up * (cc.height * .38f);
            rig.fixedOffset = p.Name == "3D Side Scroller" ? new Vector3(0, 3, -12) : new Vector3(0, 6, -9);
            cam.orthographic = p.Orthographic; cam.orthographicSize = rig.orthographicSize;
            if (sample) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.22f, .31f, .42f); }
            Vector3 focus = target ? target.transform.position + rig.targetOffset : Vector3.zero;
            if (sample || p.Camera != CameraStyle.Fixed && p.Camera != CameraStyle.LookAt && p.Camera != CameraStyle.FreeFly && p.Camera != CameraStyle.Rail)
            {
                Quaternion rot = Quaternion.Euler(p.Pitch, p.Yaw, 0);
                Vector3 pos = focus - rot * Vector3.forward * Mathf.Max(0, p.Distance);
                if (p.Camera == CameraStyle.FirstPerson) pos = focus;
                if (p.Camera == CameraStyle.FixedFollow) { pos = focus + rig.fixedOffset; rot = Quaternion.LookRotation(focus - pos); }
                if (p.Camera == CameraStyle.FreeFly || p.Camera == CameraStyle.Fixed || p.Camera == CameraStyle.LookAt || p.Camera == CameraStyle.Rail) { pos = new Vector3(0, 7, -13); rot = Quaternion.Euler(20, 0, 0); }
                cam.transform.SetPositionAndRotation(pos, rot);
            }
            if (sample && p.Camera == CameraStyle.Rail)
            {
                var root = new GameObject("Rail Waypoints");
                rig.railPoints = new Transform[4];
                for (int i = 0; i < 4; i++) { var go = new GameObject("Waypoint " + (i + 1)); go.transform.SetParent(root.transform); go.transform.position = new Vector3(i % 2 == 0 ? -9 : 9, 4 + i, -12 + i * 7); rig.railPoints[i] = go.transform; }
            }
            EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
            if (target) { EditorUtility.SetDirty(target); EditorSceneManager.MarkSceneDirty(target.scene); }
            Selection.activeGameObject = target ? target : cam.gameObject;
        }
        private static void EnsureCollider(GameObject go) { if (!go.GetComponentInChildren<Collider>()) Undo.AddComponent<BoxCollider>(go); }
        private static GameObject CreateTarget(ControllerPreset p)
        {
            var go = new GameObject(p.Motor == MotorKind.None ? "Camera Target" : "Player"); Undo.RegisterCreatedObjectUndo(go, "Create controller target");
            go.transform.position = p.Motor == MotorKind.Flight ? new Vector3(0, 10, 0) : Is2D(p) ? new Vector3(0, 1, 0) : new Vector3(0, 1.15f, 0);
            var type = p.Motor == MotorKind.Character3D ? PrimitiveType.Capsule : PrimitiveType.Cube;
            var visual = GameObject.CreatePrimitive(type); visual.name = "Visual"; visual.transform.SetParent(go.transform, false);
            Undo.RegisterCreatedObjectUndo(visual, "Create visual"); DestroyImmediate(visual.GetComponent<Collider>());
            if (Is2D(p))
            {
                DestroyImmediate(visual.GetComponent<MeshRenderer>()); DestroyImmediate(visual.GetComponent<MeshFilter>());
                var sr = visual.AddComponent<SpriteRenderer>(); sr.sprite = SampleSprite(); SetSpriteMaterial(sr); sr.color = new Color(.20f, .72f, .95f); sr.sortingOrder = 2;
                visual.transform.localScale = new Vector3(.8f, 1, 1);
                if (p.Motor == MotorKind.Character2D) { var col = Add<BoxCollider2D>(go); col.size = new Vector2(.8f, 1); }
            }
            else if (p.Motor == MotorKind.Vehicle || p.Motor == MotorKind.Flight)
            {
                visual.transform.localScale = new Vector3(p.Name.Contains("Bike") ? .65f : 1.6f, .75f, 2.7f);
                var col = Add<BoxCollider>(go); col.size = visual.transform.localScale;
                var nose = GameObject.CreatePrimitive(PrimitiveType.Cube); nose.name = "Forward Marker"; nose.transform.SetParent(visual.transform, false); nose.transform.localPosition = new Vector3(0, .55f, .35f); nose.transform.localScale = new Vector3(.4f, .25f, .18f); DestroyImmediate(nose.GetComponent<Collider>());
            }
            return go;
        }
        private static void CreateSample(ControllerPreset p)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var light = new GameObject("Directional Light"); light.transform.rotation = Quaternion.Euler(45, -35, 0); light.AddComponent<Light>().type = LightType.Directional;
            EnsureSampleFolder();
            if (Is2D(p)) Build2D(p); else Build3D(p);
            GameObject target = p.Motor != MotorKind.None || RequiresTarget(p.Camera) || p.Camera == CameraStyle.Rail ? CreateTarget(p) : null;
            Setup(p, target, null, true);
            var help = new GameObject("Sample Instructions").AddComponent<SampleInstructions>(); help.instructions = p.Name + "\n" + Controls(p);
            string file = string.Concat(p.Name.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/CameraControllersSamples/" + file + ".unity");
            if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Sample scene could not be saved.");
            Debug.Log("Created controller sample: " + path);
        }
        private static void EnsureSampleFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/CameraControllersSamples")) AssetDatabase.CreateFolder("Assets", "CameraControllersSamples");
        }
        private static void SetSpriteMaterial(SpriteRenderer renderer)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (!shader || !UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline) return;
            const string path = "Assets/CameraControllersSamples/ControllerSampleSprite.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            renderer.sharedMaterial = mat;
        }
        private static Sprite SampleSprite()
        {
            EnsureSampleFolder();
            const string path = "Assets/CameraControllersSamples/ControllerSampleSquare.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite) return sprite;
            var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            texture.SetPixels(Enumerable.Repeat(Color.white, 64).ToArray()); texture.Apply();
            System.IO.File.WriteAllBytes(path, texture.EncodeToPNG()); DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single; importer.spritePixelsPerUnit = 8; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        private const string GridTexturePath = "Packages/com.unitycoder.cameracontrollers/SampleResources/UV_Debug_Gray.png";
        // The source image has ten large checker cells across its width.
        private const float GridWorldSize = 10f;

        private static Material GroundMaterial()
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(GridTexturePath);
            if (!texture) throw new InvalidOperationException("Sample grid texture not found: " + GridTexturePath);
            var pipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
            string pipelineName = pipeline ? pipeline.GetType().Name : "BuiltIn";
            string shaderName = pipelineName.Contains("Universal") ? "Universal Render Pipeline/Lit" : pipelineName.Contains("HDRender") ? "HDRP/Lit" : "Standard";
            var shader = Shader.Find(shaderName);
            if (!shader || !shader.isSupported) throw new InvalidOperationException("No supported sample ground shader: " + shaderName);
            EnsureSampleFolder();
            string path = "Assets/CameraControllersSamples/GroundGrid_" + pipelineName + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat) return mat;
            mat = new Material(shader);
            mat.name = "Sample Ground Grid";
            if (mat.HasProperty("_BaseColorMap")) mat.SetTexture("_BaseColorMap", texture);
            else if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture);
            else mat.mainTexture = texture;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            else mat.color = Color.white;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
        private static void ApplyGroundGrid3D(GameObject go, Vector3 scale)
        {
            var filter = go.GetComponent<MeshFilter>();
            // Bake face UVs in world-sized units, keeping the collider and cube scale unchanged.
            string dimensions = FormattableString.Invariant($"{scale.x:R}_{scale.y:R}_{scale.z:R}");
            string path = "Assets/CameraControllersSamples/GroundGridMesh_" + dimensions + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                mesh = Instantiate(filter.sharedMesh);
                mesh.name = "Sample Ground Grid " + dimensions;
                var vertices = mesh.vertices;
                var normals = mesh.normals;
                var uv = new Vector2[vertices.Length];
                for (int i = 0; i < vertices.Length; i++)
                {
                    Vector3 v = Vector3.Scale(vertices[i] + Vector3.one * .5f, scale) / GridWorldSize;
                    Vector3 n = normals[i];
                    if (Mathf.Abs(n.y) > .5f) uv[i] = new Vector2(v.x, v.z);
                    else if (Mathf.Abs(n.x) > .5f) uv[i] = new Vector2(v.z, v.y);
                    else uv[i] = new Vector2(v.x, v.y);
                }
                mesh.uv = uv;
                mesh.RecalculateTangents();
                AssetDatabase.CreateAsset(mesh, path);
            }
            filter.sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = GroundMaterial();
        }
        private static void ApplyGroundGrid2D(GameObject go, SpriteRenderer renderer, Vector3 scale)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GridTexturePath);
            if (!sprite) throw new InvalidOperationException("Sample grid sprite not found: " + GridTexturePath);
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            go.transform.localScale = Vector3.one;
            renderer.size = new Vector2(scale.x, scale.y);
        }
        private static GameObject Block(string name, Vector3 pos, Vector3 scale, bool is2D = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            if (is2D)
            {
                DestroyImmediate(go.GetComponent<Collider>()); DestroyImmediate(go.GetComponent<MeshRenderer>()); DestroyImmediate(go.GetComponent<MeshFilter>());
                var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = SampleSprite(); SetSpriteMaterial(sr); sr.color = name == "Background" ? new Color(.15f, .21f, .28f) : new Color(.45f, .68f, .43f);
                bool ground = name == "Ground" || name == "Background";
                if (ground) ApplyGroundGrid2D(go, sr, scale);
                if (name == "Background") sr.sortingOrder = -5;
                else
                {
                    var collider = go.AddComponent<BoxCollider2D>();
                    if (ground) { collider.autoTiling = false; collider.size = new Vector2(scale.x, scale.y); }
                }
            }
            else if (name == "Ground" || name == "Water surface (collision proxy)") ApplyGroundGrid3D(go, scale);
            return go;
        }
        private static void Build2D(ControllerPreset p)
        {
            bool platform = p.Motor == MotorKind.Character2D && ((CharacterStyle2D)p.MotorStyle == CharacterStyle2D.Platformer || (CharacterStyle2D)p.MotorStyle == CharacterStyle2D.AutoRunner) || p.Camera == CameraStyle.SideScroll;
            if (platform)
            {
                Block("Ground", new Vector3(15, -.5f, 0), new Vector3(70, 1, 1), true);
                for (int i = 0; i < 8; i++) Block("Platform " + i, new Vector3(4 + i * 5, 1 + i % 3 * .65f, 0), new Vector3(2.6f, .35f, 1), true);
                Block("Left wall", new Vector3(-12, 4, 0), new Vector3(1, 8, 1), true);
            }
            else
            {
                Block("Background", new Vector3(0, 0, 1), new Vector3(32, 24, 1), true);
                for (int i = 0; i < 7; i++) Block("Obstacle " + i, new Vector3(-10 + i * 3, i % 2 == 0 ? 4 : -4, 0), new Vector3(1.5f, 2, .5f), true);
                Block("Left wall", new Vector3(-16, 0, 0), new Vector3(1, 24, 1), true); Block("Right wall", new Vector3(16, 0, 0), new Vector3(1, 24, 1), true);
                Block("Top wall", new Vector3(0, 12, 0), new Vector3(32, 1, 1), true); Block("Bottom wall", new Vector3(0, -12, 0), new Vector3(32, 1, 1), true);
            }
        }
        private static void Build3D(ControllerPreset p)
        {
            bool wide = p.Motor == MotorKind.Vehicle || p.Motor == MotorKind.Flight;
            Block(p.Name.Contains("Boat") ? "Water surface (collision proxy)" : "Ground", new Vector3(0, -.5f, 20), new Vector3(wide ? 220 : 50, 1, wide ? 240 : 70));
            for (int i = 0; i < 10; i++) Block("Obstacle " + i, new Vector3(i % 2 == 0 ? -5 - i : 5 + i, 1 + i % 3, 5 + i * 5), new Vector3(2, 2 + i % 3 * 2, 3));
            if (!wide)
            {
                for (int i = 0; i < 4; i++) Block("Step " + i, new Vector3(4, .15f + i * .15f, 2 + i * 1.2f), new Vector3(2, .3f + i * .3f, 1.2f));
                Block("Low passage", new Vector3(-4, 1.65f, 3), new Vector3(3, .3f, 3));
            }
            if (p.Motor == MotorKind.Flight) for (int i = 0; i < 4; i++) Block("Flight tower " + i, new Vector3(15 - i * 10, 6, 25 + i * 20), new Vector3(3, 12, 3));
            for (int i = 0; i < 10; i++) { var marker = Block("Ground marker " + i, new Vector3(0, .025f, 4 + i * 5), new Vector3(.3f, .05f, 2)); DestroyImmediate(marker.GetComponent<Collider>()); }
        }
        private static string Controls(ControllerPreset p)
        {
            if (p.Motor == MotorKind.Flight) return "WASD move / throttle, mouse or right stick steer, Q/E altitude or roll. Airplane: W/S changes throttle; A/D banks.";
            if (p.Motor == MotorKind.Vehicle) return "W/S throttle and reverse, A/D steer, Space brake. Gamepad left stick and west button.";
            if (p.Camera == CameraStyle.Strategy || p.Camera == CameraStyle.Pan2D) return "WASD pan, middle drag pan, wheel zoom. Strategy: right drag rotate, edge scroll. Touch pan: drag and pinch.";
            if (p.Camera == CameraStyle.FreeFly || p.Motor == MotorKind.Character3D && p.MotorStyle == (int)CharacterStyle3D.FreeFly) return "WASD move, mouse look, Q/E altitude, Shift sprint, Esc releases cursor.";
            if (p.Motor == MotorKind.Character3D && p.MotorStyle == (int)CharacterStyle3D.ClickToMove) return "Click / tap the ground to move. Direct path only; WASD overrides destination.";
            if (p.Motor == MotorKind.None) return "Mouse / right stick rotates interactive cameras; wheel zooms supported modes. Esc releases cursor. Fixed, Look At and Rail are automatic.";
            return "WASD / arrows or left stick move, mouse / right stick look or aim, Space jump, Shift sprint, Ctrl crouch where enabled. Esc releases cursor. Mobile: left drag move, right drag look, top-right jump.";
        }
    }
}
