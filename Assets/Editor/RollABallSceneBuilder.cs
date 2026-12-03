using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Editor utility that programmatically builds the complete Roll-a-Ball scene,
/// prefabs, materials, tags, UI, and custom gameplay modifications.
/// </summary>
public static class RollABallSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string MaterialsDir = "Assets/Materials";
    private const string PrefabsDir = "Assets/Prefabs";

    [MenuItem("Tools/Roll-a-Ball/Build Complete Scene")]
    public static void BuildScene()
    {
        EnsureDirectories();
        EnsureTags(new[] { "Ground", "PickUp", "BoostPad", "Hazard" });

        // Create materials
        Material groundMat = CreateOrUpdateMaterial("GroundMat", new Color(0.13f, 0.17f, 0.21f), 0.05f, 0.2f, false, Color.black);
        Material wallMat = CreateOrUpdateMaterial("WallMat", new Color(0.78f, 0.84f, 0.90f), 0.15f, 0.45f, false, Color.black);
        Material cornerMat = CreateOrUpdateMaterial("CornerMat", new Color(0.25f, 0.65f, 0.95f), 0.3f, 0.7f, true, new Color(0.05f, 0.20f, 0.35f));
        Material playerMat = CreateOrUpdateMaterial("PlayerMat", new Color(0.0f, 0.72f, 1.0f), 0.35f, 0.85f, false, Color.black);
        Material pickUpMat = CreateOrUpdateMaterial("PickUpMat", new Color(1.0f, 0.84f, 0.0f), 0.3f, 0.7f, true, new Color(0.45f, 0.35f, 0.0f));
        Material boostPadMat = CreateOrUpdateMaterial("BoostPadMat", new Color(0.0f, 0.90f, 0.46f), 0.1f, 0.6f, true, new Color(0.0f, 0.45f, 0.22f));
        Material hazardMat = CreateOrUpdateMaterial("HazardMat", new Color(1.0f, 0.12f, 0.24f), 0.2f, 0.6f, true, new Color(0.5f, 0.04f, 0.08f));

        // Create fresh scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Directional Light
        GameObject lightGo = new GameObject("Directional Light");
        Light dirLight = lightGo.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.intensity = 1.25f;
        dirLight.shadows = LightShadows.Soft;
        lightGo.transform.position = new Vector3(0f, 12f, 0f);
        lightGo.transform.rotation = Quaternion.Euler(52f, -32f, 0f);

        // Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.tag = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<MeshRenderer>().sharedMaterial = groundMat;

        // Outer Walls + Corner Pillars + Inner Guide Walls
        GameObject wallsParent = new GameObject("Walls");
        CreateWall("West Wall", new Vector3(-10.35f, 0.7f, 0f), new Vector3(0.7f, 1.4f, 21.4f), wallMat, wallsParent.transform);
        CreateWall("East Wall", new Vector3(10.35f, 0.7f, 0f), new Vector3(0.7f, 1.4f, 21.4f), wallMat, wallsParent.transform);
        CreateWall("North Wall", new Vector3(0f, 0.7f, 10.35f), new Vector3(20.0f, 1.4f, 0.7f), wallMat, wallsParent.transform);
        CreateWall("South Wall", new Vector3(0f, 0.7f, -10.35f), new Vector3(20.0f, 1.4f, 0.7f), wallMat, wallsParent.transform);

        // Corner Pillars for clearer arena framing
        CreateWall("Corner Pillar NW", new Vector3(-10.35f, 0.9f, 10.35f), new Vector3(1.1f, 1.8f, 1.1f), cornerMat, wallsParent.transform);
        CreateWall("Corner Pillar NE", new Vector3(10.35f, 0.9f, 10.35f), new Vector3(1.1f, 1.8f, 1.1f), cornerMat, wallsParent.transform);
        CreateWall("Corner Pillar SW", new Vector3(-10.35f, 0.9f, -10.35f), new Vector3(1.1f, 1.8f, 1.1f), cornerMat, wallsParent.transform);
        CreateWall("Corner Pillar SE", new Vector3(10.35f, 0.9f, -10.35f), new Vector3(1.1f, 1.8f, 1.1f), cornerMat, wallsParent.transform);

        // Inner Symmetric Barrier Walls
        CreateWall("Inner Wall Left", new Vector3(-5.2f, 0.6f, 0f), new Vector3(0.6f, 1.2f, 4.4f), wallMat, wallsParent.transform);
        CreateWall("Inner Wall Right", new Vector3(5.2f, 0.6f, 0f), new Vector3(0.6f, 1.2f, 4.4f), wallMat, wallsParent.transform);

        // Player
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<MeshRenderer>().sharedMaterial = playerMat;

        Rigidbody playerRb = player.AddComponent<Rigidbody>();
        playerRb.mass = 1f;
        playerRb.linearDamping = 0.2f;
        playerRb.angularDamping = 0.05f;

        PlayerController playerController = player.AddComponent<PlayerController>();

        // Main Camera (positioned to clearly frame all 4 walls and layout)
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera mainCam = camGo.AddComponent<Camera>();
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = new Color(0.08f, 0.11f, 0.14f, 1f);
        mainCam.nearClipPlane = 0.3f;
        mainCam.farClipPlane = 100f;
        mainCam.fieldOfView = 55f;
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 13.0f, -13.0f);
        camGo.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        CameraController camController = camGo.AddComponent<CameraController>();
        camController.player = player;

        // Prefabs
        GameObject pickUpPrefab = CreatePickUpPrefab(pickUpMat);
        GameObject boostPadPrefab = CreateBoostPadPrefab(boostPadMat);
        GameObject hazardPrefab = CreateHazardPrefab(hazardMat);

        // 12 PickUps in a balanced, symmetrical arena layout
        GameObject pickUpsParent = new GameObject("PickUps");
        Vector3[] pickUpPositions =
        {
            // 4 Outer Corners
            new Vector3(-7.6f, 0.5f,  7.6f),
            new Vector3( 7.6f, 0.5f,  7.6f),
            new Vector3(-7.6f, 0.5f, -7.6f),
            new Vector3( 7.6f, 0.5f, -7.6f),
            // 4 Side-Lane PickUps
            new Vector3(-7.6f, 0.5f,  3.8f),
            new Vector3( 7.6f, 0.5f,  3.8f),
            new Vector3(-7.6f, 0.5f, -3.8f),
            new Vector3( 7.6f, 0.5f, -3.8f),
            // 4 Inner Quadrant PickUps
            new Vector3(-2.6f, 0.5f,  2.1f),
            new Vector3( 2.6f, 0.5f,  2.1f),
            new Vector3(-2.6f, 0.5f, -2.1f),
            new Vector3( 2.6f, 0.5f, -2.1f)
        };
        for (int i = 0; i < pickUpPositions.Length; i++)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(pickUpPrefab);
            instance.name = $"PickUp ({i + 1})";
            instance.transform.SetParent(pickUpsParent.transform);
            instance.transform.position = pickUpPositions[i];
        }

        // 4 Speed Boost Pads along the cardinal lanes (Custom Modification)
        GameObject boostPadsParent = new GameObject("BoostPads");
        Vector3[] boostPositions =
        {
            new Vector3(-7.6f, 0.03f,  0.0f),
            new Vector3( 7.6f, 0.03f,  0.0f),
            new Vector3( 0.0f, 0.03f,  6.8f),
            new Vector3( 0.0f, 0.03f, -6.8f)
        };
        for (int i = 0; i < boostPositions.Length; i++)
        {
            GameObject pad = (GameObject)PrefabUtility.InstantiatePrefab(boostPadPrefab);
            pad.name = $"BoostPad ({i + 1})";
            pad.transform.SetParent(boostPadsParent.transform);
            pad.transform.position = boostPositions[i];
        }

        // 2 Moving Hazards patrolling horizontal lanes (Custom Modification)
        GameObject hazardsParent = new GameObject("Hazards");
        GameObject hazard1 = (GameObject)PrefabUtility.InstantiatePrefab(hazardPrefab);
        hazard1.name = "Hazard (1)";
        hazard1.transform.SetParent(hazardsParent.transform);
        hazard1.transform.position = new Vector3(0f, 0.5f, 4.2f);
        HazardMover hm1 = hazard1.GetComponent<HazardMover>();
        hm1.moveAxis = Vector3.right;
        hm1.distance = 4.5f;
        hm1.speed = 2.0f;
        hm1.phaseOffset = 0f;

        GameObject hazard2 = (GameObject)PrefabUtility.InstantiatePrefab(hazardPrefab);
        hazard2.name = "Hazard (2)";
        hazard2.transform.SetParent(hazardsParent.transform);
        hazard2.transform.position = new Vector3(0f, 0.5f, -4.2f);
        HazardMover hm2 = hazard2.GetComponent<HazardMover>();
        hm2.moveAxis = Vector3.right;
        hm2.distance = 4.5f;
        hm2.speed = 2.0f;
        hm2.phaseOffset = 1.57f;

        // UI Canvas + EventSystem
        BuildUI(mainCam, playerController);

        // Save Scene
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Roll-a-Ball scene built successfully at " + ScenePath);
    }

    [MenuItem("Tools/Roll-a-Ball/Capture Screenshots")]
    public static void BuildAndCaptureScreenshots()
    {
        BuildScene();

        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots"));
        Directory.CreateDirectory(outDir);

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("Main Camera not found for screenshot capture.");
            return;
        }

        // Screenshot 1: Initial gameplay setup
        CaptureCameraToPng(cam, Path.Combine(outDir, "screenshot_1_gameplay.png"), 1280, 720);

        // Screenshot 2: Simulated mid-game / win state preview
        PlayerController pc = Object.FindFirstObjectByType<PlayerController>();
        if (pc != null)
        {
            // Hide 5 pickups and move player to show active progress + win banner preview
            GameObject[] pickups = GameObject.FindGameObjectsWithTag("PickUp");
            for (int i = 0; i < pickups.Length && i < 12; i++)
            {
                pickups[i].SetActive(false);
            }

            pc.transform.position = new Vector3(4.5f, 0.5f, 2.2f);
            CameraController cc = cam.GetComponent<CameraController>();
            if (cc != null)
            {
                cam.transform.position = pc.transform.position + new Vector3(0f, 13.0f, -13.0f);
            }

            if (pc.countText != null) pc.countText.text = "Count: 12 / 12";
            if (pc.timerText != null) pc.timerText.text = "Time: 18.4s";
            if (pc.winTextObject != null)
            {
                pc.winTextObject.text = "You Win!\nTime: 18.4s";
                pc.winTextObject.color = new Color(0.2f, 1f, 0.45f, 1f);
                pc.winTextObject.gameObject.SetActive(true);
            }
            if (pc.restartButtonObject != null)
            {
                pc.restartButtonObject.SetActive(true);
            }
        }

        CaptureCameraToPng(cam, Path.Combine(outDir, "screenshot_2_win.png"), 1280, 720);

        // Reload clean saved scene so scene file stays untouched
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Debug.Log("Screenshots saved to " + outDir);
    }

    private static void CaptureCameraToPng(Camera cam, string filePath, int width, int height)
    {
        RenderTexture rt = new RenderTexture(width, height, 24);
        RenderTexture prevActive = RenderTexture.active;
        RenderTexture prevTarget = cam.targetTexture;

        cam.targetTexture = rt;
        cam.Render();
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();

        cam.targetTexture = prevTarget;
        RenderTexture.active = prevActive;
        Object.DestroyImmediate(rt);

        File.WriteAllBytes(filePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void EnsureDirectories()
    {
        if (!AssetDatabase.IsValidFolder(MaterialsDir))
            AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(PrefabsDir))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
    }

    private static void EnsureTags(string[] tags)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        foreach (string tag in tags)
        {
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            }
        }
        tagManager.ApplyModifiedProperties();
    }

    private static Material CreateOrUpdateMaterial(string name, Color color, float metallic, float smoothness, bool emission, Color emissionColor)
    {
        string path = $"{MaterialsDir}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        mat.SetColor("_BaseColor", color);
        mat.SetColor("_Color", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);

        if (emission)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor);
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale, Material mat, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    private static GameObject CreatePickUpPrefab(Material mat)
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        temp.name = "PickUp";
        temp.tag = "PickUp";
        temp.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        temp.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
        temp.GetComponent<MeshRenderer>().sharedMaterial = mat;

        BoxCollider col = temp.GetComponent<BoxCollider>();
        col.isTrigger = true;

        Rigidbody rb = temp.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        temp.AddComponent<Rotator>();

        string prefabPath = $"{PrefabsDir}/PickUp.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static GameObject CreateBoostPadPrefab(Material mat)
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        temp.name = "BoostPad";
        temp.tag = "BoostPad";
        temp.transform.localScale = new Vector3(1.6f, 0.04f, 1.6f);
        temp.GetComponent<MeshRenderer>().sharedMaterial = mat;

        CapsuleCollider oldCol = temp.GetComponent<CapsuleCollider>();
        if (oldCol != null) Object.DestroyImmediate(oldCol);

        BoxCollider box = temp.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(1f, 6f, 1f);

        string prefabPath = $"{PrefabsDir}/BoostPad.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static GameObject CreateHazardPrefab(Material mat)
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        temp.name = "Hazard";
        temp.tag = "Hazard";
        temp.transform.localScale = new Vector3(1.2f, 1.0f, 1.2f);
        temp.GetComponent<MeshRenderer>().sharedMaterial = mat;

        temp.AddComponent<HazardMover>();

        string prefabPath = $"{PrefabsDir}/Hazard.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static void BuildUI(Camera mainCam, PlayerController playerController)
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = mainCam;
        canvas.planeDistance = 1f;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasGo.AddComponent<GraphicRaycaster>();

        // Count Text (Top-Left)
        Text countText = CreateUIText("CountText", canvasGo.transform, defaultFont, "Count: 0 / 12", 42, FontStyle.Bold, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(450f, 70f), Color.white);

        // Timer Text (Top-Right)
        Text timerText = CreateUIText("TimerText", canvasGo.transform, defaultFont, "Time: 0.0s", 42, FontStyle.Bold, TextAnchor.UpperRight,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(450f, 70f), Color.white);

        // Controls Hint (Bottom-Left)
        CreateUIText("ControlsText", canvasGo.transform, defaultFont, "WASD / Arrows: Move  |  Space: Jump  |  Green: Boost  |  Red: Avoid  |  R: Restart",
            26, FontStyle.Normal, TextAnchor.LowerLeft,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 30f), new Vector2(1200f, 50f), new Color(0.85f, 0.90f, 0.95f, 1f));

        // Win / Game Over Text (Center)
        Text winText = CreateUIText("WinText", canvasGo.transform, defaultFont, "You Win!", 72, FontStyle.Bold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), new Vector2(800f, 200f), new Color(0.2f, 1f, 0.45f, 1f));
        winText.gameObject.SetActive(false);

        // Restart Button (Below Center)
        GameObject btnGo = new GameObject("RestartButton");
        btnGo.transform.SetParent(canvasGo.transform, false);
        RectTransform btnRect = btnGo.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(0f, -90f);
        btnRect.sizeDelta = new Vector2(260f, 70f);

        Image btnImg = btnGo.AddComponent<Image>();
        btnImg.color = new Color(0.0f, 0.55f, 0.95f, 1f);
        Button btn = btnGo.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, playerController.RestartGame);

        Text btnText = CreateUIText("Text", btnGo.transform, defaultFont, "Restart (R)", 32, FontStyle.Bold, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.white);
        RectTransform btnTextRect = btnText.GetComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.offsetMin = Vector2.zero;
        btnTextRect.offsetMax = Vector2.zero;

        btnGo.SetActive(false);

        // Wire references to PlayerController
        playerController.countText = countText;
        playerController.timerText = timerText;
        playerController.winTextObject = winText;
        playerController.restartButtonObject = btnGo;

        // EventSystem
        GameObject eventSystemGo = new GameObject("EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        eventSystemGo.AddComponent<InputSystemUIInputModule>();
    }

    private static Text CreateUIText(string name, Transform parent, Font font, string content, int fontSize, FontStyle style, TextAnchor alignment,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMin;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Text text = go.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = color;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        return text;
    }
}
