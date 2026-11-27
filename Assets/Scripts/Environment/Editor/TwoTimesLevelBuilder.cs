using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Builds the "same place, two times" level inside SampleScene from the text map below.
// Menu: Tools > Two Times Level > Rebuild Level
//
// Map key (one character = one 1x1 tile, top row is the highest row):
//   #  solid in BOTH times (normal ground)
//   B  solid in BOTH times (rubble that survived)
//   A  solid only in the PAST (bridge, old wall, stairs)
//   P  solid only in the PRESENT (new platforms)
//   .  empty
public static class TwoTimesLevelBuilder
{
    static readonly string[] Map =
    {
        "#......................................................................#",
        "#......................................................................#",
        "#......................................................................#",
        "#......................................................................#",
        "#.......................AA.............................................#",
        "#.......................AA.............................................#",
        "#.......................AA........#####.PPPPP.PPPPP....................#",
        "#.......................AA.......A.....................................#",
        "#.......................BB......AB.....................................#",
        "############AAAAAA##################................####################",
        "############......##################................####################",
        "############......##################................####################",
    };

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string Grass = "Assets/BigManJD/Platformer Tileset - Pixelart Grasslands/";

    [MenuItem("Tools/Two Times Level/Rebuild Level")]
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var old = GameObject.Find("TwoTimesLevel");
        if (old != null) Object.DestroyImmediate(old);

        // Zack's opening room (the "Grid" tilemaps) stays exactly as it is.
        // The two-times level is placed to the right of it, and a doorway in the room leads there.
        GameObject room = null;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Grid") room = root;
        Bounds roomBounds = new Bounds(Vector3.zero, Vector3.zero);
        if (room != null)
        {
            bool first = true;
            foreach (var r in room.GetComponentsInChildren<Renderer>())
            {
                if (first) { roomBounds = r.bounds; first = false; } else roomBounds.Encapsulate(r.bounds);
            }
        }
        Vector3 levelOrigin = room != null ? new Vector3(Mathf.Ceil(roomBounds.max.x) + 4f, -3f, 0f) : Vector3.zero;

        var level = new GameObject("TwoTimesLevel");
        var present = Child(level, "Present");
        var past = Child(level, "Past");

        // Present: Zack's stone tiles (32 px). Grid scaled so one tile = 1 world unit.
        var presentTiles = MakeTilemap(present, "PresentTiles", 0.32f, 3.125f);
        // Past: grassland tiles (8 px at 8 pixels per unit = 1 world unit already).
        var pastTiles = MakeTilemap(past, "PastTiles", 1f, 1f);

        var stoneTop = Load<TileBase>("Assets/level_tileset_1.asset");
        var stoneFill = stoneTop; // tile 9 is a dark back-wall tile, so the brick is used all the way down
        var grassTop = Find<TileBase>("GrassTiles_7");
        var grassFill = Find<TileBase>("GrassTiles_23");

        int height = Map.Length;
        for (int row = 0; row < height; row++)
        {
            int y = height - 1 - row;
            for (int x = 0; x < Map[row].Length; x++)
            {
                char c = Map[row][x];
                bool inPresent = c == '#' || c == 'B' || c == 'P';
                bool inPast = c == '#' || c == 'B' || c == 'A';
                if (inPresent) presentTiles.SetTile(new Vector3Int(x, y, 0), IsTop(x, y, true) ? stoneTop : stoneFill);
                if (inPast) pastTiles.SetTile(new Vector3Int(x, y, 0), IsTop(x, y, false) ? grassTop : grassFill);
            }
        }

        // Collision: plain boxes built from the same map, one set per time.
        // (The tile sprites' own physics shapes leave small gaps, so boxes are more reliable.)
        BuildColliders(present, c => c == '#' || c == 'B' || c == 'P');
        BuildColliders(past, c => c == '#' || c == 'B' || c == 'A');

        // Props tell the story: a tree in the past is a stump in the present.
        Prop(past, "Prefabs/Tree1.prefab", 6f);
        Prop(present, "Prefabs/TreeStump.prefab", 6f);
        Prop(past, "Prefabs/Bush1.prefab", 21f);
        Prop(present, "Prefabs/Rock2.prefab", 21f);
        Prop(past, "Prefabs/Bush2.prefab", 29f);
        Prop(present, "Prefabs/Rock3.prefab", 28.5f);
        Prop(past, "Prefabs/Tree2.prefab", 57f);
        Prop(present, "Prefabs/TreeStump.prefab", 57f);
        Prop(past, "Prefabs/Rock1.prefab", 62f);
        Prop(present, "Prefabs/Rock1.prefab", 62f);
        Prop(level, "Prefabs/WoodenSign.prefab", 3.5f);
        Prop(level, "Prefabs/WoodenSign.prefab", 68.5f);

        // Background: 5 layers, far ones move more with the camera.
        var background = Child(level, "Background");
        var bgLayers = new SpriteRenderer[5];
        float[] factors = { 0.95f, 0.85f, 0.7f, 0.55f, 0.4f };
        for (int i = 0; i < 5; i++)
        {
            var sprite = Load<Sprite>(Grass + "Background/Background" + (i + 1) + ".png");
            var go = Child(background, "Layer" + (i + 1));
            go.transform.position = new Vector3(30f, 6f, 10f - i);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(140f, sprite.bounds.size.y);
            sr.sortingOrder = -50 + i;
            go.AddComponent<ParallaxLayer>().factor = factors[i];
            bgLayers[i] = sr;
        }

        // Hints, checkpoints and the goal.
        var triggers = Child(level, "Triggers");
        Hint(triggers, 1f, 9f, "Press Q (or Y on a controller) to shift between the PRESENT and the PAST.");
        Hint(triggers, 9f, 12f, "The bridge is gone in the present. Was it always gone?");
        Hint(triggers, 19f, 24f, "A wall blocks the old road. Maybe time has knocked it down.");
        Hint(triggers, 29f, 34f, "The stairs are only in the past. The platforms ahead are only in the present.");
        Checkpoint(triggers, 19.5f);
        Checkpoint(triggers, 30.5f);
        Checkpoint(triggers, 53.5f);
        var goal = Child(triggers, "LevelGoal");
        goal.transform.position = new Vector3(68.5f, 4.5f, 0f);
        var goalBox = goal.AddComponent<BoxCollider2D>();
        goalBox.isTrigger = true;
        goalBox.size = new Vector2(1.5f, 3f);
        goal.AddComponent<LevelGoal>();

        // Managers.
        var manager = Child(level, "LevelManager");
        var shift = manager.AddComponent<TimeShift>();
        shift.presentWorld = present;
        shift.pastWorld = past;
        shift.presentTiles = presentTiles;
        shift.pastTiles = pastTiles;
        shift.backgroundLayers = bgLayers;
        var respawn = manager.AddComponent<LevelRespawn>();
        respawn.fallLimitY = levelOrigin.y - 3f;

        // Where the player arrives in this level.
        var start = Child(level, "Start");
        start.transform.position = new Vector3(2.5f, 3.6f, 0f);

        // Move the whole level next to Zack's room (everything above was built at 0,0).
        level.transform.position = levelOrigin;

        // Player: keep the one already in the scene (Zack's start position); add one only if there is none.
        var existing = Object.FindAnyObjectByType<PlayerMovement>();
        GameObject player;
        if (existing != null) player = existing.gameObject;
        else
        {
            var playerPrefab = Load<GameObject>("Assets/Prefab/Player.prefab");
            player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
            player.transform.position = start.transform.position;
        }
        // PlayerMovement plays jump/footstep sounds through an AudioSource, but the prefab has none,
        // so one is added to this copy of the player only (the prefab itself is not changed).
        if (player.GetComponent<AudioSource>() == null) player.AddComponent<AudioSource>().playOnAwake = false;

        // Doorway at the right end of Zack's room that takes the player into this level.
        if (room != null)
        {
            var door = Child(level, "RoomDoorway");
            door.transform.position = new Vector3(roomBounds.max.x - 1.6f, roomBounds.center.y, 0f);
            var doorBox = door.AddComponent<BoxCollider2D>();
            doorBox.isTrigger = true;
            doorBox.size = new Vector2(0.6f, roomBounds.size.y);
            door.AddComponent<LevelEntrance>().destination = start.transform;
        }

        // Camera follows the player inside the edges of the room and the level.
        var cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 3.5f;
        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = room != null ? Mathf.Min(roomBounds.min.x, levelOrigin.x) : levelOrigin.x;
        follow.maxX = levelOrigin.x + Map[0].Length;
        follow.minY = (room != null ? Mathf.Min(roomBounds.min.y, levelOrigin.y) : levelOrigin.y) - 1f;
        follow.maxY = levelOrigin.y + 13f;

        EditorSceneManager.SaveScene(scene);

        // Menu first, then this level, then the other scenes.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/PastScene.unity", true),
        };
        Debug.Log("[TwoTimes] Level rebuilt and saved.");
    }

    // A tile is a "top" tile when the cell above it is empty in that time.
    static bool IsTop(int x, int y, bool present)
    {
        int row = Map.Length - 1 - (y + 1);
        if (row < 0) return true;
        char above = Map[row][x];
        return present ? !(above == '#' || above == 'B' || above == 'P')
                       : !(above == '#' || above == 'B' || above == 'A');
    }

    static Tilemap MakeTilemap(GameObject parent, string name, float cellSize, float scale)
    {
        var gridObject = Child(parent, name + "Grid");
        gridObject.transform.localScale = new Vector3(scale, scale, 1f);
        gridObject.AddComponent<Grid>().cellSize = new Vector3(cellSize, cellSize, 0f);
        var mapObject = Child(gridObject, name);
        mapObject.layer = LayerMask.NameToLayer("Ground"); // so the player's ground check works
        var map = mapObject.AddComponent<Tilemap>();
        mapObject.AddComponent<TilemapRenderer>();
        return map;
    }

    // Covers every solid cell with as few rectangles as possible:
    // grow each box to the right, then downwards while the whole row below is solid too.
    static void BuildColliders(GameObject eraRoot, System.Func<char, bool> solid)
    {
        int h = Map.Length, w = Map[0].Length;
        var used = new bool[w, h];
        var holder = Child(eraRoot, "Collision");
        holder.layer = LayerMask.NameToLayer("Ground"); // the player's ground check looks for this layer
        for (int row = 0; row < h; row++)
            for (int x = 0; x < w; x++)
            {
                if (used[x, row] || !solid(Map[row][x])) continue;
                int width = 1;
                while (x + width < w && !used[x + width, row] && solid(Map[row][x + width])) width++;
                int rows = 1;
                while (row + rows < h)
                {
                    bool full = true;
                    for (int i = x; i < x + width; i++)
                        if (used[i, row + rows] || !solid(Map[row + rows][i])) { full = false; break; }
                    if (!full) break;
                    rows++;
                }
                for (int i = x; i < x + width; i++)
                    for (int j = row; j < row + rows; j++) used[i, j] = true;
                int bottomY = h - (row + rows);
                var box = holder.AddComponent<BoxCollider2D>();
                box.offset = new Vector2(x + width / 2f, bottomY + rows / 2f);
                box.size = new Vector2(width, rows);
            }
    }

    static void Prop(GameObject parent, string prefabPath, float x)
    {
        var prefab = Load<GameObject>(Grass + prefabPath);
        if (prefab == null) return;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(parent.transform, true);
        go.transform.position = new Vector3(x, 3f, 0f);
        var r = go.GetComponentInChildren<Renderer>();
        if (r != null) go.transform.position += new Vector3(0f, 3f - r.bounds.min.y, 0f); // stand on the ground
        foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -5;
    }

    static void Hint(GameObject parent, float x0, float x1, string text)
    {
        var go = Child(parent, "Hint " + x0);
        go.transform.position = new Vector3((x0 + x1) / 2f, 5f, 0f);
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(x1 - x0, 6f);
        go.AddComponent<HintZone>().text = text;
    }

    static void Checkpoint(GameObject parent, float x)
    {
        var go = Child(parent, "Checkpoint " + x);
        go.transform.position = new Vector3(x, 3.6f, 0f);
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(1f, 6f);
        go.AddComponent<Checkpoint>();
    }

    static GameObject Child(GameObject parent, string name)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent.transform, false);
        return go;
    }

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) Debug.LogWarning("[TwoTimes] missing " + path);
        return asset;
    }

    static T Find<T>(string name) where T : Object
    {
        var guid = AssetDatabase.FindAssets(name + " t:" + typeof(T).Name)
            .FirstOrDefault(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)) == name);
        return guid == null ? null : AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
    }

    // For command-line use: Unity.exe -batchmode -executeMethod TwoTimesLevelBuilder.BuildAndQuit
    public static void BuildAndQuit()
    {
        Build();
        EditorApplication.Exit(0);
    }
}
