#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using HappyIsland.Core;
using HappyIsland.Player;
using HappyIsland.Enemies;
using HappyIsland.World;
using UnityEngine.AI;

namespace HappyIsland.Editor
{
    public class CreatePrefabs : EditorWindow
    {
        [MenuItem("Happy Island/Setup/Create All Prefabs")]
        static void CreateAllPrefabs()
        {
            CreatePlayerPrefab();
            CreateEnemyPrefabs();
            CreateResourcePrefabs();
            CreateStationPrefabs();
            CreateUIPrefabs();
            
            EditorUtility.DisplayDialog("Success", "All prefabs created!", "OK");
        }

        static void CreatePlayerPrefab()
        {
            GameObject player = new GameObject("Player");
            
            // Add components
            player.AddComponent<CharacterController>();
            var networkIdentity = player.AddComponent<Mirror.NetworkIdentity>();
            var networkTransform = player.AddComponent<Mirror.NetworkTransform>();
            networkTransform.syncDirection = Mirror.SyncDirection.ClientToServer;
            
            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerStats>();
            player.AddComponent<Inventory>();
            
            // Add visual (simple capsule for now)
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = new Vector3(0, 1, 0);
            DestroyImmediate(visual.GetComponent<Collider>());
            
            // Save prefab
            string path = "Assets/Prefabs/Players/Player.prefab";
            PrefabUtility.SaveAsPrefabAsset(player, path);
            DestroyImmediate(player);
            
            Debug.Log("Player prefab created!");
        }

        static void CreateEnemyPrefabs()
        {
            // Glow Wolf
            CreateEnemyPrefab("GlowWolf", 50, 10, 4);
            
            // Shadow Crab
            CreateEnemyPrefab("ShadowCrab", 80, 15, 2);
            
            // Fire Spirit
            CreateEnemyPrefab("FireSpirit", 40, 20, 5);
            
            // Island Guardian (Boss)
            CreateEnemyPrefab("IslandGuardian", 500, 30, 3, true);
        }

        static void CreateEnemyPrefab(string name, float health, float damage, float speed, bool isBoss = false)
        {
            GameObject enemy = new GameObject(name);
            
            enemy.AddComponent<Mirror.NetworkIdentity>();
            enemy.AddComponent<Mirror.NetworkTransform>();
            
            var navAgent = enemy.AddComponent<NavMeshAgent>();
            navAgent.speed = speed;
            navAgent.acceleration = 8;
            navAgent.angularSpeed = 120;
            
            var enemyScript = enemy.AddComponent<Enemy>();
            enemyScript.maxHealth = health;
            enemyScript.damage = damage;
            enemyScript.moveSpeed = speed;
            
            // Visual
            GameObject visual = GameObject.CreatePrimitive(isBoss ? PrimitiveType.Cube : PrimitiveType.Sphere);
            visual.transform.SetParent(enemy.transform);
            visual.transform.localPosition = new Vector3(0, 1, 0);
            visual.transform.localScale = isBoss ? new Vector3(3, 3, 3) : Vector3.one;
            DestroyImmediate(visual.GetComponent<Collider>());
            
            // Color
            var renderer = visual.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.sharedMaterial.color = isBoss ? Color.red : Color.magenta;
            
            string path = $"Assets/Prefabs/Enemies/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(enemy, path);
            DestroyImmediate(enemy);
            
            Debug.Log($"{name} prefab created!");
        }

        static void CreateResourcePrefabs()
        {
            // Tree
            CreateResourcePrefab("Tree", "wood", 3, ToolType.Axe, 2);
            
            // Rock
            CreateResourcePrefab("Rock", "stone", 2, ToolType.Pickaxe, 1);
            
            // Tall Grass
            CreateResourcePrefab("TallGrass", "fiber", 1, ToolType.None, 1);
            
            // Ore Vein
            CreateResourcePrefab("OreVein", "metal_ore", 3, ToolType.Pickaxe, 2);
        }

        static void CreateResourcePrefab(string name, string itemID, int yield, ToolType tool, int health)
        {
            GameObject resource = new GameObject(name);
            
            resource.AddComponent<Mirror.NetworkIdentity>();
            
            var gatherable = resource.AddComponent<Gatherable>();
            gatherable.resourceItemID = itemID;
            gatherable.baseYield = yield;
            gatherable.requiredToolType = tool;
            gatherable.maxHealth = health;
            
            // Visual
            GameObject visual = GameObject.CreatePrimitive(
                name == "Tree" ? PrimitiveType.Cylinder :
                name == "Rock" ? PrimitiveType.Sphere :
                PrimitiveType.Cube
            );
            visual.transform.SetParent(resource.transform);
            visual.transform.localPosition = new Vector3(0, 1, 0);
            DestroyImmediate(visual.GetComponent<Collider>());
            
            // Color
            var renderer = visual.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.sharedMaterial.color = name switch
            {
                "Tree" => new Color(0.2f, 0.6f, 0.2f),
                "Rock" => Color.gray,
                "TallGrass" => new Color(0.4f, 0.8f, 0.4f),
                "OreVein" => new Color(0.6f, 0.4f, 0.2f),
                _ => Color.white
            };
            
            string path = $"Assets/Prefabs/Resources/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(resource, path);
            DestroyImmediate(resource);
            
            Debug.Log($"{name} prefab created!");
        }

        static void CreateStationPrefabs()
        {
            CreateStationPrefab("Workbench", CraftingStation.Workbench, false);
            CreateStationPrefab("Smelter", CraftingStation.Smelter, true);
            CreateStationPrefab("Kitchen", CraftingStation.Kitchen, true);
            CreateStationPrefab("BoatStation", CraftingStation.BoatStation, false);
        }

        static void CreateStationPrefab(string name, CraftingStation type, bool needsFuel)
        {
            GameObject station = new GameObject(name);
            station.tag = "Interactable";
            
            station.AddComponent<BoxCollider>().isTrigger = true;
            
            var craftingStation = station.AddComponent<CraftingStation>();
            craftingStation.stationType = type;
            craftingStation.requiresFuel = needsFuel;
            craftingStation.stationNameKey = name.ToLower();
            
            // Visual
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.transform.SetParent(station.transform);
            visual.transform.localScale = new Vector3(2, 1.5f, 1.5f);
            DestroyImmediate(visual.GetComponent<Collider>());
            
            // Color
            var renderer = visual.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.sharedMaterial.color = type switch
            {
                CraftingStation.Workbench => new Color(0.6f, 0.4f, 0.2f),
                CraftingStation.Smelter => Color.red,
                CraftingStation.Kitchen => Color.white,
                CraftingStation.BoatStation => new Color(0.2f, 0.4f, 0.6f),
                _ => Color.gray
            };
            
            string path = $"Assets/Prefabs/Structures/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(station, path);
            DestroyImmediate(station);
            
            Debug.Log($"{name} prefab created!");
        }

        static void CreateUIPrefabs()
        {
            // Canvas
            GameObject canvasGO = new GameObject("GameCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
            
            // Event System
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            // HUD Panel
            GameObject hudPanel = new GameObject("HUDPanel");
            hudPanel.transform.SetParent(canvasGO.transform);
            RectTransform hudRect = hudPanel.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;
            
            // Health Bar
            CreateBar(hudPanel, "HealthBar", Color.red, new Vector2(10, 10));
            
            // Food Bar
            CreateBar(hudPanel, "FoodBar", new Color(1, 0.6f, 0), new Vector2(10, 50));
            
            // Water Bar
            CreateBar(hudPanel, "WaterBar", Color.blue, new Vector2(10, 90));
            
            // Save Canvas Prefab
            string path = "Assets/Prefabs/UI/GameCanvas.prefab";
            PrefabUtility.SaveAsPrefabAsset(canvasGO, path);
            DestroyImmediate(canvasGO);
            
            Debug.Log("UI prefabs created!");
        }

        static void CreateBar(GameObject parent, string name, Color color, Vector2 position)
        {
            GameObject bar = new GameObject(name);
            bar.transform.SetParent(parent.transform);
            
            RectTransform rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(200, 30);
            
            UnityEngine.UI.Image bg = bar.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(bar.transform);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);
            
            UnityEngine.UI.Image fillImage = fill.AddComponent<UnityEngine.UI.Image>();
            fillImage.color = color;
        }
    }
}
#endif
