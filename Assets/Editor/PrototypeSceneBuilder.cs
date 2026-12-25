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

            for (int x = -5; x <= 5; x++)
            for (int z = -5; z <= 5; z++)
            {
                if ((x + z) % 3 != 0 || (Mathf.Abs(x) < 2 && Mathf.Abs(z) < 2)) continue;
                GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.name = "City_Block";
                block.transform.position = new Vector3(x * 4f, 1.5f, z * 4f);
                block.transform.localScale = new Vector3(2.5f, 3f, 2.5f);
            }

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
    }
}
#endif
