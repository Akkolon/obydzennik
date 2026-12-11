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
            "Art/Loom", "Art/Characters", "Art/UI", "Art/Finale", "Audio/Music", "Audio/SFX", "Data/Levels",
            "Data/Dialogues", "Data/BeatMaps", "Prefabs/Stages", "Prefabs/UI", "Prefabs/Common", "Prefabs/Layouts",
            "Scenes/Sandbox", "Fonts"
        };

        private sealed class Spec
        {
            public Spec(string name, int width, int height, Color color, bool ellipse = false, SpriteAlignment pivot = SpriteAlignment.Center)
            {
                Name = name;
                Width = width;
                Height = height;
                Color = color;
                Ellipse = ellipse;
                Pivot = pivot;
            }

            public string Name { get; }
            public int Width { get; }
            public int Height { get; }
            public Color Color { get; }
            public bool Ellipse { get; }
            public SpriteAlignment Pivot { get; }
        }

        private static readonly Color Wood = new(0.55f, 0.37f, 0.22f);
        private static readonly Color Linen = new(0.93f, 0.87f, 0.72f);
        private static readonly Color Dirty = new(0.45f, 0.4f, 0.32f);
        private static readonly Color Red = new(0.75f, 0.12f, 0.12f);

        private static readonly Spec[] Specs =
        {
            new("hut_01_bg", 1080, 1920, new Color(0.36f, 0.25f, 0.17f)),
            new("clutter_cobweb_01", 200, 200, new Color(0.85f, 0.85f, 0.85f, 0.8f), true),
            new("clutter_cobweb_02", 160, 160, new Color(0.8f, 0.8f, 0.8f, 0.8f), true),
            new("clutter_pot", 140, 160, new Color(0.6f, 0.35f, 0.2f), true),
            new("clutter_broom", 80, 260, new Color(0.8f, 0.65f, 0.3f)),
            new("clutter_rag", 160, 100, new Color(0.5f, 0.5f, 0.6f)),
            new("clutter_bast_shoe", 150, 80, new Color(0.75f, 0.6f, 0.35f), true),
            new("clutter_bowl", 140, 70, new Color(0.65f, 0.45f, 0.3f), true),
            new("clutter_straw", 180, 60, new Color(0.9f, 0.8f, 0.4f)),
            new("furniture_chair", 220, 300, Wood, false, SpriteAlignment.BottomCenter),
            new("furniture_bench", 420, 160, Wood, false, SpriteAlignment.BottomCenter),
            new("furniture_chest", 300, 200, new Color(0.45f, 0.28f, 0.15f), false, SpriteAlignment.BottomCenter),
            new("basket_good", 360, 260, new Color(0.45f, 0.65f, 0.3f), false, SpriteAlignment.BottomCenter),
            new("basket_bad", 360, 260, new Color(0.4f, 0.3f, 0.25f), false, SpriteAlignment.BottomCenter),
            new("tow_good_01", 220, 300, Linen, true),
            new("tow_good_02", 220, 300, new Color(0.96f, 0.92f, 0.8f), true),
            new("tow_good_03", 220, 300, new Color(0.9f, 0.84f, 0.66f), true),
            new("tow_bad_01", 220, 300, Dirty, true),
            new("tow_bad_02", 220, 300, new Color(0.38f, 0.34f, 0.28f), true),
            new("tow_bad_03", 220, 300, new Color(0.5f, 0.42f, 0.25f), true),
            new("tow_closeup_tangled", 360, 1000, new Color(0.85f, 0.78f, 0.6f)),
            new("tow_closeup_smooth", 360, 1000, Linen),
            new("knot_1", 120, 120, new Color(0.55f, 0.45f, 0.3f), true),
            new("knot_2", 120, 120, new Color(0.7f, 0.6f, 0.45f), true),
            new("knot_3", 120, 120, new Color(0.82f, 0.75f, 0.6f), true),
            new("comb", 400, 120, Wood),
            new("thread", 24, 64, Linen, false, SpriteAlignment.TopCenter),
            new("spindle", 80, 260, Wood, false, SpriteAlignment.TopCenter),
            new("note_marker", 90, 90, new Color(1f, 0.85f, 0.3f), true),
            new("hit_line", 600, 16, Color.white),
            new("spool", 120, 420, Wood),
            new("winding_1", 140, 300, Linen),
            new("winding_2", 170, 320, Linen),
            new("winding_3", 200, 340, Linen),
            new("winding_4", 230, 360, Linen),
            new("loom_frame", 1000, 1300, new Color(0.5f, 0.33f, 0.2f, 0.6f)),
            new("beater", 1000, 40, Wood),
            new("shuttle", 220, 70, new Color(0.6f, 0.4f, 0.25f), true),
            new("cloth_row", 64, 16, Color.white),
            new("approach_ring", 200, 200, new Color(1f, 1f, 1f, 0.5f), true),
            new("village_gray", 1080, 1920, new Color(0.45f, 0.45f, 0.45f)),
            new("village_color", 1080, 1920, new Color(0.45f, 0.65f, 0.4f)),
            new("actor_villager", 120, 200, new Color(0.8f, 0.6f, 0.5f), false, SpriteAlignment.BottomCenter),
            new("actor_cow", 260, 160, new Color(0.6f, 0.45f, 0.35f), false, SpriteAlignment.BottomCenter),
            new("arch", 600, 700, Red),
            new("pointer_hand", 140, 140, new Color(1f, 0.9f, 0.8f), true, SpriteAlignment.TopLeft),
            new("mascot_chibi", 300, 300, new Color(0.6f, 0.75f, 0.95f), true),
            new("heroine_chibi", 300, 300, new Color(0.95f, 0.7f, 0.7f), true),
            new("mascot_full", 700, 1400, new Color(0.6f, 0.75f, 0.95f)),
            new("dust", 64, 64, new Color(0.8f, 0.75f, 0.65f, 0.7f), true),
            new("ui_panel", 128, 128, new Color(0.97f, 0.93f, 0.85f)),
            new("ui_button", 256, 96, Red),
            new("ui_star", 128, 128, new Color(1f, 0.8f, 0.2f), true),
            new("ui_node", 160, 160, new Color(0.9f, 0.8f, 0.5f), true),
            new("ui_node_locked", 160, 160, new Color(0.5f, 0.5f, 0.5f), true),
            new("ui_node_done", 160, 160, new Color(0.45f, 0.7f, 0.35f), true),
            new("map_bg", 1080, 3840, new Color(0.55f, 0.72f, 0.45f))
        };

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
            try
            {
                for (var i = 0; i < Specs.Length; i++)
                {
                    var spec = Specs[i];
                    EditorUtility.DisplayProgressBar("Placeholders", spec.Name, (float)i / Specs.Length);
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

            Debug.Log($"Сгенерировано плейсхолдеров: {Specs.Length} → {PlaceholderFolder}");
        }

        [MenuItem("Obydzennik/3. Create Default Data Assets", priority = 3)]
        public static void CreateDefaultAssets()
        {
            CreateFolders();

            var dialogue = CreateOrLoad<DialogueData>($"{Root}/Data/Dialogues/Intro_01.asset");
            if (dialogue.lines.Count == 0)
            {
                dialogue.lines.AddRange(new[]
                {
                    Line(Speaker.Narrator, Emotion.Worried, "В деревню пришла беда — хворь косит людей одного за другим."),
                    Line(Speaker.Mascot, Emotion.Neutral, "Не бойся. Я хранительница этих земель."),
                    Line(Speaker.Mascot, Emotion.Neutral, "Есть старый обряд — абыдзённік. Он отгоняет любую беду."),
                    Line(Speaker.Mascot, Emotion.Happy, "За одни сутки нужно спрясть нить, соткать полотно и поднести его."),
                    Line(Speaker.Mascot, Emotion.Happy, "Начнём с малого — приберёмся в хате. Я буду рядом!")
                });
                EditorUtility.SetDirty(dialogue);
            }

            var spinning = CreateOrLoad<BeatMap>($"{Root}/Data/BeatMaps/Spinning_01.asset");
            var weaving = CreateOrLoad<BeatMap>($"{Root}/Data/BeatMaps/Weaving_01.asset");
            weaving.normalPattern = new[] { 0f, 2f };
            weaving.easyPattern = new[] { 0f };
            weaving.densePattern = new[] { 0f, 1f, 2f, 3f };
            EditorUtility.SetDirty(weaving);

            var level = CreateOrLoad<LevelData>($"{Root}/Data/Levels/Level_01.asset");
            if (level.intro == null) level.intro = dialogue;
            if (level.spinningBeatMap == null) level.spinningBeatMap = spinning;
            if (level.weavingBeatMap == null) level.weavingBeatMap = weaving;
            if (level.hutBackground == null) level.hutBackground = LoadPlaceholder("hut_01_bg");
            if (level.villageGray == null) level.villageGray = LoadPlaceholder("village_gray");
            if (level.villageColor == null) level.villageColor = LoadPlaceholder("village_color");
            level.title = string.IsNullOrWhiteSpace(level.title) ? "Вёска Залессе" : level.title;
            EditorUtility.SetDirty(level);

            var catalog = CreateOrLoad<LevelCatalog>($"{Root}/Data/LevelCatalog.asset");
            if (catalog.Count == 0)
            {
                catalog.EditorSetLevels(new[] { level });
                EditorUtility.SetDirty(catalog);
            }

            var sounds = CreateOrLoad<SoundLibrary>($"{Root}/Audio/SoundLibrary.asset");
            sounds.EditorEnsureKeys(SfxKeys());

            AssetDatabase.SaveAssets();
            Selection.activeObject = level;
            Debug.Log("Созданы LevelData, LevelCatalog, DialogueData, BeatMap и SoundLibrary в Assets/_Project.");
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

        private static IEnumerable<string> SfxKeys() =>
            typeof(Sfx).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue());

        private static DialogueLine Line(Speaker speaker, Emotion emotion, string text) =>
            new() { speaker = speaker, emotion = emotion, text = text };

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

        private static Texture2D Draw(Spec spec)
        {
            var texture = new Texture2D(spec.Width, spec.Height, TextureFormat.RGBA32, false);
            var pixels = new Color32[spec.Width * spec.Height];
            var fill = (Color32)spec.Color;
            var border = (Color32)Color.Lerp(spec.Color, Color.black, 0.35f);
            var clear = new Color32(0, 0, 0, 0);
            var borderSize = Mathf.Max(2, Mathf.Min(spec.Width, spec.Height) / 24);
            var cx = (spec.Width - 1) * 0.5f;
            var cy = (spec.Height - 1) * 0.5f;

            for (var y = 0; y < spec.Height; y++)
            {
                for (var x = 0; x < spec.Width; x++)
                {
                    var index = y * spec.Width + x;
                    if (spec.Ellipse)
                    {
                        var nx = (x - cx) / (spec.Width * 0.5f);
                        var ny = (y - cy) / (spec.Height * 0.5f);
                        var d = nx * nx + ny * ny;
                        var inner = 1f - 2f * borderSize / Mathf.Min(spec.Width, spec.Height);
                        pixels[index] = d > 1f ? clear : d > inner * inner ? border : fill;
                        continue;
                    }

                    var edge = x < borderSize || y < borderSize || x >= spec.Width - borderSize || y >= spec.Height - borderSize;
                    pixels[index] = edge ? border : fill;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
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
