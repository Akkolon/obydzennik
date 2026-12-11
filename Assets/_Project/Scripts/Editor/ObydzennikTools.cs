using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Obydzennik.EditorTools
{
    public static class ObydzennikTools
    {
        private const string Root = "Assets/_Project";
        private const string PlaceholderFolder = Root + "/Art/Placeholders";

        private static readonly string[] Folders =
        {
            "Art/Placeholders", "Art/Common", "Art/Hut", "Art/Tow", "Art/Comb", "Art/Spinning", "Art/Spool",
            "Art/Loom", "Art/Characters", "Art/Heroine", "Art/UI", "Art/Finale", "Audio/Music", "Audio/SFX",
            "Data/Levels", "Data/Dialogues", "Data/BeatMaps", "Data/Wardrobe", "Prefabs/Stages", "Prefabs/UI",
            "Prefabs/Common", "Prefabs/Layouts", "Scenes/Sandbox", "Fonts", "Resources/Localization"
        };

        private enum Shape
        {
            Rect,
            Ellipse,
            Spiky,
            Diamond,
            Cross,
            Ring,
            Triangle,
            Trapezoid
        }

        private sealed class Part
        {
            public Shape Shape;
            public float X, Y, W, H;
            public Color Color;
            public float A = 0.5f;
            public float B = 1f;
            public int N = 8;
            public bool Outline = true;
        }

        private sealed class Spec
        {
            public string Name;
            public int Width;
            public int Height;
            public SpriteAlignment Pivot;
            public Part[] Parts;
        }

        private static readonly Color Wood = new(0.55f, 0.37f, 0.22f);
        private static readonly Color Linen = new(0.93f, 0.87f, 0.72f);
        private static readonly Color Dirty = new(0.45f, 0.4f, 0.32f);
        private static readonly Color Red = new(0.72f, 0.13f, 0.11f);
        private static readonly Color Green = new(0.38f, 0.5f, 0.28f);
        private static readonly Color Black = new(0.11f, 0.11f, 0.1f);
        private static readonly Color Skin = new(0.96f, 0.82f, 0.68f);
        private static readonly Color Gold = new(0.92f, 0.76f, 0.4f);

        private static Part P(Shape shape, float x, float y, float w, float h, Color color, float a = 0.5f, float b = 1f, bool outline = true, int n = 8) =>
            new() { Shape = shape, X = x, Y = y, W = w, H = h, Color = color, A = a, B = b, Outline = outline, N = n };

        private static Spec S(string name, int width, int height, Color color, Shape shape = Shape.Rect, SpriteAlignment pivot = SpriteAlignment.Center, float a = 0.5f, float b = 1f) =>
            new() { Name = name, Width = width, Height = height, Pivot = pivot, Parts = new[] { P(shape, 0f, 0f, 1f, 1f, color, a, b) } };

        private static Spec C(string name, int width, int height, SpriteAlignment pivot, params Part[] parts) =>
            new() { Name = name, Width = width, Height = height, Pivot = pivot, Parts = parts };

        private static readonly Color[] HairColors = { new(0.72f, 0.47f, 0.2f), new(0.93f, 0.8f, 0.45f), new(0.2f, 0.14f, 0.12f) };
        private static readonly Color[] EyeColors = { new(0.4f, 0.26f, 0.16f), new(0.3f, 0.5f, 0.85f), new(0.3f, 0.65f, 0.4f) };
        private static readonly Color[] TopColors = { Color.white, Red, Green };
        private static readonly Color[] BottomColors = { Black, Red, new(0.2f, 0.3f, 0.6f) };

        private static IEnumerable<Spec> BuildSpecs()
        {
            yield return S("hut_01_bg", 1080, 1920, new Color(0.36f, 0.25f, 0.17f));
            yield return S("clutter_cobweb_01", 200, 200, new Color(0.85f, 0.85f, 0.85f, 0.8f), Shape.Ellipse);
            yield return S("clutter_cobweb_02", 160, 160, new Color(0.8f, 0.8f, 0.8f, 0.8f), Shape.Ellipse);
            yield return S("clutter_pot", 140, 160, new Color(0.6f, 0.35f, 0.2f), Shape.Ellipse);
            yield return S("clutter_broom", 80, 260, new Color(0.8f, 0.65f, 0.3f));
            yield return S("clutter_rag", 160, 100, new Color(0.5f, 0.5f, 0.6f));
            yield return S("clutter_bast_shoe", 150, 80, new Color(0.75f, 0.6f, 0.35f), Shape.Ellipse);
            yield return S("clutter_bowl", 140, 70, new Color(0.65f, 0.45f, 0.3f), Shape.Ellipse);
            yield return S("clutter_straw", 180, 60, new Color(0.9f, 0.8f, 0.4f));
            yield return S("furniture_chair", 220, 300, Wood, pivot: SpriteAlignment.BottomCenter);
            yield return S("furniture_bench", 420, 160, Wood, pivot: SpriteAlignment.BottomCenter);
            yield return S("furniture_chest", 300, 200, new Color(0.45f, 0.28f, 0.15f), pivot: SpriteAlignment.BottomCenter);

            yield return C("basket_good", 360, 260, SpriteAlignment.BottomCenter,
                P(Shape.Trapezoid, 0f, 0f, 1f, 1f, Gold, 0.72f, 1f),
                P(Shape.Rect, 0f, 0.86f, 1f, 0.14f, Green),
                P(Shape.Ring, 0.36f, 0.22f, 0.28f, 0.4f, Color.white, 0.6f, 1f, false));
            yield return C("basket_bad", 360, 260, SpriteAlignment.BottomCenter,
                P(Shape.Trapezoid, 0f, 0f, 1f, 1f, new Color(0.62f, 0.5f, 0.38f), 0.72f, 1f),
                P(Shape.Rect, 0f, 0.86f, 1f, 0.14f, Red),
                P(Shape.Cross, 0.38f, 0.22f, 0.24f, 0.4f, Color.white, 0.3f, 1f, false));

            yield return S("tow_good_01", 220, 300, Linen, Shape.Ellipse);
            yield return S("tow_good_02", 220, 300, new Color(0.96f, 0.92f, 0.8f), Shape.Ellipse);
            yield return S("tow_good_03", 220, 300, new Color(0.9f, 0.84f, 0.66f), Shape.Ellipse);
            yield return S("tow_bad_01", 220, 300, Dirty, Shape.Spiky, a: 0.55f);
            yield return S("tow_bad_02", 220, 300, new Color(0.38f, 0.34f, 0.28f), Shape.Spiky, a: 0.5f);
            yield return S("tow_bad_03", 220, 300, new Color(0.5f, 0.42f, 0.25f), Shape.Spiky, a: 0.6f);
            yield return S("tow_closeup_tangled", 360, 1000, new Color(0.85f, 0.78f, 0.6f));
            yield return S("tow_closeup_smooth", 360, 1000, Linen);
            yield return S("knot_1", 120, 120, new Color(0.55f, 0.45f, 0.3f), Shape.Ellipse);
            yield return S("knot_2", 120, 120, new Color(0.7f, 0.6f, 0.45f), Shape.Ellipse);
            yield return S("knot_3", 120, 120, new Color(0.82f, 0.75f, 0.6f), Shape.Ellipse);
            yield return S("comb", 400, 120, Wood);
            yield return S("thread", 24, 64, Linen, pivot: SpriteAlignment.TopCenter);
            yield return S("spindle", 80, 260, Wood, pivot: SpriteAlignment.TopCenter);
            yield return S("note_marker", 90, 90, new Color(1f, 0.85f, 0.3f), Shape.Ellipse);
            yield return S("hit_line", 600, 16, Color.white);
            yield return C("beat_flash", 256, 256, SpriteAlignment.Center, P(Shape.Ring, 0f, 0f, 1f, 1f, new Color(1f, 1f, 1f, 0.9f), 0.8f, 1f, false));
            yield return S("spool", 120, 420, Wood);
            yield return S("winding_1", 140, 300, Linen);
            yield return S("winding_2", 170, 320, Linen);
            yield return S("winding_3", 200, 340, Linen);
            yield return S("winding_4", 230, 360, Linen);
            yield return C("warn_marker", 160, 160, SpriteAlignment.Center,
                P(Shape.Triangle, 0f, 0f, 1f, 1f, new Color(1f, 0.8f, 0.2f)),
                P(Shape.Rect, 0.45f, 0.2f, 0.1f, 0.35f, Black, 0.5f, 1f, false),
                P(Shape.Ellipse, 0.44f, 0.08f, 0.12f, 0.1f, Black, 0.5f, 1f, false));
            yield return S("loom_frame", 1000, 1300, new Color(0.5f, 0.33f, 0.2f, 0.6f));
            yield return S("beater", 1000, 40, Wood);
            yield return S("shuttle", 220, 70, new Color(0.6f, 0.4f, 0.25f), Shape.Ellipse);
            yield return S("cloth_row", 64, 16, Color.white);
            yield return S("approach_ring", 200, 200, new Color(1f, 1f, 1f, 0.5f), Shape.Ellipse);
            yield return S("village_gray", 1080, 1920, new Color(0.45f, 0.45f, 0.45f));
            yield return S("village_color", 1080, 1920, new Color(0.45f, 0.65f, 0.4f));
            yield return S("actor_villager", 120, 200, new Color(0.8f, 0.6f, 0.5f), pivot: SpriteAlignment.BottomCenter);
            yield return S("actor_cow", 260, 160, new Color(0.6f, 0.45f, 0.35f), pivot: SpriteAlignment.BottomCenter);
            yield return S("arch", 600, 700, Red);
            yield return S("well", 260, 260, new Color(0.55f, 0.55f, 0.58f), pivot: SpriteAlignment.BottomCenter);
            yield return S("raindrop", 32, 64, new Color(0.45f, 0.65f, 0.95f), Shape.Ellipse);
            yield return C("cloth_spread", 1080, 240, SpriteAlignment.Center,
                P(Shape.Rect, 0f, 0f, 1f, 1f, Color.white),
                P(Shape.Rect, 0f, 0.08f, 1f, 0.14f, Red, 0.5f, 1f, false),
                P(Shape.Rect, 0f, 0.78f, 1f, 0.14f, Red, 0.5f, 1f, false));
            yield return S("pointer_hand", 140, 140, new Color(1f, 0.9f, 0.8f, 0.7f), Shape.Ellipse, SpriteAlignment.TopLeft);
            yield return S("mascot_chibi", 300, 300, new Color(0.6f, 0.75f, 0.95f), Shape.Ellipse);
            yield return S("heroine_chibi", 300, 300, new Color(0.95f, 0.7f, 0.7f), Shape.Ellipse);
            yield return S("mascot_full", 700, 1400, new Color(0.6f, 0.75f, 0.95f));
            yield return S("dust", 64, 64, new Color(0.8f, 0.75f, 0.65f, 0.7f), Shape.Ellipse);

            yield return S("ui_panel", 128, 128, new Color(0.97f, 0.93f, 0.85f));
            yield return S("ui_button", 256, 96, Red);
            yield return S("ui_node", 160, 160, new Color(0.9f, 0.8f, 0.5f), Shape.Ellipse);
            yield return S("ui_node_locked", 160, 160, new Color(0.5f, 0.5f, 0.5f), Shape.Ellipse);
            yield return S("ui_node_done", 160, 160, new Color(0.45f, 0.7f, 0.35f), Shape.Ellipse);
            yield return S("map_bg", 1080, 3840, new Color(0.55f, 0.72f, 0.45f));
            yield return C("ui_yarn", 128, 128, SpriteAlignment.Center,
                P(Shape.Ellipse, 0f, 0f, 1f, 1f, Red),
                P(Shape.Ring, 0.2f, 0.2f, 0.6f, 0.6f, Color.white, 0.8f, 1f, false));
            yield return C("ui_pause", 128, 128, SpriteAlignment.Center,
                P(Shape.Rect, 0.26f, 0.2f, 0.18f, 0.6f, Black, 0.5f, 1f, false),
                P(Shape.Rect, 0.56f, 0.2f, 0.18f, 0.6f, Black, 0.5f, 1f, false));
            yield return C("ui_gear", 128, 128, SpriteAlignment.Center,
                P(Shape.Spiky, 0.05f, 0.05f, 0.9f, 0.9f, Black, 0.78f, 1f, false, 10),
                P(Shape.Ellipse, 0.35f, 0.35f, 0.3f, 0.3f, Color.white, 0.5f, 1f, false));
            yield return C("ui_tile_tow", 64, 64, SpriteAlignment.Center, P(Shape.Ellipse, 0f, 0f, 1f, 1f, Red));
            yield return C("ui_hand_tilt", 160, 160, SpriteAlignment.Center, P(Shape.Rect, 0.3f, 0.1f, 0.4f, 0.8f, Black));
            yield return C("ui_hand_swipe", 160, 160, SpriteAlignment.Center,
                P(Shape.Rect, 0.1f, 0.42f, 0.8f, 0.16f, Black),
                P(Shape.Triangle, 0.7f, 0.3f, 0.2f, 0.4f, Black, 0.5f, 1f, false));

            for (var i = 0; i < 6; i++)
            {
                var accent = i % 2 == 0 ? Red : Black;
                yield return C($"towel_piece_{i + 1:00}", 160, 160, SpriteAlignment.Center,
                    P(Shape.Rect, 0f, 0f, 1f, 1f, Color.white),
                    P(Shape.Diamond, 0.2f, 0.2f, 0.6f, 0.6f, accent, 0.5f, 1f, false),
                    P(Shape.Diamond, 0.38f, 0.38f, 0.24f, 0.24f, Color.white, 0.5f, 1f, false));
            }

            yield return C("heroine_body", 300, 450, SpriteAlignment.Center,
                P(Shape.Rect, 0.42f, 0.5f, 0.16f, 0.12f, Skin),
                P(Shape.Ellipse, 0.2f, 0.58f, 0.6f, 0.38f, Skin));

            for (var i = 0; i < 3; i++)
            {
                var hair = HairColors[i];
                var parts = new List<Part> { P(Shape.Ellipse, 0.16f, 0.74f, 0.68f, 0.24f, hair) };
                if (i == 1)
                {
                    parts.Add(P(Shape.Rect, 0.14f, 0.4f, 0.12f, 0.45f, hair));
                    parts.Add(P(Shape.Rect, 0.74f, 0.4f, 0.12f, 0.45f, hair));
                }

                if (i == 2) parts.Add(P(Shape.Ellipse, 0.4f, 0.9f, 0.2f, 0.1f, hair));
                yield return C($"hair_{i + 1:00}", 300, 450, SpriteAlignment.Center, parts.ToArray());
                yield return S($"icon_hair_{i + 1:00}", 128, 128, hair, Shape.Ellipse);
            }

            yield return C("eyes", 300, 450, SpriteAlignment.Center,
                P(Shape.Ellipse, 0.34f, 0.7f, 0.08f, 0.055f, Color.white, 0.5f, 1f, false),
                P(Shape.Ellipse, 0.58f, 0.7f, 0.08f, 0.055f, Color.white, 0.5f, 1f, false));
            yield return S("icon_eyes", 128, 128, Color.white, Shape.Ellipse);

            for (var i = 0; i < 3; i++)
            {
                yield return C($"top_{i + 1:00}", 300, 450, SpriteAlignment.Center, P(Shape.Trapezoid, 0.27f, 0.28f, 0.46f, 0.28f, TopColors[i], 1f, 0.75f));
                yield return S($"icon_top_{i + 1:00}", 128, 128, TopColors[i], Shape.Trapezoid, a: 1f, b: 0.7f);
                yield return C($"bottom_{i + 1:00}", 300, 450, SpriteAlignment.Center, P(Shape.Trapezoid, 0.18f, 0f, 0.64f, 0.3f, BottomColors[i], 1f, 0.75f));
                yield return S($"icon_bottom_{i + 1:00}", 128, 128, BottomColors[i], Shape.Trapezoid, a: 1f, b: 0.7f);
            }
        }

        [MenuItem("Obydzennik/1. Create Folder Structure", priority = 1)]
        public static void CreateFolders()
        {
            foreach (var folder in Folders) EnsureFolder($"{Root}/{folder}");
            AssetDatabase.Refresh();
        }

        [MenuItem("Obydzennik/2. Generate Placeholder Sprites", priority = 2)]
        public static void GeneratePlaceholders()
        {
            CreateFolders();
            var specs = BuildSpecs().ToList();
            try
            {
                for (var i = 0; i < specs.Count; i++)
                {
                    var spec = specs[i];
                    EditorUtility.DisplayProgressBar("Placeholders", spec.Name, (float)i / specs.Count);
                    var path = $"{PlaceholderFolder}/{spec.Name}.png";
                    File.WriteAllBytes(path, Draw(spec).EncodeToPNG());
                    AssetDatabase.ImportAsset(path);
                    ConfigureSprite(path, spec.Pivot);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            Debug.Log($"Сгенерировано плейсхолдеров: {specs.Count} → {PlaceholderFolder}");
        }

        [MenuItem("Obydzennik/3. Create Default Data Assets", priority = 3)]
        public static void CreateDefaultAssets()
        {
            CreateFolders();

            var intro = EnsureDialogue("Intro_01", new[]
            {
                Line(Speaker.Narrator, Emotion.Worried, "intro.1"),
                Line(Speaker.Mascot, Emotion.Neutral, "intro.2"),
                Line(Speaker.Mascot, Emotion.Neutral, "intro.3"),
                Line(Speaker.Mascot, Emotion.Happy, "intro.4"),
                Line(Speaker.Mascot, Emotion.Happy, "intro.5")
            });
            var cattle = EnsureDialogue("Story_Cattle", new[]
            {
                Line(Speaker.Narrator, Emotion.Worried, "story.cattle.1"),
                Line(Speaker.Mascot, Emotion.Neutral, "story.cattle.2")
            });
            var drought = EnsureDialogue("Story_Drought", new[]
            {
                Line(Speaker.Narrator, Emotion.Worried, "story.drought.1"),
                Line(Speaker.Mascot, Emotion.Neutral, "story.drought.2")
            });

            var spinning = CreateOrLoad<BeatMap>($"{Root}/Data/BeatMaps/Spinning_01.asset");
            var weaving = CreateOrLoad<BeatMap>($"{Root}/Data/BeatMaps/Weaving_01.asset");
            weaving.normalPattern = new[] { 0f, 2f };
            weaving.easyPattern = new[] { 0f };
            weaving.densePattern = new[] { 0f, 1f, 2f, 3f };
            EditorUtility.SetDirty(weaving);

            var levels = new[]
            {
                EnsureLevel("Level_01", DisasterType.Sickness, "village.zalesse", intro, spinning, weaving,
                    "fact.one_day", "fact.together", "fact.flax", "fact.red"),
                EnsureLevel("Level_02", DisasterType.CattlePlague, "village.luzhki", cattle, spinning, weaving,
                    "fact.comb", "fact.loom", "fact.towel_life", "fact.bobbin"),
                EnsureLevel("Level_03", DisasterType.Drought, "village.krynitsa", drought, spinning, weaving,
                    "fact.spindle", "fact.women", "fact.flax", "fact.one_day")
            };

            var catalog = CreateOrLoad<LevelCatalog>($"{Root}/Data/LevelCatalog.asset");
            if (catalog.Count == 0)
            {
                catalog.EditorSetLevels(levels);
                EditorUtility.SetDirty(catalog);
            }

            EnsureWardrobe();

            var sounds = CreateOrLoad<SoundLibrary>($"{Root}/Audio/SoundLibrary.asset");
            sounds.EditorEnsureKeys(SfxKeys());

            AssetDatabase.SaveAssets();
            Selection.activeObject = catalog;
            Debug.Log("Созданы LevelData ×3, LevelCatalog, DialogueData ×3, BeatMap, WardrobeCatalog и SoundLibrary в Assets/_Project.");
        }

        [MenuItem("Obydzennik/4. Check Localization", priority = 4)]
        public static void CheckLocalization()
        {
            Loc.Reload();
            var table = Loc.Table;
            var problems = 0;

            foreach (var pair in table)
            {
                for (var i = 0; i < pair.Value.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(pair.Value[i])) continue;
                    Debug.LogWarning($"Localization: у ключа '{pair.Key}' нет перевода ({(Language)i})");
                    problems++;
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:DialogueData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var data = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
                foreach (var line in data.lines.Where(line => !Loc.Has(line.key)))
                {
                    Debug.LogError($"Localization: ключа '{line.key}' из {path} нет в таблице");
                    problems++;
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:LevelData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var data = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                var keys = data.factKeys.Append(data.titleKey).Where(key => !Loc.Has(key));
                foreach (var key in keys)
                {
                    Debug.LogError($"Localization: ключа '{key}' из {path} нет в таблице");
                    problems++;
                }
            }

            Debug.Log(problems == 0 ? $"Localization: всё в порядке, ключей: {table.Count}" : $"Localization: найдено проблем: {problems}");
        }

        [MenuItem("Obydzennik/Skip Current Stage _F8", priority = 20)]
        public static void SkipStage()
        {
            if (!Application.isPlaying) return;
            var controller = Object.FindAnyObjectByType<StageController>();
            if (controller == null || controller.CurrentStage == null) return;
            controller.CurrentStage.DebugSkip();
        }

        [MenuItem("Obydzennik/Reset Save", priority = 21)]
        public static void ResetSave()
        {
            SaveSystem.ResetAll();
            Debug.Log("Сохранения сброшены.");
        }

        [MenuItem("Obydzennik/Add 100 Yarn", priority = 22)]
        public static void AddYarn()
        {
            SaveSystem.AddYarn(100);
            Debug.Log($"Клубков: {SaveSystem.Yarn}");
        }

        private static DialogueData EnsureDialogue(string name, DialogueLine[] lines)
        {
            var dialogue = CreateOrLoad<DialogueData>($"{Root}/Data/Dialogues/{name}.asset");
            if (dialogue.lines.Count == lines.Length && dialogue.lines.All(l => !string.IsNullOrWhiteSpace(l.key))) return dialogue;
            dialogue.lines.Clear();
            dialogue.lines.AddRange(lines);
            EditorUtility.SetDirty(dialogue);
            return dialogue;
        }

        private static LevelData EnsureLevel(string name, DisasterType disaster, string titleKey, DialogueData intro, BeatMap spinning, BeatMap weaving, params string[] facts)
        {
            var level = CreateOrLoad<LevelData>($"{Root}/Data/Levels/{name}.asset");
            level.disaster = disaster;
            level.titleKey = titleKey;
            level.factKeys = facts;
            if (level.intro == null || level.intro.lines.Any(l => string.IsNullOrWhiteSpace(l.key))) level.intro = intro;
            if (level.spinningBeatMap == null) level.spinningBeatMap = spinning;
            if (level.weavingBeatMap == null) level.weavingBeatMap = weaving;
            if (level.hutBackground == null) level.hutBackground = LoadPlaceholder("hut_01_bg");
            if (level.villageGray == null) level.villageGray = LoadPlaceholder("village_gray");
            if (level.villageColor == null) level.villageColor = LoadPlaceholder("village_color");
            EditorUtility.SetDirty(level);
            return level;
        }

        private static void EnsureWardrobe()
        {
            var catalog = CreateOrLoad<WardrobeCatalog>($"{Root}/Data/Wardrobe/WardrobeCatalog.asset");
            if (catalog.Items.Count > 0) return;

            var items = new List<WardrobeItem>();
            for (var i = 0; i < 3; i++)
            {
                items.Add(Item($"hair_{i + 1:00}", WardrobeSlot.Hair, $"hair_{i + 1:00}", $"icon_hair_{i + 1:00}", Color.white, i == 0 ? 0 : 40, i == 0));
                items.Add(Item($"eyes_{i + 1:00}", WardrobeSlot.Eyes, "eyes", "icon_eyes", EyeColors[i], 0, i == 0));
                items.Add(Item($"top_{i + 1:00}", WardrobeSlot.Top, $"top_{i + 1:00}", $"icon_top_{i + 1:00}", Color.white, i == 0 ? 0 : 60, i == 0));
                items.Add(Item($"bottom_{i + 1:00}", WardrobeSlot.Bottom, $"bottom_{i + 1:00}", $"icon_bottom_{i + 1:00}", Color.white, i == 0 ? 0 : 60, i == 0));
            }

            catalog.EditorSetItems(items);
            EditorUtility.SetDirty(catalog);
        }

        private static WardrobeItem Item(string id, WardrobeSlot slot, string sprite, string icon, Color tint, int price, bool isDefault) =>
            new()
            {
                id = id,
                slot = slot,
                sprite = LoadPlaceholder(sprite),
                icon = LoadPlaceholder(icon),
                tint = tint,
                price = price,
                isDefault = isDefault
            };

        private static IEnumerable<string> SfxKeys() =>
            typeof(Sfx).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue());

        private static DialogueLine Line(Speaker speaker, Emotion emotion, string key) =>
            new() { speaker = speaker, emotion = emotion, key = key };

        private static Sprite LoadPlaceholder(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderFolder}/{name}.png");

        private static T CreateOrLoad<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static bool Inside(Part part, float u, float v)
        {
            var dx = (u - 0.5f) * 2f;
            var dy = (v - 0.5f) * 2f;
            switch (part.Shape)
            {
                case Shape.Ellipse:
                    return dx * dx + dy * dy <= 1f;
                case Shape.Diamond:
                    return Mathf.Abs(u - 0.5f) + Mathf.Abs(v - 0.5f) <= 0.5f;
                case Shape.Triangle:
                    return v <= 1f - Mathf.Abs(2f * u - 1f);
                case Shape.Trapezoid:
                    return Mathf.Abs(u - 0.5f) <= 0.5f * Mathf.Lerp(part.A, part.B, v);
                case Shape.Cross:
                    return Mathf.Abs(u - v) <= part.A * 0.5f || Mathf.Abs(u + v - 1f) <= part.A * 0.5f;
                case Shape.Ring:
                    var ring = Mathf.Sqrt(dx * dx + dy * dy);
                    return ring <= 1f && ring >= part.A;
                case Shape.Spiky:
                    var radius = Mathf.Sqrt(dx * dx + dy * dy);
                    var t = Mathf.Repeat(Mathf.Atan2(dy, dx) / (2f * Mathf.PI) * part.N, 1f);
                    return radius <= Mathf.Lerp(part.A, 1f, 1f - Mathf.Abs(2f * t - 1f));
                default:
                    return true;
            }
        }

        private static Texture2D Draw(Spec spec)
        {
            var pixels = new Color32[spec.Width * spec.Height];
            foreach (var part in spec.Parts) DrawPart(pixels, spec.Width, spec.Height, part);
            var texture = new Texture2D(spec.Width, spec.Height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        private static void DrawPart(Color32[] pixels, int width, int height, Part part)
        {
            var x0 = Mathf.RoundToInt(part.X * width);
            var y0 = Mathf.RoundToInt(part.Y * height);
            var pw = Mathf.Max(1, Mathf.RoundToInt(part.W * width));
            var ph = Mathf.Max(1, Mathf.RoundToInt(part.H * height));
            var fill = (Color32)part.Color;
            var border = (Color32)Color.Lerp(part.Color, Color.black, 0.45f);
            border.a = fill.a;
            var borderSize = part.Outline ? Mathf.Max(2, Mathf.Min(pw, ph) / 24) : 0;
            var insetU = (float)borderSize / pw;
            var insetV = (float)borderSize / ph;

            for (var y = 0; y < ph; y++)
            {
                for (var x = 0; x < pw; x++)
                {
                    var px = x0 + x;
                    var py = y0 + y;
                    if (px < 0 || py < 0 || px >= width || py >= height) continue;
                    var u = (x + 0.5f) / pw;
                    var v = (y + 0.5f) / ph;
                    if (!Inside(part, u, v)) continue;
                    var inner = borderSize == 0 ||
                                Inside(part, (u - insetU) / (1f - 2f * insetU), (v - insetV) / (1f - 2f * insetV)) &&
                                u > insetU && u < 1f - insetU && v > insetV && v < 1f - insetV;
                    pixels[py * width + px] = inner ? fill : border;
                }
            }
        }

        private static void ConfigureSprite(string path, SpriteAlignment pivot)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
    }
}
