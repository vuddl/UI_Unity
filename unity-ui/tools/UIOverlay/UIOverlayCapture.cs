// UI Overlay Capture: chụp Game View ở nhiều độ phân giải và chồng ảnh demo để nghiệm thu UI.
// Cài: chép cả thư mục UIOverlay vào Assets/Editor/ của project.
// Dùng: vào Play, đưa màn về đúng trạng thái demo, rồi chạy menu Tools/UI Overlay/Capture
// (người dùng bấm, hoặc agent gọi qua Unity MCP execute_menu_item).
// Cấu hình (tùy chọn) đọc từ <project>/UIOverlay/request.json; không có thì lấy texture đang chọn trong Project làm demo.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class UIOverlayCapture
{
    [Serializable]
    public class Request
    {
        public string demo = "";      // đường dẫn ảnh demo, tính từ thư mục project hoặc tuyệt đối
        public string outDir = "";    // mặc định UIOverlay/<tên demo>
        public string sizes = "";     // "1080x1920,1536x2048,1080x2400"; trống thì chọn theo hướng của demo
        public float alpha = 0.5f;    // độ đậm của demo trong ảnh chồng
        public float threshold = 0.12f; // chênh màu (0..1) để tính là lệch trong ảnh khác biệt
    }

    const string RequestPath = "UIOverlay/request.json";
    static readonly Vector2Int[] Portrait = { new Vector2Int(1080, 1920), new Vector2Int(1536, 2048), new Vector2Int(1080, 2400) };
    static readonly Vector2Int[] Landscape = { new Vector2Int(1920, 1080), new Vector2Int(2048, 1536), new Vector2Int(2400, 1080) };

    [MenuItem("Tools/UI Overlay/Capture")]
    public static void Capture()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogError("[UIOverlay] Vào Play và đưa màn về đúng trạng thái demo trước khi chụp.");
            return;
        }

        var req = LoadRequest();
        if (req == null) return;

        var demo = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!demo.LoadImage(File.ReadAllBytes(req.demo)))
        {
            Debug.LogError("[UIOverlay] Không đọc được ảnh demo: " + req.demo);
            return;
        }

        var sizes = ParseSizes(req.sizes, demo);
        if (sizes == null) return;
        if (string.IsNullOrEmpty(req.outDir))
            req.outDir = Path.Combine("UIOverlay", Path.GetFileNameWithoutExtension(req.demo));
        Directory.CreateDirectory(req.outDir);

        var go = new GameObject("UIOverlayCaptureRunner") { hideFlags = HideFlags.HideAndDontSave };
        go.AddComponent<UIOverlayCaptureRunner>().StartCoroutine(Run(req, demo, sizes, go));
    }

    static Request LoadRequest()
    {
        var req = File.Exists(RequestPath) ? JsonUtility.FromJson<Request>(File.ReadAllText(RequestPath)) : new Request();
        if (string.IsNullOrEmpty(req.demo) && Selection.activeObject is Texture2D sel)
            req.demo = AssetDatabase.GetAssetPath(sel);
        if (string.IsNullOrEmpty(req.demo) || !File.Exists(req.demo))
        {
            Debug.LogError($"[UIOverlay] Chưa có ảnh demo. Ghi \"demo\" trong {RequestPath} hoặc chọn ảnh demo trong Project. Đang có: '{req.demo}'");
            return null;
        }
        req.alpha = Mathf.Clamp01(req.alpha);
        return req;
    }

    // Nền chuẩn luôn đứng đầu: 1080x1920 cho game dọc, 1920x1080 cho game ngang.
    static Vector2Int Base(Texture2D demo) => demo.height > demo.width ? Portrait[0] : Landscape[0];

    static List<Vector2Int> ParseSizes(string text, Texture2D demo)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<Vector2Int>(demo.height > demo.width ? Portrait : Landscape);
        var list = new List<Vector2Int> { Base(demo) };
        foreach (var part in text.Split(','))
        {
            var wh = part.Trim().ToLowerInvariant().Split('x');
            if (wh.Length != 2 || !int.TryParse(wh[0], out var w) || !int.TryParse(wh[1], out var h) || w <= 0 || h <= 0)
            {
                Debug.LogError("[UIOverlay] Sai định dạng kích thước: '" + part + "'. Dùng dạng 1080x1920.");
                return null;
            }
            if (!list.Contains(new Vector2Int(w, h))) list.Add(new Vector2Int(w, h));
        }
        return list;
    }

    static IEnumerator Run(Request req, Texture2D demo, List<Vector2Int> sizes, GameObject runner)
    {
        int originalIndex = GameViewSize.GetSelectedIndex();
        var report = new List<string>();
        try
        {
            foreach (var size in sizes)
            {
                if (!GameViewSize.Set(size.x, size.y))
                {
                    report.Add($"{size.x}x{size.y}: không đặt được kích thước Game View");
                    continue;
                }
                // Chờ Game View đổi kích thước và Canvas dựng lại bố cục.
                for (int i = 0; i < 60 && (Screen.width != size.x || Screen.height != size.y); i++) yield return null;
                for (int i = 0; i < 3; i++) yield return null;
                Canvas.ForceUpdateCanvases();
                yield return new WaitForEndOfFrame();

                var shot = ScreenCapture.CaptureScreenshotAsTexture();
                var name = $"{size.x}x{size.y}";
                var line = name;
                if (shot.width != size.x || shot.height != size.y)
                    line += $" (ảnh chụp ra {shot.width}x{shot.height}; mở rộng cửa sổ Game View hoặc để Scale = 1x)";
                Save(shot, Path.Combine(req.outDir, name + "_game.png"));

                // Chỉ chồng demo ở nền chuẩn; kích thước khác chỉ lưu ảnh chụp để xem tương quan các cụm.
                if (size != Base(demo)) line += ": chỉ lưu ảnh chụp, so tương quan các cụm với nền chuẩn";
                else if (Mathf.Abs((float)demo.width / demo.height - (float)size.x / size.y) > 0.01f)
                    line += $": demo {demo.width}x{demo.height} không cùng tỉ lệ nền chuẩn {name}, không chồng ảnh. Cần demo cắt đúng vùng game theo nền chuẩn.";
                else
                {
                    var mismatch = Compose(shot, demo, req, Path.Combine(req.outDir, name));
                    line += $": lệch {mismatch:P1} điểm ảnh, xem {name}_overlay.png và {name}_diff.png";
                }
                report.Add(line);
                UnityEngine.Object.Destroy(shot);
            }
        }
        finally
        {
            if (originalIndex >= 0) GameViewSize.SetIndex(originalIndex);
            UnityEngine.Object.Destroy(demo);
            UnityEngine.Object.Destroy(runner);
        }
        Debug.Log($"[UIOverlay] Xong, lưu tại {Path.GetFullPath(req.outDir)}\n" + string.Join("\n", report));
    }

    // Trả về tỉ lệ điểm ảnh lệch so với demo.
    static float Compose(Texture2D shot, Texture2D demo, Request req, string basePath)
    {
        int w = shot.width, h = shot.height;
        var game = shot.GetPixels32();
        var overlay = new Color32[game.Length];
        var diff = new Color32[game.Length];
        int bad = 0;
        for (int y = 0; y < h; y++)
        {
            float v = (y + 0.5f) / h;
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                Color g = game[i];
                Color d = demo.GetPixelBilinear((x + 0.5f) / w, v);
                d = Color.Lerp(Color.black, d, d.a); // demo trong suốt coi như nền đen
                overlay[i] = Color.Lerp(g, d, req.alpha);
                float delta = Mathf.Max(Mathf.Abs(g.r - d.r), Mathf.Abs(g.g - d.g), Mathf.Abs(g.b - d.b));
                float gray = g.grayscale * 0.4f;
                if (delta > req.threshold)
                {
                    bad++;
                    diff[i] = Color.Lerp(new Color(gray, gray, gray), Color.red, 0.75f);
                }
                else diff[i] = new Color(gray, gray, gray, 1f);
                overlay[i].a = diff[i].a = 255;
            }
        }
        Save(overlay, w, h, basePath + "_overlay.png");
        Save(diff, w, h, basePath + "_diff.png");
        return (float)bad / game.Length;
    }

    static void Save(Color32[] px, int w, int h, string path)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels32(px);
        Save(tex, path);
        UnityEngine.Object.Destroy(tex);
    }

    static void Save(Texture2D tex, string path) => File.WriteAllBytes(path, tex.EncodeToPNG());

    // Đặt kích thước Game View qua API nội bộ của Unity (không có API công khai).
    // shortcut: phụ thuộc tên lớp nội bộ GameViewSizes/GameView; Unity đổi tên thì sửa ở đây.
    static class GameViewSize
    {
        static readonly Assembly Ed = typeof(Editor).Assembly;
        static readonly Type GameViewType = Ed.GetType("UnityEditor.GameView");
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        static object Group()
        {
            var sizesType = Ed.GetType("UnityEditor.GameViewSizes");
            var instance = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            var groupType = sizesType.GetProperty("currentGroupType").GetValue(instance);
            return sizesType.GetMethod("GetGroup").Invoke(instance, new[] { groupType });
        }

        static int FindOrAdd(int w, int h)
        {
            var group = Group();
            var gType = group.GetType();
            int total = (int)gType.GetMethod("GetTotalCount").Invoke(group, null);
            var getSize = gType.GetMethod("GetGameViewSize");
            for (int i = 0; i < total; i++)
            {
                var s = getSize.Invoke(group, new object[] { i });
                var sType = s.GetType();
                if ((int)sType.GetProperty("width").GetValue(s) == w && (int)sType.GetProperty("height").GetValue(s) == h
                    && sType.GetProperty("sizeType").GetValue(s).ToString() == "FixedResolution")
                    return i;
            }
            var gvsType = Ed.GetType("UnityEditor.GameViewSize");
            var kindType = Ed.GetType("UnityEditor.GameViewSizeType");
            var size = gvsType.GetConstructor(new[] { kindType, typeof(int), typeof(int), typeof(string) })
                .Invoke(new[] { Enum.Parse(kindType, "FixedResolution"), w, h, $"UIOverlay {w}x{h}" });
            gType.GetMethod("AddCustomSize").Invoke(group, new[] { size });
            return total;
        }

        public static bool Set(int w, int h)
        {
            try { return SetIndex(FindOrAdd(w, h)); }
            catch (Exception e) { Debug.LogError("[UIOverlay] Không đặt được kích thước Game View: " + e); return false; }
        }

        public static bool SetIndex(int index)
        {
            var gv = EditorWindow.GetWindow(GameViewType);
            var callback = GameViewType.GetMethod("SizeSelectionCallback", All);
            if (callback != null) callback.Invoke(gv, new object[] { index, null });
            else GameViewType.GetProperty("selectedSizeIndex", All).SetValue(gv, index);
            gv.Repaint();
            return true;
        }

        public static int GetSelectedIndex()
        {
            try
            {
                var gv = EditorWindow.GetWindow(GameViewType);
                return (int)GameViewType.GetProperty("selectedSizeIndex", All).GetValue(gv);
            }
            catch { return -1; }
        }
    }
}
