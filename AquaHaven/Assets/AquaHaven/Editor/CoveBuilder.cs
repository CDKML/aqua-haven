using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace AquaHaven.Editor
{
    // Authoring tool. The scene holds a single instance of the "Sunlit Cove" prefab, which nests the
    // camera, Tank and HUD prefabs. Edit those prefabs in Prefab Mode; Build never overwrites a prefab
    // that already exists, so hand edits survive. Only RebuildAll regenerates them from code.
    public static class CoveBuilder
    {
        const string Root = "Assets/AquaHaven/";
        const string Content = Root + "Content/";
        const string Art = Content + "Art/";
        const string Prefabs = Content + "Prefabs/";
        const string CovePrefab = Prefabs + "Sunlit Cove.prefab";
        const string ScenePath = Root + "Scenes/SunlitCove.unity";
        // Permanent once uploaded to Google Play (#33).
        public const string PackageName = "com.cdkgames.aquahaven";
        const string Cream = "FFF0D0", Dark = "123949", Gold = "F5C84C";
        static Sprite chip;
        static Font font;

        // Non-destructive: reuses every existing prefab and only creates what is missing.
        [MenuItem("AquaHaven/Build Cove Scene")]
        public static void Build() => Build(false, false);

        // Regenerates every Cove prefab from code, discarding hand edits.
        public static void RebuildAll() => Build(true, true);

        // Regenerates only the layout prefabs (Sunlit Cove, camera, Tank, HUD), keeping Goldie, Coin and
        // Pellet. Use it when code changes the HUD or tank layout.
        public static void RebuildLayout() => Build(true, false);

        [MenuItem("AquaHaven/Rebuild Cove Layout (discard layout edits)")]
        static void RebuildLayoutFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild Cove layout",
                "Regenerate the Sunlit Cove, Tank, HUD and camera prefabs from code? Hand edits to them are lost; " +
                "Goldie, Coin and Pellet are kept.", "Rebuild", "Cancel"))
                RebuildLayout();
        }

        [MenuItem("AquaHaven/Rebuild Cove Prefabs (discard edits)")]
        static void RebuildFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild Cove prefabs",
                "Regenerate the Sunlit Cove, Tank, HUD, camera, Goldie, Coin and Pellet prefabs from code? " +
                "Hand edits to them are lost.", "Rebuild", "Cancel"))
                RebuildAll();
        }

        static void Build(bool overwrite, bool overwriteParts)
        {
            foreach (var dir in new[] { Root+"Scenes", Content+"Prefabs", Content+"Levels" })
                Directory.CreateDirectory(dir);
            AssetDatabase.Refresh();
            Configure();
            var cove = overwrite ? null : AssetDatabase.LoadAssetAtPath<GameObject>(CovePrefab);
            if (!cove) cove = BuildCove(overwriteParts);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PrefabUtility.InstantiatePrefab(cove, scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] {new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
            Debug.Log($"Cove scene holds {CovePrefab}" + (overwrite ? " (prefabs rebuilt)" : ""));
        }

        // Project-wide settings and sprite imports the Cove relies on.
        static void Configure()
        {
            foreach (var target in new[] { UnityEditor.Build.NamedBuildTarget.Android, UnityEditor.Build.NamedBuildTarget.iOS, UnityEditor.Build.NamedBuildTarget.Standalone })
                PlayerSettings.SetApplicationIdentifier(target, PackageName);
            PlayerSettings.productName = "AquaHaven";
            // Matches the package id; Windows and editor saves live under this name (#73).
            PlayerSettings.companyName = "CDKGames";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

            foreach (string file in Directory.GetFiles(Art,"*.png"))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                var importer = (TextureImporter)AssetImporter.GetAtPath(Art + name + ".png");
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.textureType = TextureImporterType.Sprite;
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = name == "Fan" ? new Vector2(189,232)/512 :
                    name == "Wing" ? new Vector2(279,225)/512 : Vector2.one * .5f;
                settings.spritePixelsPerUnit = name == "Pellet" ? 350 : name == "Coin" ? 180 :
                    name == "Chip" ? 100 : name is "SunlitCove" or "EmeraldForest" or "ForgottenKingdomPlate" ? 100 : 200;
                if (name == "Chip") settings.spriteBorder = Vector4.one * 56;
                settings.mipmapEnabled = name.StartsWith("Goldie") || name == "Fan" || name == "Wing";
                settings.filterMode = FilterMode.Bilinear;
                settings.alphaIsTransparency = true;
                importer.SetTextureSettings(settings);
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        // Generates the root prefab with nested camera, Tank and HUD prefabs. Cross-prefab links
        // (camera, safe area, water input) are stored as overrides on the root prefab.
        static GameObject BuildCove(bool overwrite)
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rules = AssetDatabase.LoadAssetAtPath<CoveBalance>(Content+"Levels/Sunlit Cove.asset");
            if (!rules)
            {
                rules = ScriptableObject.CreateInstance<CoveBalance>();
                AssetDatabase.CreateAsset(rules, Content+"Levels/Sunlit Cove.asset");
            }
            var game = new GameObject("Sunlit Cove").AddComponent<CoveGame>();
            var lens = new GameObject("Aquarium camera",typeof(AudioListener)).AddComponent<Camera>();
            lens.transform.SetParent(game.transform,false);
            lens.tag = "MainCamera";
            lens.orthographic = true;
            lens.orthographicSize = 5;
            lens.transform.position = new Vector3(0,0,-10);
            lens.clearFlags = CameraClearFlags.SolidColor;
            lens.backgroundColor = Tint("245C7A");
            lens.allowHDR = false;
            lens.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            var tank = new GameObject("Tank").AddComponent<TankView>();
            tank.transform.SetParent(game.transform,false);
            var bg = Layer(tank.transform, "SunlitCove", -100, new Vector3(0,0,3));
            bg.transform.localScale = new Vector3(17.78f/bg.sprite.bounds.size.x,10/bg.sprite.bounds.size.y,1);
            var prefab = Existing<GoldieView>("Goldie", overwrite);
            if (!prefab) prefab = BuildGoldie();
            var food = Existing<SpriteRenderer>("Pellet", overwrite);
            if (!food) food = SavePrefab(Layer(null,"Pellet",20,Vector3.zero).gameObject).GetComponent<SpriteRenderer>();
            var coin = Existing<SpriteRenderer>("Coin", overwrite);
            if (!coin) coin = SavePrefab(Layer(null,"Coin",30,Vector3.zero).gameObject).GetComponent<SpriteRenderer>();

            var canvas = new GameObject("HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.transform.SetParent(game.transform,false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = lens;
            canvas.planeDistance = 2;
            canvas.sortingOrder = 100;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600,900);
            scaler.matchWidthOrHeight = 1;
            var safe = Full(canvas.transform,"Safe area");
            var water = Full(safe,"Water");
            water.gameObject.AddComponent<Image>().color = Color.clear;
            var input = water.gameObject.AddComponent<WaterInput>();
            Link(input, "game", game);
            var hud = BuildHud(safe,canvas.transform);
            // Special creatures draw above every Goldie body, below the Goldies' cues, food and coins (#87).
            var lumi = Layer(tank.transform,"Lumi",6,Vector3.zero);
            var koro = Layer(tank.transform,"Koro",5,Vector3.zero);
            var ring = Layer(tank.transform,"Radius",-3,Vector3.zero);
            // Chomper above the fish, below pellets and coins (#45).
            var chomper = Layer(tank.transform,"Chomper",15,Vector3.zero);
            chomper.sharedMaterial = ChomperWave();
            var ripple = Layer(tank.transform,"Ripple",14,Vector3.zero);
            chomper.enabled = ripple.enabled = false;
            lumi.enabled = koro.enabled = ring.enabled = false;
            AddBlooLayers(tank);
            Link(tank,"lumi",lumi,"koro",koro,"radius",ring,"chomper",chomper,"ripple",ripple,"lens",lens,"background",bg,"fishPrefab",prefab,"pelletPrefab",food,
                "coinPrefab",coin,"safeHud",safe,"water",water);
            Link(game,"rules",rules,"view",tank,"hud",hud,"water",input,"missions",MissionAsset());
            var module = new GameObject("Pointer input",typeof(EventSystem)).AddComponent<InputSystemUIInputModule>();
            module.transform.SetParent(game.transform,false);
            UseAssetActions(module, "Assets/InputSystem_Actions.inputactions");
            CoveAudioSetup.AddTo(game);
            // Nested prefabs first, then the root that holds them and the links between them.
            foreach (var part in new GameObject[] { lens.gameObject, tank.gameObject, canvas.gameObject })
                PrefabUtility.SaveAsPrefabAssetAndConnect(part, Prefabs + part.name + ".prefab", InteractionMode.AutomatedAction);
            var cove = PrefabUtility.SaveAsPrefabAsset(game.gameObject, CovePrefab);
            Object.DestroyImmediate(game.gameObject);
            return cove;
        }

        // Setting actionsAsset makes runtime-only InputActionReferences, which a scene can embed but a
        // prefab cannot. Swap each one for the matching reference stored inside the actions asset.
        static void UseAssetActions(InputSystemUIInputModule module, string path)
        {
            module.actionsAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path);
            var stored = AssetDatabase.LoadAllAssetsAtPath(path).OfType<InputActionReference>().ToArray();
            // The property setters ignore a reference to the same action, so write the fields directly.
            var data = new SerializedObject(module);
            foreach (string field in new[] { "m_PointAction", "m_MoveAction", "m_SubmitAction", "m_CancelAction",
                "m_LeftClickAction", "m_MiddleClickAction", "m_RightClickAction", "m_ScrollWheelAction",
                "m_TrackedDevicePositionAction", "m_TrackedDeviceOrientationAction" })
            {
                var property = data.FindProperty(field);
                var current = property.objectReferenceValue as InputActionReference;
                if (!current || current.action == null) continue;
                var match = stored.FirstOrDefault(s => s.action != null && s.action.id == current.action.id);
                if (!match) throw new System.InvalidOperationException($"No stored reference for {current.action.name} in {path}");
                property.objectReferenceValue = match;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        static T Existing<T>(string name, bool overwrite) where T : Component
        {
            if (overwrite) return null;
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
            return asset ? asset.GetComponent<T>() : null;
        }

        static Sprite SpriteOf(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");

        // Chomper's sprite material with the hit wave (#45); kept as an asset so the shader ships in the build.
        static Material ChomperWave()
        {
            const string path = Art + "ChomperWave.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find("AquaHaven/Chomper wave"));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static void Link(Object target, params object[] fields)
        {
            var obj = new SerializedObject(target);
            for (int i = 0; i < fields.Length; i += 2)
            {
                var field = obj.FindProperty((string)fields[i]);
                if (fields[i+1] is Object[] items)
                {
                    field.arraySize = items.Length;
                    for (int j=0; j<items.Length; j++) field.GetArrayElementAtIndex(j).objectReferenceValue = items[j];
                }
                else field.objectReferenceValue = (Object)fields[i+1];
            }
            obj.ApplyModifiedPropertiesWithoutUndo();
        }

        static SpriteRenderer Layer(Transform parent,string name,int order,Vector3 pos)
        {
            var layer = new GameObject(name).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(parent,false);
            layer.transform.localPosition = pos;
            layer.sprite = SpriteOf(name);
            layer.sortingOrder = order;
            return layer;
        }

        static GameObject SavePrefab(GameObject obj)
        {
            var asset = PrefabUtility.SaveAsPrefabAsset(obj,Content+"Prefabs/"+obj.name+".prefab");
            Object.DestroyImmediate(obj);
            return asset;
        }

        static GameObject MeshTest()
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(Art+"Goldie/Goldie.fbx");
            var parts = source.GetComponentsInChildren<MeshFilter>();
            var lips = parts.First(p=>p.name=="Lips");
            var mesh = new Mesh { name = "Goldie matte" };
            mesh.CombineMeshes(parts.Select(p=>new CombineInstance {
                mesh = p.sharedMesh, transform = p.transform.localToWorldMatrix
            }).ToArray());
            Vector3 lip = lips.transform.TransformPoint(lips.sharedMesh.bounds.center);
            float sign = Mathf.Sign(lip.x - mesh.bounds.center.x);
            float scale = 2.36f / mesh.bounds.size.x;
            var verts = mesh.vertices;
            Vector3 center = mesh.bounds.center;
            for (int i=0; i<verts.Length; i++)
                verts[i] = Vector3.Scale(verts[i] - center,new Vector3(sign,1,1))*scale;
            mesh.vertices = verts;
            mesh.RecalculateBounds();
            Debug.Log($"Goldie mesh {mesh.triangles.Length/3} triangles, {mesh.colors32.Length} painted vertices, bounds {mesh.bounds.size}, X correction {sign}");
            AssetDatabase.CreateAsset(mesh,Art+"Goldie/Matte.asset");
            var mat = new Material(Shader.Find("AquaHaven/Matte paint"));
            AssetDatabase.CreateAsset(mat,Art+"Goldie/Matte.mat");
            var model = new GameObject("GoldieMesh");
            model.AddComponent<MeshFilter>().sharedMesh = mesh;
            model.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return SavePrefab(model);
        }

        static GoldieView BuildGoldie()
        {
            var fish = new GameObject("Goldie").AddComponent<GoldieView>();
            var pose = new GameObject("Pose", typeof(UnityEngine.Rendering.SortingGroup)).transform;
            pose.SetParent(fish.transform,false);
            var body = Layer(pose,"Goldie0",2,Vector3.zero);
            var tail = Layer(pose,"Fan",1,new Vector3(-.335f,-.12f,0));
            var wing = Layer(pose,"Wing",3,new Vector3(.115f,-.155f,0));
            var signal = Layer(fish.transform,"Heart",10,Vector3.up);
            signal.enabled = false;
            var boost = Layer(fish.transform,"Boost",11,Vector3.up);
            boost.enabled = false;
            Link(fish,"boost",boost,"body",body,"tail",tail,"wing",wing,"signal",signal,"heart",SpriteOf("Heart"),
                "hungry",SpriteOf("Hungry"),"portrait",pose,"meshPrefab",MeshTest(),
                "stages",new[] {body.sprite,SpriteOf("Goldie1"),SpriteOf("Goldie2")});
            return SavePrefab(fish.gameObject).GetComponent<GoldieView>();
        }

        static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#"+hex,out var color);
            return color;
        }

        static RectTransform Box(Transform parent,string name,float x,float y,float width,float height,
            float ax=.5f,float ay=.5f)
        {
            var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = new Vector2(ax,ay);
            r.sizeDelta = new Vector2(width,height);
            r.anchoredPosition = new Vector2(x,y);
            return r;
        }

        static RectTransform Full(Transform parent,string name)
        {
            var r = Box(parent,name,0,0,0,0);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            return r;
        }

        static Image Panel(RectTransform r,string color,bool hit=false)
        {
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = chip;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1.25f;
            img.color = Tint(color);
            img.raycastTarget = hit;
            return img;
        }

        static RectTransform ButtonBox(RectTransform r,string color)
        {
            var button = r.gameObject.AddComponent<Button>();
            Panel(r,"102D3D",true);
            var fill = Box(r,"Face",0,3,r.sizeDelta.x-10,r.sizeDelta.y-14);
            button.targetGraphic = Panel(fill,color);
            button.navigation = new Navigation {mode=Navigation.Mode.None};
            return fill;
        }

        static Text Label(Transform parent,string message,float x,float y,float width,int size,string color=Cream)
        {
            var label = Box(parent,"Label",x,y,width,size*1.6f).gameObject.AddComponent<Text>();
            label.raycastTarget = false;
            label.font = font;
            label.fontSize = size;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = size*2/3;
            label.resizeTextMaxSize = size;
            label.color = Tint(color);
            label.text = message;
            return label;
        }

        static Image Icon(Transform parent,string sprite,float x,float y,float size)
        {
            var i = Box(parent,sprite,x,y,size,size).gameObject.AddComponent<Image>();
            i.sprite = SpriteOf(sprite);
            i.raycastTarget = false;
            return i;
        }

        static Button MenuButton(RectTransform parent,string title,float x,float y,string color=Cream)
        {
            var r = Box(parent,title,x,y,340,114);
            Label(ButtonBox(r,color),title,0,0,314,35,Dark);
            return r.GetComponent<Button>();
        }

        // Shop row slots along the top, between the balance and the pause button (#35).
        const float ShopStep = 296;

        static Button Helper(Transform parent,string name,float x,out Text label,string sprite=null)
        {
            var rect = Box(parent,"Buy "+name,x,-77,283,108,.5f,1);
            var face = ButtonBox(rect,Cream);
            Icon(face,sprite ?? name,-95,0,78);
            label = Label(face,name,37,0,184,32,Dark);
            return rect.GetComponent<Button>();
        }

        static CoveHud BuildHud(RectTransform safe,Transform canvas)
        {
            var hud = safe.gameObject.AddComponent<CoveHud>();
            var funds = Box(safe,"Balance",156,-76,248,96,0,1);
            Panel(funds,Dark);
            var coin = Icon(funds,"Coin",-73,0,82);
            var wallet = Label(funds,"100",31,1,148,48);
            // Until helpers unlock, the goal sits in the shop row beside + Goldie; Lumi and Koro replace it.
            var goalBar = Box(safe,"Goal",ShopStep/2+12,-76,458,90,.5f,1);
            Panel(goalBar,"123949E0");
            var goal = Label(goalBar,"Raise 3 Goldies    1 / 3",0,0,415,36);
            var pause = Box(safe,"Pause",-88,-78,119,114,1,1);
            var face = ButtonBox(pause,Dark);
            foreach (int side in new[] {-1,1}) Panel(Box(face,"Bar",side*14,0,14,43),Cream).pixelsPerUnitMultiplier = 9;
            var food = Box(safe,"Feed cost",173,81,285,109,0,0);
            var feedButton = food.gameObject.AddComponent<Button>();
            feedButton.targetGraphic = Panel(food,Dark,true);
            feedButton.navigation = new Navigation {mode=Navigation.Mode.None};
            Icon(food,"Pellet",-94,FeedLift,62);
            Label(food,"Feed",-16,FeedLift,88,34);
            Icon(food,"Coin",52,FeedLift,42);
            var cost = Label(food,"",98,FeedLift,62,34);
            var guide = Box(safe,"Hint",0,81,562,84,.5f,0);
            Panel(guide,"123949E0");
            var hint = Label(guide,"Tap the water to feed Goldie",0,0,528,33);
            var buyGoldie = Helper(safe,"Goldie",-ShopStep,out Text price,"GoldieWhole1");
            var reward = Label(safe,"",0,0,160,52,"FFF1A4");
            var outline = reward.gameObject.AddComponent<Outline>();
            outline.effectColor = Tint(Dark);
            outline.effectDistance = new Vector2(3,-3);
            var menu = Full(canvas,"Pause menu");
            menu.gameObject.AddComponent<Image>().color = Tint("092439CA");
            var plate = Box(menu,"Menu",0,0,826,618);
            Panel(plate,Dark);
            Label(plate,"Sunlit Cove",0,221,730,62);
            Label(plate,"PAUSED",0,149,400,25,Gold);
            var resume = MenuButton(plate,"Resume",-181,48, Gold);
            var motion = MenuButton(plate,"Motion",181,48);
            var restart = MenuButton(plate,"Restart",-181,-85);
            var speed = MenuButton(plate,"Speed",181,-85);
            var model = MenuButton(plate,"Goldie  2D",0,-214);
            // CoveHud arranges the visible menu buttons at runtime; this position is a placeholder.
            var home = MenuButton(plate,"Main menu",0,-214);
            var sound = MenuButton(plate,"Sound",0,-214);
            var soundPanel = BuildSound(canvas,out Button soundDone,out Slider[] volumes);
            var start = BuildStart(canvas,out Button cove,out Button adventure,out Text coveAction);
            var lumi = Helper(safe,"Lumi",0,out Text lumiLabel);
            var koro = Helper(safe,"Koro",ShopStep,out Text koroLabel);
            Link(hud,"lumi",lumi,"koro",koro,"lumiLabel",lumiLabel,"koroLabel",koroLabel,"wallet",wallet,"goal",goal,"hint",hint,"foodCost",cost,"price",price,
                "reward",reward,"feed",feedButton,"buy",buyGoldie,"pause",pause.GetComponent<Button>(),
                "menu",menu.gameObject,"coin",coin.transform,"resume",resume,"motion",motion,"model",model,
                "speed",speed,"restart",restart,"speedLabel",speed.GetComponentInChildren<Text>(),
                "modelLabel",model.GetComponentInChildren<Text>(),"motionLabel",motion.GetComponentInChildren<Text>(),
                "home",home,"start",start,"cove",cove,"adventure",adventure,"coveAction",coveAction,
                "sound",sound,"soundDone",soundDone,"soundPanel",soundPanel,"volumes",volumes);
            AddBlooSlot(hud,safe);
            AddWin(hud,canvas);
            AddStarvation(hud,canvas);
            AddLoot(hud,canvas);
            AddFishCounter(hud,safe);
            AddFoodPips(hud,food);
            AddUpgradesButton(hud,safe);
            AddMissions(hud,canvas,safe);
            AddUpgradeShop(hud,canvas);
            menu.gameObject.SetActive(false);
            return hud;
        }

        // Bloo (#49, #87): body above the Goldies and Lumi (the guard gap keeps it off the fish it guards);
        // its ring under everything like Lumi's; the shove crescent on top.
        static void AddBlooLayers(TankView tank)
        {
            var bloo = Layer(tank.transform,"Bloo",7,Vector3.zero);
            var ring = Layer(tank.transform,"BlooRing",-4,Vector3.zero);
            var shove = Layer(tank.transform,"BlooShove",16,Vector3.zero);
            bloo.enabled = ring.enabled = shove.enabled = false;
            Link(tank,"bloo",bloo,"blooRing",ring,"blooShove",shove,"blooSwim",SpriteOf("Bloo"),"blooPuff",SpriteOf("BlooPuff"));
        }

        // Bloo's shop slot (#49); CoveHud places the row at runtime, so this position is a placeholder.
        static void AddBlooSlot(CoveHud hud,RectTransform safe)
        {
            var bloo = Helper(safe,"Bloo",ShopStep*1.5f,out Text label);
            bloo.gameObject.SetActive(false);
            Link(hud,"bloo",bloo,"blooLabel",label,"balance",safe.Find("Balance"));
        }

        // Adds Bloo to the existing Tank, HUD and Sunlit Cove prefabs without regenerating them (#49).
        // Safe to run again: each part is added only when missing.
        [MenuItem("AquaHaven/Install Bloo")]
        public static void InstallBloo()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"Tank.prefab", root =>
            {
                if (!root.transform.Find("Bloo")) AddBlooLayers(root.GetComponent<TankView>());
            });
            Edit(Prefabs+"HUD.prefab", root =>
            {
                var hud = root.GetComponentInChildren<CoveHud>(true);
                if (!hud.transform.Find("Buy Bloo")) AddBlooSlot(hud,(RectTransform)hud.transform);
            });
            Edit(CovePrefab, root =>
            {
                var audio = new SerializedObject(root.GetComponentInChildren<CoveAudio>(true));
                foreach (var (field, clip) in new[] { ("blooInflate","BlooInflate.wav"), ("blooRepel","BlooRepel.wav") })
                    audio.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/"+clip)
                        ?? throw new System.InvalidOperationException(clip);
                audio.ApplyModifiedPropertiesWithoutUndo();
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Bloo installed in the Cove prefabs");
        }

        static void Edit(string path, System.Action<GameObject> change)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                change(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // "You win" screen (#80): summary, two graph cards (coins earned, Goldies) and the two choices.
        static void AddWin(CoveHud hud,Transform canvas)
        {
            var panel = Full(canvas,"You win");
            panel.gameObject.AddComponent<Image>().color = Tint("092439D9");
            var plate = Box(panel,"Win plate",0,0,1240,780);
            Panel(plate,Dark);
            Label(plate,"You win!",0,318,700,62,Gold);
            var summary = Label(plate,"",0,232,1100,30);
            summary.rectTransform.sizeDelta = new Vector2(1100,96);
            var coins = GraphCard(plate,"Coins earned",-290,"Coins earned",Gold,null,
                out Text coinsTop,out Text coinsFrom,out Text coinsTo);
            var tank = GraphCard(plate,"Goldies",290,"Goldies   <color=#7ED6C2>all</color>   <color=#F5C84C>grown</color>",
                "7ED6C2",Gold,out Text tankTop,out Text tankFrom,out Text tankTo);
            var keep = MenuButton(plate,"Keep playing",-190,-300,Gold);
            var restart = MenuButton(plate,"Restart tank",190,-300);
            panel.gameObject.SetActive(false);
            Link(hud,"win",panel.gameObject,"keepPlaying",keep,"restartTank",restart,"winSummary",summary,
                "coinsGraph",coins,"coinsTop",coinsTop,"coinsFrom",coinsFrom,"coinsTo",coinsTo,
                "tankGraph",tank,"tankTop",tankTop,"tankFrom",tankFrom,"tankTo",tankTo);
        }

        static LineGraph GraphCard(RectTransform plate,string name,float x,string title,string line,string second,
            out Text top,out Text from,out Text to)
        {
            var card = Box(plate,name,x,-10,560,380);
            Panel(card,"0B2230");
            Label(card,title,0,158,500,28);
            var area = Box(card,"Graph",0,-8,480,230);
            var graph = area.gameObject.AddComponent<LineGraph>();
            graph.color = Tint(line);
            graph.raycastTarget = false;
            if (second != null)
            {
                var data = new SerializedObject(graph);
                data.FindProperty("second").colorValue = Tint(second);
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            top = Corner(card,"Top",-240,118,TextAnchor.LowerLeft);
            from = Corner(card,"From",-240,-150,TextAnchor.UpperLeft);
            to = Corner(card,"To",240,-150,TextAnchor.UpperRight);
            return graph;
        }

        static Text Corner(RectTransform card,string name,float x,float y,TextAnchor align)
        {
            var label = Label(card,"",x + (align == TextAnchor.UpperRight ? -90 : 90),y,180,20);
            label.name = name;
            label.alignment = align;
            label.fontStyle = FontStyle.Normal;
            label.color = new Color(1,.96f,.86f,.7f);
            return label;
        }

        // Adventure starvation (#7), after Codex's mockups: the "! N s left" pill the HUD pins above each fish in
        // danger (kept behind every other HUD element), and the "No fish left" panel with Retry Adventure.
        static void AddStarvation(CoveHud hud,Transform canvas)
        {
            var pill = Box(canvas,"Starve warning",0,0,212,60);
            pill.pivot = new Vector2(.5f,0);
            pill.SetSiblingIndex(0);
            var tip = Box(pill,"Tip",0,-28,20,20);
            tip.localRotation = Quaternion.Euler(0,0,45);
            Panel(tip,"6B2433").pixelsPerUnitMultiplier = 6;
            Panel(pill,"6B2433");
            var badge = Box(pill,"Badge",-66,0,38,38);
            Panel(badge,"E0505A").pixelsPerUnitMultiplier = 1.6f;
            Label(badge,"!",0,1,30,26);
            var time = Label(pill,"",24,0,130,27);
            time.name = "Time";
            time.alignment = TextAnchor.MiddleLeft;
            pill.gameObject.SetActive(false);

            var panel = Full(canvas,"Adventure lost");
            panel.gameObject.AddComponent<Image>().color = Tint("09243966");
            var plate = Box(panel,"Lost plate",0,24,760,410);
            Panel(plate,Dark);
            Label(plate,"ADVENTURE",0,142,400,24,"7ED6C2");
            Label(plate,"No fish left",0,82,600,46);
            var body = Label(plate,"You don't have enough coins\nto buy another Goldie.",0,-4,640,28);
            body.rectTransform.sizeDelta = new Vector2(640,90);
            var retry = Box(plate,"Retry Adventure",0,-118,360,100);
            Label(ButtonBox(retry,Cream),"Retry Adventure",0,0,330,32,Dark);
            panel.gameObject.SetActive(false);
            Link(hud,"warningTemplate",pill,"stranded",panel.gameObject,"retry",retry.GetComponent<Button>());
        }

        // Adds the starvation warning, the No fish left panel and their sounds to the existing prefabs (#7). Safe to run again.
        [MenuItem("AquaHaven/Install Starvation")]
        public static void InstallStarvation()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"HUD.prefab", root =>
            {
                if (!root.transform.Find("Adventure lost")) AddStarvation(root.GetComponentInChildren<CoveHud>(true),root.transform);
            });
            Edit(CovePrefab, root =>
            {
                var audio = new SerializedObject(root.GetComponentInChildren<CoveAudio>(true));
                foreach (var (field, clip) in new[] { ("starveWarning","StarvationWarning.wav"), ("fishLost","FishLost.wav"),
                             ("adventureRetry","AdventureRetry.wav") })
                    audio.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/"+clip)
                        ?? throw new System.InvalidOperationException(clip);
                audio.ApplyModifiedPropertiesWithoutUndo();
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Starvation installed in the Cove prefabs");
        }

        // The Adventure mission list (#84), created once with the approved defaults and then edited as data.
        const string MissionsPath = Content+"Levels/Sunlit Cove Missions.asset";

        static MissionList MissionAsset()
        {
            var list = AssetDatabase.LoadAssetAtPath<MissionList>(MissionsPath);
            if (list) return list;
            list = ScriptableObject.CreateInstance<MissionList>();
            AssetDatabase.CreateAsset(list,MissionsPath);
            return list;
        }

        // Links Emerald Forest's painting and goals to the existing prefabs (#166). Safe to run again; the goal list is
        // created once and then edited as data.
        [MenuItem("AquaHaven/Install Emerald Forest")]
        public static void InstallForest()
        {
            const string path = Content+"Levels/Emerald Forest Missions.asset";
            var list = AssetDatabase.LoadAssetAtPath<MissionList>(path);
            if (!list)
            {
                list = ScriptableObject.CreateInstance<MissionList>();
                list.UseForest();
                AssetDatabase.CreateAsset(list,path);
            }
            var painting = SpriteOf("EmeraldForest");
            if (!painting) throw new System.InvalidOperationException("EmeraldForest.png");
            // The three plants that grow back in it, after the Cove's six (#168).
            Texture2D Cutout(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(Content+"Art/ForestPlants/"+name+".png")
                ?? throw new System.InvalidOperationException(name);
            string[] grown = { "JadeFronds", "AmberRosette", "SunKelp" };
            Edit(Prefabs+"Tank.prefab", root =>
            {
                Link(root.GetComponent<TankView>(),"forest",painting);
                var tank = new SerializedObject(root.GetComponent<TankView>());
                var plants = tank.FindProperty("plants");
                plants.arraySize = Mathf.Max(plants.arraySize, 6+grown.Length);
                for (int i = 0; i < grown.Length; i++)
                    plants.GetArrayElementAtIndex(6+i).objectReferenceValue = Cutout(grown[i]);
                tank.ApplyModifiedPropertiesWithoutUndo();
            });
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveGame>(true),"forestMissions",list));
            AssetDatabase.SaveAssets();
            Debug.Log("Emerald Forest installed");
        }

        // Links the Forgotten Kingdom's painting, its three pieces and its goals (#194). Safe to run again; run Install
        // Emerald Forest first, because its plants come before these in the list.
        [MenuItem("AquaHaven/Install Forgotten Kingdom")]
        public static void InstallKingdom()
        {
            const string path = Content+"Levels/Forgotten Kingdom Missions.asset";
            var list = AssetDatabase.LoadAssetAtPath<MissionList>(path);
            if (!list)
            {
                list = ScriptableObject.CreateInstance<MissionList>();
                list.UseKingdom();
                AssetDatabase.CreateAsset(list,path);
            }
            var painting = SpriteOf("ForgottenKingdomPlate");
            if (!painting) throw new System.InvalidOperationException("ForgottenKingdomPlate.png");
            string[] pieces = { "RoyalMosaic", "RoseFan", "ShellGate" };
            Edit(Prefabs+"Tank.prefab", root =>
            {
                Link(root.GetComponent<TankView>(),"kingdom",painting);
                var tank = new SerializedObject(root.GetComponent<TankView>());
                var plants = tank.FindProperty("plants");
                if (plants.arraySize < 9) throw new System.InvalidOperationException("Install Emerald Forest first");
                plants.arraySize = 9+pieces.Length;
                for (int i = 0; i < pieces.Length; i++)
                    plants.GetArrayElementAtIndex(9+i).objectReferenceValue =
                        AssetDatabase.LoadAssetAtPath<Texture2D>(Content+"Art/Kingdom/"+pieces[i]+".png")
                        ?? throw new System.InvalidOperationException(pieces[i]);
                tank.ApplyModifiedPropertiesWithoutUndo();
            });
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveGame>(true),"kingdomMissions",list));
            AssetDatabase.SaveAssets();
            Debug.Log("Forgotten Kingdom installed");
        }

        // The cue of a Goldie lost to an enemy (#98).
        [MenuItem("AquaHaven/Install Enemy Loss")]
        public static void InstallEnemyLoss()
        {
            var cue = AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/EnemyLoss.wav");
            if (!cue) throw new System.InvalidOperationException("EnemyLoss");
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveAudio>(true),"enemyLoss",cue));
            AssetDatabase.SaveAssets();
            Debug.Log("Enemy loss installed");
        }

        // Eelshade's poses and its two cues (#179).
        [MenuItem("AquaHaven/Install Eelshade")]
        public static void InstallEelshade()
        {
            Object Need(Object asset, string name) => asset ? asset : throw new System.InvalidOperationException(name);
            Object Cue(string name) => Need(AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/"+name+".wav"),name);
            Object Pose(string name) => Need(SpriteOf(name),name);
            Edit(Prefabs+"Tank.prefab", root => Link(root.GetComponent<TankView>(),
                "eelSwim",Pose("EelshadeSwim"),"eelCoil",Pose("EelshadeCoil"),"eelStartled",Pose("EelshadeStartled"),
                "bites",new[] { Pose("ChomperHalf"),Pose("ChomperWide"),Pose("Strong/StrongChomperHalf"),Pose("Strong/StrongChomperWide") },
                "strong",new[] { Pose("Strong/StrongChomper"),Pose("Strong/StrongEelshadeSwim"),Pose("Strong/StrongEelshadeCoil"),
                    Pose("Strong/StrongEelshadeStartled"),Pose("Strong/StrongReefcrabWalk"),Pose("Strong/StrongReefcrabBoth"),
                    Pose("Strong/StrongReefcrabLeft"),Pose("Strong/StrongReefcrabRight"),Pose("Strong/StrongReefcrabStartled") },
                "shells",new[] { Pose("DailyShell/ShellClosed"),Pose("DailyShell/ShellHalf"),Pose("DailyShell/ShellOpen") },
                "keepsakes",new[] { Pose("DailyShell/PearlLantern"),Pose("DailyShell/GlassFloat"),Pose("DailyShell/Starfish"),
                    Pose("DailyShell/Wheel"),Pose("DailyShell/Bottle"),Pose("DailyShell/Chest"),Pose("DailyShell/CoralCrown") },
                "keepsakeSand",Pose("DailyShell/FootSunlitCove")));
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveAudio>(true),
                "eelCoil",Cue("EelshadeCoil"),"eelRelease",Cue("EelshadeRelease")));
            AssetDatabase.SaveAssets();
            Debug.Log("Eelshade installed");
        }

        // Momo's poses and cues (#280, #281), and the hand that shows where to touch (#287).
        [MenuItem("AquaHaven/Install Momo")]
        public static void InstallMomo()
        {
            Object Need(Object asset, string name) => asset ? asset : throw new System.InvalidOperationException(name);
            Object Cue(string name) => Need(AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/"+name+".wav"),name);
            Object Pose(string name) => Need(SpriteOf(name),name);
            Edit(Prefabs+"Tank.prefab", root => Link(root.GetComponent<TankView>(),
                "momoPoses",new[] { Pose("Momo"),Pose("MomoCarry"),Pose("MomoDrop"),Pose("MomoTuck") },
                "momoPaddle",new[] { Pose("MomoPaddle1"),Pose("MomoPaddle2"),Pose("MomoPaddle3"),Pose("MomoPaddle4"),Pose("MomoPaddle5"),
                    Pose("MomoPaddle6") },
                "momoCarries",new[] { Pose("MomoCarry1"),Pose("MomoCarry2"),Pose("MomoCarry3"),Pose("MomoCarry4") },
                "momoThrows",new[] { Pose("MomoThrow1"),Pose("MomoThrow2"),Pose("MomoThrow3") },"momoBlink",Pose("MomoBlink")));
            Edit(Prefabs+"HUD.prefab", root => Link(root.GetComponentInChildren<CoveHud>(true),
                "tapHand",Pose("TapHand"),"tapRingPicture",Pose("TapRing")));
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveAudio>(true),"momoJoin",Cue("MomoJoin"),"momoDrop",Cue("MomoDrop")));
            AssetDatabase.SaveAssets();
            Debug.Log("Momo installed");
        }

        // Koro's poses (#212) and the material that bends Lumi's tentacles and Bloo's tail (#85).
        [MenuItem("AquaHaven/Install Helper Motion")]
        public static void InstallHelperMotion()
        {
            Object Pose(string name) => SpriteOf(name) ? SpriteOf(name) : throw new System.InvalidOperationException(name);
            const string path = Art + "CreatureSway.mat";
            var sway = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!sway)
            {
                sway = new Material(Shader.Find("AquaHaven/Creature sway"));
                AssetDatabase.CreateAsset(sway, path);
            }
            Edit(Prefabs+"Tank.prefab", root => Link(root.GetComponent<TankView>(), "sway",sway,
                "koroStepA",Pose("KoroStepA"),"koroStepB",Pose("KoroStepB"),"koroGrab",Pose("KoroGrab"),"koroTuck",Pose("KoroTuck"),
                "koroLeftUp",Pose("KoroLeftUp"),"koroRightOut",Pose("KoroRightOut"),"koroBoth",Pose("KoroBoth")));
            AssetDatabase.SaveAssets();
            Debug.Log("Helper motion installed");
        }

        // Reefcrab's poses and his two cues (#196).
        [MenuItem("AquaHaven/Install Reefcrab")]
        public static void InstallReefcrab()
        {
            Object Need(Object asset, string name) => asset ? asset : throw new System.InvalidOperationException(name);
            Object Cue(string name) => Need(AssetDatabase.LoadAssetAtPath<AudioClip>(Content+"Audio/"+name+".wav"),name);
            Object Pose(string name) => Need(SpriteOf(name),name);
            Edit(Prefabs+"Tank.prefab", root => Link(root.GetComponent<TankView>(),
                "crabWalk",Pose("ReefcrabWalk"),"crabBoth",Pose("ReefcrabBoth"),"crabLeft",Pose("ReefcrabLeft"),
                "crabRight",Pose("ReefcrabRight"),"crabStartled",Pose("ReefcrabStartled")));
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveAudio>(true),
                "crabGrip",Cue("ReefcrabGrip"),"crabRelease",Cue("ReefcrabRelease")));
            AssetDatabase.SaveAssets();
            Debug.Log("Reefcrab installed");
        }

        // Eight rows fit between the heading and Close (#107).
        // Goals (#84, in pictures since #201): the pill under the fish counter, the board of cards it opens and the
        // window for a goal that brings a creature.
        static void AddMissions(CoveHud hud,Transform canvas,RectTransform safe)
        {
            Image Art(Transform parent,string name,float x,float y,float size)
            {
                var image = Box(parent,name,x,y,size,size).gameObject.AddComponent<Image>();
                image.preserveAspect = true;
                image.raycastTarget = false;
                return image;
            }

            Image Coin(Transform parent,float x,float y,float size)
            {
                var image = Art(parent,"Coin",x,y,size);
                image.sprite = SpriteOf("Coin");
                return image;
            }

            GoalMeter Meter(Transform parent,float x,float y,float width,float pip,bool centered)
            {
                var root = Box(parent,"Meter",x,y,width,pip);
                var meter = root.gameObject.AddComponent<GoalMeter>();
                float left = centered ? .5f : 0;
                var pips = new Object[GoalMeter.MostPips];
                for (int i = 0; i < pips.Length; i++)
                {
                    // The creature art has wide margins, so it is drawn larger than its slot.
                    var image = Art(root,"Pip",0,0,pip*1.6f);
                    image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(left,.5f);
                    pips[i] = image;
                }
                var track = Box(root,"Track",-32,0,width-64,16);
                Panel(track,"0B2230").pixelsPerUnitMultiplier = 4;
                var fill = Full(track,"Fill");
                Panel(fill,Gold).pixelsPerUnitMultiplier = 4;
                var count = Label(root,"4/10",width*.5f-28,0,60,20);
                Link(meter,"pips",pips,"track",track,"fill",fill,"count",count);
                var data = new SerializedObject(meter);
                data.FindProperty("step").floatValue = pip+2;
                data.FindProperty("centered").boolValue = centered;
                data.ApplyModifiedPropertiesWithoutUndo();
                return meter;
            }

            var pill = Box(safe,"Mission",202,-280,340,96,0,1);
            ButtonBox(pill,Dark);
            var pillPicture = Art(pill,"Picture",-116,2,88);
            var pillLabel = Label(pill,"Own 3 Goldies",40,17,220,26);
            pillLabel.alignment = TextAnchor.MiddleLeft;
            var pillMeter = Meter(pill,40,-20,220,30,false);
            var pillCoin = Coin(pill,-54,-19,32);
            var pillReward = Label(pill,"+25",18,-19,100,26);
            pillReward.alignment = TextAnchor.MiddleLeft;

            var list = Full(canvas,"Mission list");
            list.gameObject.AddComponent<Image>().color = Tint("092439CA");
            var plate = Box(list,"Missions plate",0,0,980,790);
            Panel(plate,Dark);
            var heading = Label(plate,"GOALS",0,350,900,28,Gold);
            var card = Box(plate,"Goal",0,190,220,260);
            var face = Panel(card,"215C6E",true);
            card.gameObject.AddComponent<Button>().targetGraphic = face;
            card.GetComponent<Button>().navigation = new Navigation {mode=Navigation.Mode.None};
            var body = Box(card,"Body",0,0,220,260);
            var picture = Art(body,"Picture",0,54,116);
            var badge = Art(body,"Badge",56,20,46);
            var label = Label(body,"Own 3 Goldies",0,-26,204,24);
            var meter = Meter(card,0,-62,190,28,true);
            var need = Art(card,"Need",-34,-62,38);
            var needLabel = Label(card,"First",24,-62,80,22);
            var coin = Coin(card,-28,-101,30);
            var reward = Label(card,"+25",20,-101,60,24,Gold);
            var gift = Art(card,"Gift",0,-101,44);
            var tick = Box(card,"Tick",82,102,44,44);
            Panel(tick,"7ED6C2").pixelsPerUnitMultiplier = 1.6f;
            void Stroke(float x,float y,float length,float turn)
            {
                var stroke = Box(tick,"Stroke",x,y,length,6);
                stroke.localRotation = Quaternion.Euler(0,0,turn);
                var line = stroke.gameObject.AddComponent<Image>();
                line.color = Tint(Dark);
                line.raycastTarget = false;
            }
            Stroke(-7,-3,13,-45);
            Stroke(4,1,23,50);
            var goal = card.gameObject.AddComponent<GoalCard>();
            Link(goal,"face",face,"picture",picture,"badge",badge,"gift",gift,"need",need,
                "body",body.gameObject.AddComponent<CanvasGroup>(),"label",label,"reward",reward,"needLabel",needLabel,
                "coin",coin.gameObject,"tick",tick.gameObject,"meter",meter);
            var close = MenuButton(plate,"Close",0,-322,Gold);
            list.gameObject.SetActive(false);

            var done = Full(canvas,"Mission complete");
            done.gameObject.AddComponent<Image>().color = Tint("092439CA");
            var window = Box(done,"Mission plate",0,0,840,640);
            Panel(window,Dark);
            var doneGoal = Label(window,"Grow one up",0,262,700,34,Gold);
            var doneCoin = Coin(window,-30,214,36);
            var doneReward = Label(window,"+40",26,214,80,28);
            var portraits = new Object[2];
            var names = new Object[2];
            var notes = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                portraits[i] = Art(window,"Portrait",0,84,210);
                names[i] = Label(window,"Lumi",0,-42,280,36);
                notes[i] = Label(window,"Now in the shop",0,-80,280,22,"7ED6C2");
            }
            var doneTip = Label(window,"",0,-140,760,28);
            doneTip.fontStyle = FontStyle.Normal;
            var next = MenuButton(window,"Continue",0,-236,Gold);
            done.gameObject.SetActive(false);

            Object Pic(string name) => SpriteOf(name) ? SpriteOf(name) : throw new System.InvalidOperationException(name);
            Object Cutout(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(Content+"Art/"+name+".png")
                is Texture2D found ? found : throw new System.InvalidOperationException(name);
            Link(hud,"missionPill",pill.GetComponent<Button>(),"pillPicture",pillPicture,"pillCoin",pillCoin,
                "pillLabel",pillLabel,"pillReward",pillReward,"pillMeter",pillMeter,"missionList",list.gameObject,
                "missionDone",done.gameObject,"goalCard",goal,"goalHeading",heading,"closeMissions",close,
                "continueMission",next,"doneCoin",doneCoin,"doneGoal",doneGoal,"doneReward",doneReward,"doneTip",doneTip,
                "donePortraits",portraits,"doneNames",names,"doneNotes",notes,
                "goalPictures",new[] { Pic("GoldieWhole0"),Pic("GoldieWhole1"),Pic("GoldieWhole2"),Pic("Lumi"),Pic("Koro"),
                    Pic("Bloo"),Pic("Chomper"),Pic("Coin"),Pic("Pellet"),Pic("Reef") },
                "journeys",new[] { Pic("Journeys/CoveToForest"),Pic("Journeys/ForestToKingdom"),Pic("Journeys/AllRestored") },
                "regrowCutouts",new[] { Cutout("ForestPlants/JadeFronds"),Cutout("Kingdom/RoyalMosaic") });
        }

        // Rebuilds the goal pill, board and window in the HUD prefab, links the mission list to the game and refreshes the
        // three tanks' goals from the approved defaults (#84, #201). Safe to run again.
        [MenuItem("AquaHaven/Install Missions")]
        public static void InstallMissions()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var missions = MissionAsset();
            Edit(Prefabs+"HUD.prefab", root =>
            {
                var hud = root.GetComponentInChildren<CoveHud>(true);
                var safe = (RectTransform)hud.transform;
                var parents = new[] { safe, root.transform, root.transform };
                string[] names = { "Mission", "Mission list", "Mission complete" };
                var places = new int[names.Length];
                for (int i = 0; i < names.Length; i++)
                {
                    var old = parents[i].Find(names[i]);
                    places[i] = old ? old.GetSiblingIndex() : -1;
                }
                foreach (var (parent, name) in new[] { (parents[0],names[0]), (parents[1],names[1]), (parents[2],names[2]) })
                    if (parent.Find(name)) Object.DestroyImmediate(parent.Find(name).gameObject);
                AddMissions(hud,root.transform,safe);
                // Back where they were, so windows still open on top of the right things.
                for (int i = 0; i < names.Length; i++) if (places[i] >= 0) parents[i].Find(names[i]).SetSiblingIndex(places[i]);
            });
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<CoveGame>(true),"missions",missions));
            missions.UseDefaults();
            EditorUtility.SetDirty(missions);
            void Refresh(string tank, System.Action<MissionList> use)
            {
                var list = AssetDatabase.LoadAssetAtPath<MissionList>(Content+"Levels/"+tank+" Missions.asset");
                if (!list) return;
                use(list);
                EditorUtility.SetDirty(list);
            }
            Refresh("Emerald Forest", list => list.UseForest());
            Refresh("Forgotten Kingdom", list => list.UseKingdom());
            AssetDatabase.SaveAssets();
            Debug.Log("Missions installed in the HUD and Cove prefabs");
        }

        // The rare pearl (#27): a cream sphere with a soft lavender shade, one bright glint and the coin's warm brown
        // outline, drawn here so it is reproducible. Imported like the coin and linked to the tank view.
        [MenuItem("AquaHaven/Install Pearls")]
        public static void InstallPearls()
        {
            const int size = 128;
            const float centre = 63.5f, body = 52, edge = 58.5f;
            var outline = new Color(.47f, .25f, .09f);
            var lit = new Color(1, .97f, .92f);
            var shade = new Color(.76f, .70f, .82f);
            var light = new Vector3(-.45f, .55f, .70f).normalized;
            var half = (light + Vector3.forward).normalized;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - centre, dy = y - centre, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > edge + .5f)
                {
                    pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    continue;
                }
                float nx = Mathf.Clamp(dx / body, -1, 1), ny = Mathf.Clamp(dy / body, -1, 1);
                var n = new Vector3(nx, ny, Mathf.Sqrt(Mathf.Max(0, 1 - nx * nx - ny * ny)));
                float diffuse = Mathf.Max(0, Vector3.Dot(n, light));
                var c = Color.Lerp(shade, lit, .3f + .7f * diffuse);
                // A faint mother-of-pearl sheen that shifts across the surface.
                c += new Color(.035f * Mathf.Sin(3 * nx + 1), .025f * Mathf.Sin(3 * ny + .5f), .045f * Mathf.Cos(2.5f * nx - ny));
                c *= Mathf.Lerp(1, .86f, Mathf.Pow(1 - n.z, 2));
                c += Color.white * (.85f * Mathf.Pow(Mathf.Max(0, Vector3.Dot(n, half)), 60));
                c += new Color(.9f, .85f, 1) * (.12f * Mathf.Pow(Mathf.Max(0, Vector3.Dot(n, new Vector3(.5f, -.6f, .6f).normalized)), 6));
                c = Color.Lerp(c, outline, Mathf.Clamp01(d - body + .5f));
                c.a = Mathf.Clamp01(edge + .5f - d);
                pixels[y * size + x] = c;
            }
            var pearl = SaveArt("Pearl", pixels, size);
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<TankView>(true),"pearl",pearl));
            AssetDatabase.SaveAssets();
            Debug.Log("Pearl drawn and linked to the tank view");
        }

        // Writes drawn pixels as Content/Art/<name>.png, imported with the coin's settings, and returns the sprite.
        static Sprite SaveArt(string name, Color32[] pixels, int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            string path = Art + name + ".png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var settings = new TextureImporterSettings();
            ((TextureImporter)AssetImporter.GetAtPath(Art + "Coin.png")).ReadTextureSettings(settings);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // Sunken treasure (#28): a peach scallop shell with radiating ribs, a scalloped rim, the hinge "ears" at its
        // base and the coin's warm brown outline. Drawn here so it is reproducible; linked to the tank view.
        [MenuItem("AquaHaven/Install Treasure")]
        public static void InstallTreasure()
        {
            const int size = 128;
            const float hingeX = 63.5f, hingeY = 26, spread = 1.32f, line = 4;
            var outline = new Color(.47f, .25f, .09f);
            var deep = new Color(.93f, .52f, .38f);
            var light = new Color(1, .86f, .70f);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - hingeX, dy = y - hingeY, r = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dx, Mathf.Max(dy, .001f));
                // Signed distance into the fan: to the scalloped rim, and to its straight sides.
                float rim = 76 + 3.5f * Mathf.Cos(angle * 11.5f) - Mathf.Abs(angle) * 7;
                float inFan = dy > -2 ? Mathf.Min(rim - r, (spread - Mathf.Abs(angle)) * Mathf.Max(r, 6)) : -99;
                // The hinge ears: a rounded bar across the base.
                float inEars = Mathf.Min(24 - Mathf.Abs(dx), 8 - Mathf.Abs(dy - 2));
                float inside = Mathf.Max(inFan, inEars);
                if (inside < -line - .5f)
                {
                    pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    continue;
                }
                float ribs = Mathf.Pow(.5f + .5f * Mathf.Cos(angle * 11.5f), .6f);
                var c = Color.Lerp(deep, light, .35f + .45f * ribs + .2f * Mathf.Clamp01(r / 70));
                c *= .97f + .03f * Mathf.Clamp01(r / 76);
                if (inFan < inEars) c = Color.Lerp(deep, light, .4f);
                c = Color.Lerp(c, outline, Mathf.Clamp01(.5f - inside));
                c.a = Mathf.Clamp01(inside + line + .5f);
                pixels[y * size + x] = c;
            }
            var shell = SaveArt("Treasure", pixels, size);
            Edit(CovePrefab, root => Link(root.GetComponentInChildren<TankView>(true),"treasure",shell));
            AssetDatabase.SaveAssets();
            Debug.Log("Treasure drawn and linked to the tank view");
        }

        // Replaces the mission asset's list with the approved default (#107), keeping the asset and its links.
        [MenuItem("AquaHaven/Reset Mission List")]
        public static void ResetMissions()
        {
            var missions = MissionAsset();
            missions.UseDefaults();
            EditorUtility.SetDirty(missions);
            AssetDatabase.SaveAssets();
            Debug.Log($"Mission list reset to the {missions.Count} default missions");
        }

        // Fish counter (#92): a Goldie and the count under the balance, with a hidden "-1" for losses.
        static void AddFishCounter(CoveHud hud,RectTransform safe)
        {
            var counter = Box(safe,"Fish count",146,-178,228,80,0,1);
            Panel(counter,Dark);
            Icon(counter,"GoldieWhole1",-76,0,62);
            var count = Label(counter,"1",-2,0,70,40);
            count.name = "Count";
            count.alignment = TextAnchor.MiddleLeft;
            var loss = Label(counter,"-1",72,0,70,40,"FF8A8A");
            loss.name = "Loss";
            loss.alignment = TextAnchor.MiddleLeft;
            Link(hud,"fishCounter",counter);
        }

        // The Feed button's contents sit this far up, leaving its bottom edge to the food pips (#114).
        const float FeedLift = 11;
        const int FoodPips = 8;

        // Food pips (#114): one pellet per pellet the limit allows, along the bottom of the Feed button. CoveHud shows
        // and centres as many as the limit, and fades the ones in the water.
        static void AddFoodPips(CoveHud hud,RectTransform feed)
        {
            var pips = new Image[FoodPips];
            for (int i = 0; i < pips.Length; i++)
            {
                pips[i] = Icon(feed,"Pellet",(i-(FoodPips-1)*.5f)*31,-36,27);
                pips[i].name = "Pip "+(i+1);
            }
            Link(hud,"foodPips",pips);
        }

        // The Upgrades button (#114): a dark chip above Feed with the boost chevrons, its name, and a gold dot while
        // something is affordable. CoveHud shows it once any upgrade is on sale.
        static void AddUpgradesButton(CoveHud hud,RectTransform safe)
        {
            var rect = Box(safe,"Upgrades",-173,81,285,88,1,0);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = Panel(rect,Dark,true);
            button.navigation = new Navigation {mode=Navigation.Mode.None};
            Icon(rect,"Boost",-96,0,58);
            Label(rect,"Upgrades",22,0,180,34);
            var badge = Box(rect,"Badge",130,32,30,30);
            Panel(badge,Gold).pixelsPerUnitMultiplier = 1.6f;
            badge.gameObject.SetActive(false);
            rect.gameObject.SetActive(false);
            Link(hud,"upgrades",button,"upgradeBadge",badge.gameObject);
        }

        // Row icons in Upgrade order: Food, Koro's speed, pickup and landing sense, Lumi's ring and boost, the reef,
        // Bloo's range, recharge and power (#167).
        static readonly string[] UpgradeIcons = { "Pellet", "Koro", "Coin", "Ripple", "Lumi", "Boost", "Reef", "BlooRange", "BlooRecharge", "BlooPower" };
        const int UpgradeRows = 3;

        // The upgrade shop (#114), after References/UpgradeShopConcept.png: the title, balance and close on the dark
        // header; Food, Koro, Lumi, Bloo and Reef tabs; and up to three cream rows, each with an icon on a dark badge, the name,
        // what the next level changes, and a mint price pill. CoveHud fills it in when it opens.
        static void AddUpgradeShop(CoveHud hud,Transform canvas)
        {
            var panel = Full(canvas,"Upgrade shop");
            panel.gameObject.AddComponent<Image>().color = Tint("092439CA");
            var plate = Box(panel,"Shop plate",0,0,1240,780);
            Panel(plate,Dark);
            var title = Label(plate,"Upgrades",-350,316,480,58);
            title.alignment = TextAnchor.MiddleLeft;
            var funds = Box(plate,"Balance",285,316,270,88);
            Panel(funds,"0B2230");
            Icon(funds,"Coin",-84,0,66);
            var wallet = Label(funds,"0",26,1,170,44);
            var close = Box(plate,"Close",543,316,108,104);
            Label(ButtonBox(close,Cream),"X",0,0,80,46,Dark);
            // Five tabs at CoveHud's TabStep (236) fit the 1240 plate; CoveHud recentres the ones that are open.
            string[] tabNames = { "Food", "Koro", "Lumi", "Bloo", "Reef" }, tabIcons = { "Pellet", "Koro", "Lumi", "Bloo", "Reef" };
            var tabs = new Button[tabNames.Length];
            for (int i = 0; i < tabs.Length; i++)
            {
                var tab = Box(plate,tabNames[i]+" tab",(i-2)*236,196,222,100);
                var face = ButtonBox(tab,Cream);
                Icon(face,tabIcons[i],-62,0,60);
                Label(face,tabNames[i],30,0,120,38,Dark);
                tabs[i] = tab.GetComponent<Button>();
            }
            var rows = new GameObject[UpgradeRows];
            var icons = new Image[UpgradeRows];
            var names = new Text[UpgradeRows];
            var details = new Text[UpgradeRows];
            var prices = new Text[UpgradeRows];
            var buys = new Button[UpgradeRows];
            for (int row = 0; row < UpgradeRows; row++)
            {
                var r = Box(plate,"Row "+(row+1),0,52-150*row,1170,138);
                Panel(r,Cream);
                rows[row] = r.gameObject;
                var badge = Box(r,"Icon badge",-508,0,112,112);
                Panel(badge,Dark).pixelsPerUnitMultiplier = 1.6f;
                icons[row] = Icon(badge,"Pellet",0,0,86);
                names[row] = Label(r,"Food limit",-140,24,600,40,Dark);
                names[row].alignment = TextAnchor.MiddleLeft;
                details[row] = Label(r,"1 → 2 pellets in the water at once",-140,-30,600,32,Dark);
                details[row].alignment = TextAnchor.MiddleLeft;
                details[row].fontStyle = FontStyle.Normal;
                var buy = Box(r,"Buy",430,0,280,108);
                // The coin must be the face's first child: CoveHud hides it at the top level.
                var face = ButtonBox(buy,"8FDDBE");
                Icon(face,"Coin",-72,0,62);
                prices[row] = Label(face,"25",28,0,150,46,Dark);
                buys[row] = buy.GetComponent<Button>();
                var colors = buys[row].colors;
                colors.disabledColor = new Color(1,1,1,.45f);
                buys[row].colors = colors;
            }
            var sprites = new Sprite[UpgradeIcons.Length];
            for (int i = 0; i < sprites.Length; i++) sprites[i] = SpriteOf(UpgradeIcons[i]);
            Link(hud,"upgradeShop",panel.gameObject,"upgradeWallet",wallet,"upgradeClose",close.GetComponent<Button>(),
                "upgradeTabs",tabs,"upgradeRows",rows,"upgradeIcons",icons,"upgradeNames",names,
                "upgradeDetails",details,"upgradePrices",prices,"upgradeBuys",buys,"upgradeSprites",sprites);
            panel.gameObject.SetActive(false);
        }

        // Adds the upgrade shop, the Upgrades button and the food pips to the existing HUD prefab (#114), replacing
        // the food upgrade chip of #54. Safe to run again: the shop is rebuilt, the rest added only when missing.
        // #152: the Upgrades button mirrors Feed in the bottom-right corner, off the vase in the bottom-left.
        [MenuItem("AquaHaven/Place Upgrades Button")]
        public static void PlaceUpgradesButton()
        {
            Edit(Prefabs+"HUD.prefab", root =>
            {
                var rect = (RectTransform)root.GetComponentInChildren<CoveHud>(true).transform.Find("Upgrades");
                rect.anchorMin = rect.anchorMax = new Vector2(1,0);
                rect.anchoredPosition = new Vector2(-173,81);
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Upgrades button placed bottom right");
        }

        [MenuItem("AquaHaven/Install Upgrade Shop")]
        public static void InstallUpgradeShop()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"HUD.prefab", root =>
            {
                var hud = root.GetComponentInChildren<CoveHud>(true);
                var safe = (RectTransform)hud.transform;
                var old = safe.Find("Food upgrade");
                if (old) Object.DestroyImmediate(old.gameObject);
                if (!safe.Find("Upgrades")) AddUpgradesButton(hud,safe);
                var feed = (RectTransform)safe.Find("Feed cost");
                if (!feed.Find("Pip 1"))
                    foreach (RectTransform part in feed) part.anchoredPosition += Vector2.up * FeedLift;
                for (int i = feed.childCount - 1; i >= 0; i--)
                    if (feed.GetChild(i).name.StartsWith("Pip ")) Object.DestroyImmediate(feed.GetChild(i).gameObject);
                AddFoodPips(hud,feed);
                // Rebuilt in its old place, so later panels (win, sound) still draw over it.
                var shop = root.transform.Find("Upgrade shop");
                int at = shop ? shop.GetSiblingIndex() : -1;
                if (shop) Object.DestroyImmediate(shop.gameObject);
                AddUpgradeShop(hud,root.transform);
                if (at >= 0) root.transform.Find("Upgrade shop").SetSiblingIndex(at);
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Upgrade shop installed in the HUD prefab");
        }

        // Adds the fish counter to the existing HUD prefab (#92). Safe to run again.
        [MenuItem("AquaHaven/Install Fish Counter")]
        public static void InstallFishCounter()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"HUD.prefab", root =>
            {
                var hud = root.GetComponentInChildren<CoveHud>(true);
                if (!hud.transform.Find("Fish count")) AddFishCounter(hud,(RectTransform)hud.transform);
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Fish counter installed in the HUD prefab");
        }

        // Chomper's loot badge (#95): a dark pill with a coin and the count, pinned above him by the HUD.
        static void AddLoot(CoveHud hud,Transform canvas)
        {
            var badge = Box(canvas,"Loot badge",0,0,112,52);
            badge.pivot = new Vector2(.5f,0);
            badge.SetSiblingIndex(0);
            Panel(badge,Dark);
            Icon(badge,"Coin",-28,0,40);
            var count = Label(badge,"0",20,0,56,28,Gold);
            count.name = "Count";
            count.alignment = TextAnchor.MiddleLeft;
            badge.gameObject.SetActive(false);
            Link(hud,"lootBadge",badge);
        }

        // Adds Chomper's loot badge to the existing HUD prefab (#95). Safe to run again.
        [MenuItem("AquaHaven/Install Loot Badge")]
        public static void InstallLoot()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"HUD.prefab", root =>
            {
                if (!root.transform.Find("Loot badge")) AddLoot(root.GetComponentInChildren<CoveHud>(true),root.transform);
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Loot badge installed in the HUD prefab");
        }

        // Adds the win screen to the existing HUD prefab without regenerating it (#80). Safe to run again.
        [MenuItem("AquaHaven/Install Win Screen")]
        public static void InstallWin()
        {
            chip = SpriteOf("Chip");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Edit(Prefabs+"HUD.prefab", root =>
            {
                if (!root.transform.Find("You win")) AddWin(root.GetComponentInChildren<CoveHud>(true),root.transform);
            });
            AssetDatabase.SaveAssets();
            Debug.Log("Win screen installed in the HUD prefab");
        }

        // Sound settings (#9): one slider per channel, in SoundChannel order; the far left mutes.
        static GameObject BuildSound(Transform canvas,out Button done,out Slider[] volumes)
        {
            var panel = Full(canvas,"Sound settings");
            panel.gameObject.AddComponent<Image>().color = Tint("092439CA");
            var plate = Box(panel,"Sound plate",0,0,826,618);
            Panel(plate,Dark);
            Label(plate,"Sound",0,221,730,62);
            string[] names = { "Music", "Effects", "Ambience" };
            volumes = new Slider[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                float y = 100 - 112 * i;
                var label = Label(plate,names[i],-250,y,220,34);
                label.alignment = TextAnchor.MiddleLeft;
                volumes[i] = VolumeSlider(plate,names[i]+" volume",95,y);
            }
            done = MenuButton(plate,"Done",0,-214,Gold);
            panel.gameObject.SetActive(false);
            return panel.gameObject;
        }

        static Slider VolumeSlider(RectTransform parent,string name,float x,float y)
        {
            var root = Box(parent,name,x,y,460,72);
            var track = Full(root,"Track");
            track.offsetMin = new Vector2(0,26);
            track.offsetMax = new Vector2(0,-26);
            Panel(track,"0B2230",true).pixelsPerUnitMultiplier = 6;
            var fillArea = Full(root,"Fill area");
            fillArea.offsetMin = new Vector2(0,26);
            fillArea.offsetMax = new Vector2(-26,-26);
            var fill = Full(fillArea,"Fill");
            Panel(fill,Gold).pixelsPerUnitMultiplier = 6;
            var handleArea = Full(root,"Handle area");
            handleArea.offsetMin = new Vector2(26,0);
            handleArea.offsetMax = new Vector2(-26,0);
            var handle = Box(handleArea,"Handle",0,0,56,56);
            var knob = Panel(handle,Cream,true);
            knob.pixelsPerUnitMultiplier = 2;
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0;
            slider.maxValue = 1;
            slider.value = 1;
            slider.navigation = new Navigation {mode=Navigation.Mode.None};
            // The slider stretches the handle to the row height; a negative height leaves a 52 px round knob.
            handle.sizeDelta = new Vector2(52,-20);
            return slider;
        }

        // Start screen (#29): the player picks a mode; each mode keeps its own save.
        static GameObject BuildStart(Transform canvas,out Button cove,out Button adventure,out Text coveAction)
        {
            var start = Full(canvas,"Start screen");
            start.gameObject.AddComponent<Image>().color = Tint("092439E6");
            Label(start,"Aqua Haven",0,262,900,78,Gold);
            Label(start,"Choose how to play",0,184,700,30);
            cove = ModeCard(start,"Cove mode","Cove",-290,Gold,
                "Cozy and endless. Raise your fish at your own pace; none is ever lost.",out coveAction);
            adventure = ModeCard(start,"Adventure mode","Adventure",290,Cream,
                "The Sunlit Cove story: guard your fish from Chomper and restore the reef.",out Text soon);
            soon.text = "New adventure";
            start.gameObject.SetActive(false);
            return start.gameObject;
        }

        static Button ModeCard(RectTransform parent,string name,string title,float x,string color,string about,
            out Text action)
        {
            var r = Box(parent,name,x,-70,540,340);
            var face = ButtonBox(r,color);
            Label(face,title,0,104,480,46,Dark);
            var text = Label(face,about,0,6,470,27,Dark);
            text.fontStyle = FontStyle.Normal;
            text.rectTransform.sizeDelta = new Vector2(470,100);
            action = Label(face,"New tank",0,-108,480,34,Dark);
            return r.GetComponent<Button>();
        }
    }
}
