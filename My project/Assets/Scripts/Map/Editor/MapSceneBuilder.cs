using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Génère la scène "Map" (carte du monde vue du dessus, version provisoire en formes simples).
/// Menu Unity : Revolution > Générer la scène Map.
/// Attention : régénérer ÉCRASE Assets/Scenes/Map.unity.
/// </summary>
public static class MapSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Map.unity";
    const string ArtFolder = "Assets/Art/Map";
    const string PrefabFolder = "Assets/Prefabs/Map";
    const string LevelNodePrefabPath = "Assets/LevelNodes/Prefabs/LevelNode.prefab"; // fait par le collègue

    // Limites de la zone jouable (l'île)
    static readonly Vector2 IslandMin = new Vector2(-19f, -11f);
    static readonly Vector2 IslandMax = new Vector2(19f, 11f);

    // Chemin : départ -> niveau 1 -> niveau 2 -> niveau 3
    static readonly Vector2 StartPos = new Vector2(-15f, -7f);
    static readonly Vector2[] LevelSpots = { new Vector2(-10f, -2f), new Vector2(0f, 4f), new Vector2(11f, -1f) };

    static readonly Vector2[] Trees =
    {
        new Vector2(-17, 3), new Vector2(-16, 6), new Vector2(-13, 8), new Vector2(-6, 8), new Vector2(-3, -4),
        new Vector2(4, -6), new Vector2(7, 7), new Vector2(9, 9), new Vector2(15, -7), new Vector2(17, -4),
        new Vector2(17, 8), new Vector2(-18, -9), new Vector2(5, -9), new Vector2(-1, -9), new Vector2(14, 5),
    };
    static readonly Vector2[] Rocks = { new Vector2(-8, -8), new Vector2(10, -8), new Vector2(-14, 0), new Vector2(3, 9) };
    static readonly (Vector2 pos, float size)[] Ponds = { (new Vector2(-5, -7), 4f), (new Vector2(13, 8), 3.5f) };

    static readonly Color WaterColor = new Color(0.25f, 0.55f, 0.85f);
    static readonly Color SandColor = new Color(0.93f, 0.85f, 0.6f);
    static readonly Color GrassColor = new Color(0.45f, 0.75f, 0.35f);
    static readonly Color PathColor = new Color(0.85f, 0.72f, 0.5f);
    static readonly Color TreeColor = new Color(0.15f, 0.45f, 0.2f);
    static readonly Color RockColor = new Color(0.55f, 0.55f, 0.6f);
    static readonly Color SpotColor = new Color(1f, 1f, 1f, 0.45f);
    static readonly Color PlayerColor = new Color(0.95f, 0.3f, 0.3f);

    [MenuItem("Revolution/Générer la scène Map")]
    public static void Build()
    {
        if (!Application.isBatchMode)
        {
            string msg = File.Exists(ScenePath)
                ? "La scène Map existe déjà et va être ÉCRASÉE. Continuer ?"
                : "Créer la scène Assets/Scenes/Map.unity ?";
            if (!EditorUtility.DisplayDialog("Générer la Map", msg, "Générer", "Annuler")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        }

        Sprite square = GetSprite("Square", false);
        Sprite circle = GetSprite("Circle", true);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // --- Map (tout le décor + les boules de niveaux) -> deviendra Map.prefab ---
        Transform mapRoot = new GameObject("Map").transform;
        Transform decor = new GameObject("Decor").transform;
        decor.SetParent(mapRoot);
        Vector2 islandCenter = (IslandMin + IslandMax) / 2f;
        Vector2 islandSize = IslandMax - IslandMin;

        Sprite(decor, "Water", square, WaterColor, islandCenter, islandSize + new Vector2(30f, 20f), -30);
        Sprite(decor, "Beach", square, SandColor, islandCenter, islandSize + new Vector2(1.5f, 1.5f), -25);
        Sprite(decor, "Grass", square, GrassColor, islandCenter, islandSize, -20);

        // Chemin entre les points
        Transform path = new GameObject("Path").transform;
        path.SetParent(decor);
        Vector2 prev = StartPos;
        Sprite(path, "PathJoint", circle, PathColor, prev, Vector2.one * 1.6f, -15);
        foreach (Vector2 spot in LevelSpots)
        {
            Vector2 delta = spot - prev;
            GameObject seg = Sprite(path, "PathSegment", square, PathColor, (prev + spot) / 2f,
                new Vector2(delta.magnitude, 1.6f), -15);
            seg.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            Sprite(path, "PathJoint", circle, PathColor, spot, Vector2.one * 1.6f, -15);
            prev = spot;
        }

        // Obstacles (le joueur ne peut pas les traverser)
        Transform obstacles = new GameObject("Obstacles").transform;
        obstacles.SetParent(decor);
        foreach (Vector2 p in Trees)
        {
            GameObject tree = Sprite(obstacles, "Tree", circle, TreeColor, p, Vector2.one * 1.8f, 0);
            tree.AddComponent<CircleCollider2D>().radius = 0.35f; // petit collider = on peut frôler les arbres
        }
        foreach (Vector2 p in Rocks)
        {
            GameObject rock = Sprite(obstacles, "Rock", circle, RockColor, p, new Vector2(1.4f, 1f), 0);
            rock.AddComponent<CircleCollider2D>().radius = 0.45f;
        }
        foreach (var pond in Ponds)
        {
            GameObject water = Sprite(obstacles, "Pond", circle, WaterColor, pond.pos, Vector2.one * pond.size, -18);
            water.AddComponent<CircleCollider2D>().radius = 0.45f;
        }

        // Murs invisibles au bord de l'île
        Transform walls = new GameObject("Walls").transform;
        walls.SetParent(decor);
        Wall(walls, "WallLeft", new Vector2(IslandMin.x - 0.5f, islandCenter.y), new Vector2(1f, islandSize.y + 2f));
        Wall(walls, "WallRight", new Vector2(IslandMax.x + 0.5f, islandCenter.y), new Vector2(1f, islandSize.y + 2f));
        Wall(walls, "WallBottom", new Vector2(islandCenter.x, IslandMin.y - 0.5f), new Vector2(islandSize.x + 2f, 1f));
        Wall(walls, "WallTop", new Vector2(islandCenter.x, IslandMax.y + 0.5f), new Vector2(islandSize.x + 2f, 1f));

        // --- Boules de niveaux (prefab LevelNode du collègue) ---
        Transform nodes = new GameObject("LevelNodes").transform;
        nodes.SetParent(mapRoot);
        var levelNodePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LevelNodePrefabPath);
        for (int i = 0; i < LevelSpots.Length; i++)
        {
            int level = i + 1;
            if (levelNodePrefab != null)
            {
                var node = (GameObject)PrefabUtility.InstantiatePrefab(levelNodePrefab, nodes);
                node.name = "LevelNode_" + level;
                node.transform.position = LevelSpots[i];
                var nodeComp = node.GetComponent<LevelNode>();
                var nodeSO = new SerializedObject(nodeComp);
                nodeSO.FindProperty("levelNumber").intValue = level;
                nodeSO.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                // Secours si le prefab n'existe pas : simple cercle numéroté
                Debug.LogWarning("[MapSceneBuilder] Prefab LevelNode introuvable : " + LevelNodePrefabPath);
                GameObject spot = Sprite(nodes, $"LevelSpot_{level}", circle, SpotColor, LevelSpots[i], Vector2.one * 2.2f, -10);
                Label(spot.transform, level.ToString());
            }
        }

        GameObject start = Sprite(decor, "Start", square, new Color(0.55f, 0.35f, 0.2f), StartPos, new Vector2(1.6f, 1.2f), -12);
        start.name = "Start (maison)";

        // --- Joueur ---
        GameObject player = Sprite(null, "MapPlayer", square, PlayerColor, StartPos + new Vector2(1.5f, 0f), new Vector2(0.8f, 0.8f), 10);
        player.tag = "Player";
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        player.AddComponent<BoxCollider2D>();
        player.AddComponent<MapPlayer>();

        // --- Prefabs : la map et le joueur deviennent réutilisables ---
        EnsureFolder(PrefabFolder);
        PrefabUtility.SaveAsPrefabAssetAndConnect(mapRoot.gameObject, $"{PrefabFolder}/Map.prefab", InteractionMode.AutomatedAction);
        PrefabUtility.SaveAsPrefabAssetAndConnect(player, $"{PrefabFolder}/MapPlayer.prefab", InteractionMode.AutomatedAction);

        // --- Caméra ---
        var camGO = new GameObject("Main Camera") { tag = "MainCamera" };
        camGO.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = WaterColor;
        camGO.AddComponent<AudioListener>();
        var follow = camGO.AddComponent<MapCamera>();
        var so = new SerializedObject(follow);
        so.FindProperty("target").objectReferenceValue = player.transform;
        so.FindProperty("minBounds").vector2Value = IslandMin - Vector2.one;
        so.FindProperty("maxBounds").vector2Value = IslandMax + Vector2.one;
        so.ApplyModifiedPropertiesWithoutUndo();

        // --- Aide à l'écran ---
        HelpText("ZQSD / flèches : se déplacer");

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[MapSceneBuilder] Scène générée : " + ScenePath);
    }

    // ---------- Helpers ----------

    static GameObject Sprite(Transform parent, string name, Sprite sprite, Color color, Vector2 pos, Vector2 size, int order)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static void Wall(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.AddComponent<BoxCollider2D>().size = size;
    }

    static void Label(Transform parent, string text)
    {
        var go = new GameObject("Number");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        var tm = go.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        tm.text = text;
        tm.fontSize = 64;
        tm.characterSize = 0.06f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = new Color(0.2f, 0.2f, 0.2f);
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = font.material;
        mr.sortingOrder = -9;
    }

    static void HelpText(string content)
    {
        var canvasGO = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var go = new GameObject("HelpText", typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(canvasGO.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(30f, 20f);
        rt.sizeDelta = new Vector2(900f, 60f);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = 36;
        text.alignment = TextAnchor.LowerLeft;
        text.color = Color.white;
    }

    /// <summary>Crée (une seule fois) un sprite blanc carré ou rond dans Assets/Art/Map.</summary>
    static Sprite GetSprite(string name, bool round)
    {
        string path = $"{ArtFolder}/{name}.png";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        Directory.CreateDirectory(ArtFolder);
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            byte a = 255;
            if (round)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                a = (byte)(Mathf.Clamp01(r - d) * 255f); // bord lissé
            }
            pixels[y * size + x] = new Color32(255, 255, 255, a);
        }
        tex.SetPixels32(pixels);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = size; // 1 sprite = 1 unité
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
