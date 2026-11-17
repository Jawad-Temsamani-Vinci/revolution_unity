using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelNodeTestGenerator
{
    private const string RootPath = "Assets/LevelNodes";
    private const string ArtPath = RootPath + "/Art";
    private const string PrefabsPath = RootPath + "/Prefabs";
    private const string ScenesPath = RootPath + "/Scenes";
    private const string CircleSpritePath = ArtPath + "/LevelNodeCircle.png";
    private const string PlayerSpritePath = ArtPath + "/NodeTestPlayerSquare.png";
    private const string PrefabPath = PrefabsPath + "/LevelNode.prefab";
    private const string ScenePath = ScenesPath + "/NodeTest.unity";

    [MenuItem("Revolution/Générer LevelNode + NodeTest")]
    private static void GenerateLevelNodeAndTestScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        if (HasGeneratedAssets() &&
            !EditorUtility.DisplayDialog(
                "Remplacer les assets LevelNode ?",
                "Les sprites, le prefab et la scène générés dans Assets/LevelNodes seront remplacés.",
                "Remplacer",
                "Annuler"))
        {
            return;
        }

        EnsureFolder(RootPath, "Art");
        EnsureFolder(RootPath, "Prefabs");
        EnsureFolder(RootPath, "Scenes");

        CreateSpriteAsset(CircleSpritePath, 128, 64f, true);
        CreateSpriteAsset(PlayerSpritePath, 32, 32f, false);

        Sprite circleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(CircleSpritePath);
        Sprite playerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
        if (circleSprite == null || playerSprite == null)
        {
            Debug.LogError("Could not import the generated LevelNode sprites.");
            return;
        }

        GameObject prefab = CreateNodePrefab(circleSprite);
        if (prefab == null)
        {
            return;
        }

        if (!CreateTestScene(prefab, playerSprite))
        {
            return;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog(
            "LevelNode généré",
            "Le prefab et la scène NodeTest ont été créés dans Assets/LevelNodes. Ouvrez la scène NodeTest depuis la fenêtre Project pour la tester.",
            "OK");
    }

    private static bool HasGeneratedAssets()
    {
        return AssetExists(CircleSpritePath) ||
            AssetExists(PlayerSpritePath) ||
            AssetExists(PrefabPath) ||
            AssetExists(ScenePath);
    }

    private static bool AssetExists(string assetPath)
    {
        string absolutePath = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
        return File.Exists(absolutePath);
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string folderPath = parent + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static void CreateSpriteAsset(string assetPath, int size, float pixelsPerUnit, bool circular)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = Path.GetFileNameWithoutExtension(assetPath),
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f - 1f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inside = !circular ||
                    (x - center) * (x - center) + (y - center) * (y - center) <= radius * radius;
                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        string absolutePath = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
        File.WriteAllBytes(absolutePath, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"Could not configure the generated sprite at '{assetPath}'.");
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static GameObject CreateNodePrefab(Sprite circleSprite)
    {
        var nodeObject = new GameObject("LevelNode");
        try
        {
            CircleCollider2D circleCollider = nodeObject.AddComponent<CircleCollider2D>();
            circleCollider.radius = 1f;
            circleCollider.isTrigger = true;

            SpriteRenderer spriteRenderer = nodeObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = circleSprite;

            GameObject numberObject = CreateTextChild(
                nodeObject.transform, "LevelNumber", "1", new Vector3(0f, 0f, 0.1f), Color.black, 2);
            GameObject promptObject = CreateTextChild(
                nodeObject.transform, "Prompt", "Enter", new Vector3(0f, 1.35f, 0.1f), Color.white, 3);
            promptObject.SetActive(false);

            LevelNode levelNode = nodeObject.AddComponent<LevelNode>();
            TextMesh numberText = numberObject.GetComponent<TextMesh>();
            TextMesh promptText = promptObject.GetComponent<TextMesh>();
            if (!AssignNodeData(levelNode, 1, spriteRenderer, promptText, numberText))
            {
                Debug.LogError("Could not assign the SpriteRenderer and TextMesh references on the LevelNode prefab.");
                return null;
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(nodeObject, PrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"Could not save the LevelNode prefab at '{PrefabPath}'.");
            }

            return prefab;
        }
        finally
        {
            Object.DestroyImmediate(nodeObject);
        }
    }

    private static GameObject CreateTextChild(
        Transform parent, string objectName, string initialText, Vector3 localPosition, Color color, int sortingOrder)
    {
        var textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;

        TextMesh textMesh = textObject.AddComponent<TextMesh>();
        textMesh.text = initialText;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.fontSize = 48;
        textMesh.characterSize = 0.1f;
        textMesh.color = color;
        textObject.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
        return textObject;
    }

    private static bool AssignNodeData(
        LevelNode node, int levelNumber, SpriteRenderer spriteRenderer, TextMesh promptText, TextMesh numberText)
    {
        var serializedNode = new SerializedObject(node);
        SerializedProperty numberProperty = serializedNode.FindProperty("levelNumber");
        SerializedProperty spriteProperty = serializedNode.FindProperty("spriteRenderer");
        SerializedProperty promptProperty = serializedNode.FindProperty("promptText");
        SerializedProperty labelProperty = serializedNode.FindProperty("levelNumberText");
        if (numberProperty == null || spriteProperty == null || promptProperty == null || labelProperty == null)
        {
            return false;
        }

        numberProperty.intValue = levelNumber;
        spriteProperty.objectReferenceValue = spriteRenderer;
        promptProperty.objectReferenceValue = promptText;
        labelProperty.objectReferenceValue = numberText;
        serializedNode.ApplyModifiedPropertiesWithoutUndo();
        numberText.text = levelNumber.ToString();

        return spriteProperty.objectReferenceValue == spriteRenderer &&
            promptProperty.objectReferenceValue == promptText &&
            labelProperty.objectReferenceValue == numberText;
    }

    private static bool CreateTestScene(GameObject prefab, Sprite playerSprite)
    {
        Scene testScene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var levelNodes = new LevelNode[GameProgress.LevelCount];
        for (int index = 0; index < levelNodes.Length; index++)
        {
            int levelNumber = index + 1;
            GameObject nodeObject = PrefabUtility.InstantiatePrefab(prefab, testScene) as GameObject;
            if (nodeObject == null)
            {
                Debug.LogError($"Could not create the level {levelNumber} prefab instance.");
                return false;
            }

            nodeObject.name = $"LevelNode_{levelNumber}";
            nodeObject.transform.position = new Vector3((levelNumber - 2) * 4f, 0f, 0f);
            LevelNode node = nodeObject.GetComponent<LevelNode>();
            SpriteRenderer spriteRenderer = nodeObject.GetComponent<SpriteRenderer>();
            TextMesh numberText = nodeObject.transform.Find("LevelNumber").GetComponent<TextMesh>();
            TextMesh promptText = nodeObject.transform.Find("Prompt").GetComponent<TextMesh>();
            if (!AssignNodeData(node, levelNumber, spriteRenderer, promptText, numberText))
            {
                Debug.LogError($"Could not assign serialized references on level {levelNumber}.");
                return false;
            }

            levelNodes[index] = node;
        }

        CreatePlayer(levelNodes, playerSprite);
        CreateCamera();

        if (!EditorSceneManager.SaveScene(testScene, ScenePath))
        {
            Debug.LogError($"Could not save the test scene at '{ScenePath}'.");
            return false;
        }

        return true;
    }

    private static void CreatePlayer(LevelNode[] levelNodes, Sprite playerSprite)
    {
        var player = new GameObject("Test Player");
        player.tag = "Player";
        player.transform.position = new Vector3(-4f, -2f, 0f);

        SpriteRenderer spriteRenderer = player.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = playerSprite;
        spriteRenderer.color = new Color(0.2f, 0.75f, 1f);
        spriteRenderer.sortingOrder = 1;

        var rigidbody = player.AddComponent<Rigidbody2D>();
        rigidbody.bodyType = RigidbodyType2D.Dynamic;
        rigidbody.gravityScale = 0f;
        rigidbody.freezeRotation = true;

        BoxCollider2D boxCollider = player.AddComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(0.6f, 0.6f);
        player.AddComponent<NodeTestPlayer>();

        ProgressDebug progressDebug = player.AddComponent<ProgressDebug>();
        var serializedProgress = new SerializedObject(progressDebug);
        SerializedProperty nodesProperty = serializedProgress.FindProperty("levelNodes");
        nodesProperty.arraySize = levelNodes.Length;
        for (int i = 0; i < levelNodes.Length; i++)
        {
            nodesProperty.GetArrayElementAtIndex(i).objectReferenceValue = levelNodes[i];
        }

        serializedProgress.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateCamera()
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.backgroundColor = new Color(0.12f, 0.15f, 0.2f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
    }

}
