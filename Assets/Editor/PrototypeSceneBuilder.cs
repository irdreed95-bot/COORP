#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using CorruptState.Player;
using CorruptState.CameraSystem;
using CorruptState.Input;
using CorruptState.Economy;
using CorruptState.Inventory;
using CorruptState.UI;
using CorruptState.Interaction;
using CorruptState.Jobs;
using CorruptState.Factions;
using CorruptState.Progression;
using CorruptState.Onboarding;
using CorruptState.Phone;

namespace CorruptState.Editor
{
    public static class PrototypeSceneBuilder
    {
        [MenuItem("CORRUPT STATE/Generate Prototype Scene")]
        public static void Generate()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "Prototype";

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Prototype_Ground";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);

            Material roadMaterial = CreateMaterial(new Color(0.12f, 0.13f, 0.15f));
            Material buildingMaterial = CreateMaterial(new Color(0.48f, 0.52f, 0.58f));
            Material waterMaterial = CreateMaterial(new Color(0.08f, 0.34f, 0.48f));

            CreateBlock("Main_Road_East_West", new Vector3(0f, 0.04f, 0f), new Vector3(120f, 0.08f, 5f), roadMaterial);
            CreateBlock("Main_Road_North_South", new Vector3(0f, 0.05f, 0f), new Vector3(5f, 0.09f, 120f), roadMaterial);
            CreateBlock("Coastal_Water", new Vector3(54f, -0.03f, 0f), new Vector3(10f, 0.04f, 120f), waterMaterial);

            for (int x = -5; x <= 5; x++)
            for (int z = -5; z <= 5; z++)
            {
                if (x == 0 || z == 0 || (Mathf.Abs(x) <= 1 && Mathf.Abs(z) <= 1)) continue;
                float height = 5f + Mathf.Abs((x * 7 + z * 11) % 5) * 2.5f;
                GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.name = "City_Building";
                block.transform.position = new Vector3(x * 9f, height * 0.5f, z * 9f);
                block.transform.localScale = new Vector3(6f, height, 6f);
                block.GetComponent<Renderer>().material = buildingMaterial;
            }

            CreateDistrictSign("DOWNTOWN", new Vector3(0f, 3f, 14f));
            CreateDistrictSign("COASTAL DISTRICT", new Vector3(42f, 3f, 18f));
            CreateDistrictSign("FOREST DISTRICT", new Vector3(-42f, 3f, 18f));
            CreateDistrictSign("MOUNTAIN DISTRICT", new Vector3(-42f, 3f, -42f));
            CreateDistrictSign("DESERT DISTRICT", new Vector3(42f, 3f, -42f));

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.05f, 0f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.45f;
            cc.center = Vector3.zero;
            ThirdPersonPlayerController controller = player.AddComponent<ThirdPersonPlayerController>();
            PlayerRuntimeProfile profile = player.AddComponent<PlayerRuntimeProfile>();
            PlayerNeeds needs = player.GetComponent<PlayerNeeds>();
            Wallet wallet = player.GetComponent<Wallet>();
            player.AddComponent<InventorySystem>();
            player.AddComponent<JobAssignment>();
            player.AddComponent<FactionMembership>();
            player.AddComponent<PlayerProgression>();
            player.AddComponent<CitizenOnboarding>();
            player.AddComponent<PhoneController>();
            InteractionScanner scanner = player.AddComponent<InteractionScanner>();

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
            }
            ThirdPersonCameraFollow follow = camera.gameObject.AddComponent<ThirdPersonCameraFollow>();
            follow.SetTarget(player.transform);
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("cameraTransform").objectReferenceValue = camera.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            SerializedObject scannerSerialized = new SerializedObject(scanner);
            scannerSerialized.FindProperty("viewCamera").objectReferenceValue = camera;
            scannerSerialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject input = new GameObject("Prototype_Input");
            input.AddComponent<PrototypeInputBridge>();
            SerializedObject bridge = new SerializedObject(input.GetComponent<PrototypeInputBridge>());
            bridge.FindProperty("player").objectReferenceValue = controller;
            bridge.ApplyModifiedPropertiesWithoutUndo();

            GameObject hudObject = new GameObject("Prototype_Mobile_HUD");
            PrototypeMobileHud hud = hudObject.AddComponent<PrototypeMobileHud>();
            SerializedObject hudSerialized = new SerializedObject(hud);
            hudSerialized.FindProperty("player").objectReferenceValue = controller;
            hudSerialized.FindProperty("needs").objectReferenceValue = needs;
            hudSerialized.FindProperty("wallet").objectReferenceValue = wallet;
            hudSerialized.FindProperty("profile").objectReferenceValue = profile;
            hudSerialized.FindProperty("interactionScanner").objectReferenceValue = scanner;
            hudSerialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Prototype.unity");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Prototype.unity", true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("CORRUPT STATE prototype scene generated.");
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().material = material;
        }

        private static void CreateDistrictSign(string label, Vector3 position)
        {
            GameObject sign = new GameObject("District_Sign_" + label.Replace(" ", "_"));
            sign.transform.position = position;
            TextMesh text = sign.AddComponent<TextMesh>();
            text.text = label;
            text.fontSize = 48;
            text.characterSize = 0.16f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
        }
    }
}
#endif
