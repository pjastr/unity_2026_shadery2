using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Lekcje Shader Graph (kroki 17–24): tworzenie i otwieranie grafu ucznia, tworzenie materiału
    /// i przypisanie go do obiektu "Twoj_graf_tutaj" oraz automatyczne sprawdzanie grafu
    /// (właściwości po Reference, HDR, słowa kluczowe, przezroczystość) – wszystko w trybie edycji.
    /// </summary>
    public static class ShaderGraphTools
    {
        public struct CheckResult
        {
            public GraphCheck check;
            public bool ok;
            public bool manual;
            public string detail;
        }

        // ------------------------------------------------------------ wyszukiwanie

        public static Renderer Placeholder(GraphTask task)
        {
            var go = GameObject.Find(task.placeholder);
            return go != null ? go.GetComponent<Renderer>() : null;
        }

        static bool IsGraph(Shader sh) => sh != null && AssetDatabase.GetAssetPath(sh).EndsWith(".shadergraph");

        /// <summary>Graf ucznia: przypisany do obiektu w scenie, a gdy go brak – plik o proponowanej nazwie.</summary>
        public static Shader FindGraph(GraphTask task)
        {
            var r = Placeholder(task);
            if (r != null && r.sharedMaterial != null && IsGraph(r.sharedMaterial.shader))
                return r.sharedMaterial.shader;
            return FindGraphByName(task.fileName);
        }

        static Shader FindGraphByName(string fileName)
        {
            foreach (var guid in AssetDatabase.FindAssets(fileName))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (p.EndsWith(".shadergraph") && Path.GetFileNameWithoutExtension(p) == fileName)
                    return AssetDatabase.LoadAssetAtPath<Shader>(p);
            }
            return null;
        }

        static string NewestGraphPath()
        {
            return AssetDatabase.FindAssets("t:Shader", new[] { "Assets" })
                .Select(g => AssetDatabase.GUIDToAssetPath(g))
                .Where(p => p.EndsWith(".shadergraph"))
                .OrderByDescending(p => File.GetLastWriteTimeUtc(p))
                .FirstOrDefault();
        }

        // ------------------------------------------------------------ akcje

        /// <summary>Tworzy nowy graf URP (Lit / Unlit) w Assets/Shadery/Moje – Unity prosi o nazwę.</summary>
        public static void CreateGraph(GraphTask task)
        {
            SceneBuilder.EnsureFolder(SceneBuilder.MyDir);
            var folder = AssetDatabase.LoadAssetAtPath<Object>(SceneBuilder.MyDir);
            Selection.activeObject = folder;
            EditorGUIUtility.PingObject(folder);
            EditorUtility.FocusProjectWindow();

            string kind = task.lit ? "Lit" : "Unlit";
            string[] menus =
            {
                $"Assets/Create/Shader Graph/URP/{kind} Shader Graph",
                $"Assets/Create/Shader Graph/URP/{kind}",
                $"Assets/Create/Rendering/Shader Graph/URP/{kind} Shader Graph",
            };
            foreach (var m in menus)
            {
                if (EditorApplication.ExecuteMenuItem(m))
                {
                    Debug.Log($"[Shadery] Utworzono nowy graf ({kind}). Wpisz nazwę {task.fileName} w oknie Project i naciśnij Enter.");
                    return;
                }
            }
            EditorUtility.DisplayDialog("Shader Graph",
                $"Nie udało się wywołać polecenia tworzenia grafu.\n\nUtwórz graf ręcznie: okno Project, folder Assets/Shadery/Moje › prawy przycisk › " +
                $"Create › Shader Graph › URP › {kind} Shader Graph, nazwa {task.fileName}.", "OK");
        }

        public static void OpenGraph(GraphTask task)
        {
            var sh = FindGraph(task);
            if (sh == null)
            {
                string newest = NewestGraphPath();
                if (newest != null) sh = AssetDatabase.LoadAssetAtPath<Shader>(newest);
            }
            if (sh == null)
            {
                EditorUtility.DisplayDialog("Shader Graph", "Nie znaleziono grafu – najpierw „1. Utwórz graf”.", "OK");
                return;
            }
            EditorGUIUtility.PingObject(sh);
            AssetDatabase.OpenAsset(sh);
        }

        /// <summary>
        /// Tworzy materiał z grafu i przypisuje go do obiektu "Twoj_graf_tutaj".
        /// Graf: zaznaczony w Project, plik o proponowanej nazwie albo ostatnio zapisany graf.
        /// </summary>
        public static void AssignGraph(GraphTask task)
        {
            Shader sh = Selection.activeObject as Shader;
            if (!IsGraph(sh)) sh = FindGraphByName(task.fileName);
            if (sh == null)
            {
                string newest = NewestGraphPath();
                if (newest != null) sh = AssetDatabase.LoadAssetAtPath<Shader>(newest);
            }
            var r = Placeholder(task);
            if (sh == null || r == null)
            {
                EditorUtility.DisplayDialog("Shader Graph",
                    sh == null ? "Nie znaleziono grafu. Utwórz go („1. Utwórz graf”) i zapisz (Save Asset)."
                               : $"W scenie nie ma obiektu „{task.placeholder}” – otwórz scenę tej lekcji.", "OK");
                return;
            }

            SceneBuilder.EnsureFolder(SceneBuilder.MyDir);
            string graphName = Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(sh));
            string matPath = $"{SceneBuilder.MyDir}/{graphName}_Material.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(sh) { name = graphName + "_Material" };
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else if (mat.shader != sh)
            {
                mat.shader = sh;
            }
            FillDefaultTextures(mat);
            EditorUtility.SetDirty(mat);

            Undo.RecordObject(r, "Przypisz graf");
            r.sharedMaterial = mat;
            EditorSceneManager.MarkSceneDirty(r.gameObject.scene);
            Selection.activeGameObject = r.gameObject;
            Debug.Log($"[Shadery] Materiał {matPath} (graf {graphName}) przypisany do {r.name}.");
        }

        /// <summary>Puste tekstury materiału: "Szum…" → Textures/Szum, inne → Textures/UV_siatka.</summary>
        public static void FillDefaultTextures(Material mat)
        {
            var sh = mat.shader;
            for (int i = 0; i < sh.GetPropertyCount(); i++)
            {
                if (sh.GetPropertyType(i) != ShaderPropertyType.Texture) continue;
                string n = sh.GetPropertyName(i);
                if (n.StartsWith("unity_") || mat.GetTexture(n) != null) continue;
                string file = n.ToLowerInvariant().Contains("szum") || n.ToLowerInvariant().Contains("noise") ? "Szum" : "UV_siatka";
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{SceneBuilder.TexDir}/{file}.png");
                if (tex != null) mat.SetTexture(n, tex);
            }
        }

        // ------------------------------------------------------------ sprawdzanie

        static string ManualKey(GraphTask task, int i) => $"Shadery2.Graph.{task.fileName}.{i}";

        public static bool GetManual(GraphTask task, int i) => EditorPrefs.GetBool(ManualKey(task, i), false);
        public static void SetManual(GraphTask task, int i, bool v) => EditorPrefs.SetBool(ManualKey(task, i), v);

        static readonly Dictionary<string, KeyValuePair<double, List<CheckResult>>> s_Cache =
            new Dictionary<string, KeyValuePair<double, List<CheckResult>>>();

        /// <summary>Wyniki sprawdzenia (pamiętane przez 1 s – okna odświeżają się często).</summary>
        public static List<CheckResult> Evaluate(GraphTask task, bool force = false)
        {
            double now = EditorApplication.timeSinceStartup;
            if (!force && s_Cache.TryGetValue(task.fileName, out var c) && now - c.Key < 1.0)
                return c.Value;
            var res = EvaluateNow(task);
            s_Cache[task.fileName] = new KeyValuePair<double, List<CheckResult>>(now, res);
            return res;
        }

        static List<CheckResult> EvaluateNow(GraphTask task)
        {
            var list = new List<CheckResult>();
            var sh = FindGraph(task);
            var r = Placeholder(task);
            for (int i = 0; i < task.checks.Length; i++)
            {
                var chk = task.checks[i];
                var res = new CheckResult { check = chk };
                switch (chk.kind)
                {
                    case GraphCheckKind.Assigned:
                        res.ok = r != null && r.sharedMaterial != null && IsGraph(r.sharedMaterial.shader);
                        res.detail = r == null ? "brak obiektu w scenie (otwórz scenę lekcji)"
                            : res.ok ? r.sharedMaterial.shader.name : "obiekt ma inny materiał";
                        break;
                    case GraphCheckKind.Property:
                        res.ok = CheckProperty(sh, chk.name, chk.propertyType, out res.detail);
                        break;
                    case GraphCheckKind.HdrColor:
                        res.ok = CheckProperty(sh, chk.name, "Color", out res.detail);
                        if (res.ok)
                        {
                            int idx = sh.FindPropertyIndex(chk.name);
                            res.ok = (sh.GetPropertyFlags(idx) & ShaderPropertyFlags.HDR) != 0;
                            res.detail = res.ok ? "HDR" : "kolor bez trybu HDR";
                        }
                        break;
                    case GraphCheckKind.Keyword:
                        res.ok = sh != null && sh.keywordSpace.keywordNames.Any(k => k.ToUpperInvariant().Contains(chk.name));
                        res.detail = sh == null ? "brak grafu" : res.ok ? "jest" : "brak słowa kluczowego";
                        break;
                    case GraphCheckKind.Transparent:
                        res.ok = sh != null && sh.renderQueue >= 2900;
                        res.detail = sh == null ? "brak grafu" : "kolejka " + sh.renderQueue;
                        break;
                    default:
                        res.manual = true;
                        res.ok = GetManual(task, i);
                        break;
                }
                if (sh != null && ShaderUtil.ShaderHasError(sh) && !res.manual && chk.kind != GraphCheckKind.Assigned)
                {
                    res.ok = false;
                    res.detail = "graf ma błąd kompilacji (Console)";
                }
                list.Add(res);
            }
            return list;
        }

        static bool CheckProperty(Shader sh, string reference, string type, out string detail)
        {
            if (sh == null)
            {
                detail = "brak grafu";
                return false;
            }
            int i = sh.FindPropertyIndex(reference);
            if (i < 0)
            {
                detail = "brak właściwości " + reference + " (sprawdź Reference i Save Asset)";
                return false;
            }
            var t = sh.GetPropertyType(i);
            bool ok;
            if (type == "Color") ok = t == ShaderPropertyType.Color;
            else if (type == "Float") ok = t == ShaderPropertyType.Float || t == ShaderPropertyType.Range || t == ShaderPropertyType.Int;
            else if (type == "Vector") ok = t == ShaderPropertyType.Vector;
            else if (type == "Texture") ok = t == ShaderPropertyType.Texture;
            else ok = true;
            detail = ok ? reference + " (" + t + ")" : "typ " + t + ", oczekiwano " + type;
            return ok;
        }

        // ------------------------------------------------------------ GUI (okno Przewodnik)

        static GUIStyle s_Small;

        public static void DrawSection(Lesson l, bool sceneOpen)
        {
            var task = l.graph;
            if (task == null) return;
            if (s_Small == null) s_Small = new GUIStyle(EditorStyles.miniLabel) { wordWrap = true, richText = true };

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField($"Twój graf: {task.fileName} ({(task.lit ? "Lit" : "Unlit")} Shader Graph)", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("1. Utwórz graf", GUILayout.Height(24)))
                    EditorApplication.delayCall += () => CreateGraph(task);
                if (GUILayout.Button("2. Otwórz graf", GUILayout.Height(24)))
                    OpenGraph(task);
                GUI.enabled = sceneOpen;
                if (GUILayout.Button("3. Przypisz graf do obiektu", GUILayout.Height(24)))
                    EditorApplication.delayCall += () => AssignGraph(task);
                GUI.enabled = true;
                if (GUILayout.Button("4. Sprawdź", GUILayout.Height(24)))
                    Evaluate(task, true);
            }

            var results = Evaluate(task);
            int done = results.Count(x => x.ok);
            EditorGUILayout.LabelField($"Sprawdzenie: {done}/{results.Count}" + (done == results.Count ? "  – gotowe ✔" : ""), EditorStyles.miniBoldLabel);
            for (int i = 0; i < results.Count; i++)
            {
                var res = results[i];
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (res.manual)
                    {
                        bool v = EditorGUILayout.Toggle(res.ok, GUILayout.Width(18));
                        if (v != res.ok)
                        {
                            SetManual(task, i, v);
                            Evaluate(task, true);
                        }
                    }
                    else
                    {
                        var c = GUI.color;
                        GUI.color = res.ok ? new Color(0.5f, 0.9f, 0.5f) : new Color(1f, 0.55f, 0.5f);
                        GUILayout.Label(res.ok ? "✔" : "✘", GUILayout.Width(18));
                        GUI.color = c;
                    }
                    string text = res.check.label + (res.manual ? "  <i>(sprawdź sam)</i>" : "  <i>– " + res.detail + "</i>");
                    if (!res.ok && !string.IsNullOrEmpty(res.check.hint))
                        text += "\n<color=#8fc8ff>" + res.check.hint + "</color>";
                    EditorGUILayout.LabelField(text, s_Small);
                }
            }
            EditorGUILayout.HelpBox("Kroki 1–3 działają w trybie edycji. Po każdej zmianie w grafie kliknij Save Asset – sprawdzenie odświeża się samo.", MessageType.None);

            DrawStages(task);
        }

        // ------------------------------------------------------------ etapy i rozwiązanie

        static readonly Dictionary<string, bool> s_ShowConnections = new Dictionary<string, bool>();

        public static Shader LoadStage(GraphStage st) => AssetDatabase.LoadAssetAtPath<Shader>(st.AssetPath);

        public static void OpenStage(GraphStage st)
        {
            var sh = LoadStage(st);
            if (sh == null)
            {
                EditorUtility.DisplayDialog("Shader Graph", "Brak pliku " + st.AssetPath, "OK");
                return;
            }
            EditorGUIUtility.PingObject(sh);
            AssetDatabase.OpenAsset(sh);
        }

        public static void SelectStageObject(GraphStage st)
        {
            var go = GameObject.Find(st.ObjectName);
            if (go == null) return;
            Selection.activeGameObject = go;
            var r = go.GetComponent<Renderer>();
            if (r != null && SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.Frame(r.bounds, false);
        }

        /// <summary>Kopia rozwiązania do Assets/Shadery/Moje – do własnych zmian (oryginał zostaje nietknięty).</summary>
        public static void CopySolution(GraphTask task)
        {
            var st = task.Solution;
            if (st == null) return;
            SceneBuilder.EnsureFolder(SceneBuilder.MyDir);
            string dst = AssetDatabase.GenerateUniqueAssetPath($"{SceneBuilder.MyDir}/{task.fileName}_z_rozwiazania.shadergraph");
            if (!AssetDatabase.CopyAsset(st.AssetPath, dst))
            {
                EditorUtility.DisplayDialog("Shader Graph", "Nie udało się skopiować " + st.AssetPath, "OK");
                return;
            }
            AssetDatabase.ImportAsset(dst);
            var sh = AssetDatabase.LoadAssetAtPath<Shader>(dst);
            Selection.activeObject = sh;
            EditorGUIUtility.PingObject(sh);
            Debug.Log("[Shadery] Skopiowano rozwiązanie do " + dst + " – „3. Przypisz graf do obiektu” użyje zaznaczonego grafu.");
        }

        static void DrawStages(GraphTask task)
        {
            if (task.stages == null || task.stages.Length == 0) return;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Etapy – gotowe grafy (widoczne w scenie od lewej)", EditorStyles.boldLabel);
            foreach (var st in task.stages)
            {
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        var c = GUI.color;
                        if (st.solution) GUI.color = new Color(0.6f, 1f, 0.6f);
                        else if (st.exercise) GUI.color = new Color(0.75f, 0.85f, 1f);
                        EditorGUILayout.LabelField(st.title, EditorStyles.boldLabel);
                        GUI.color = c;
                        if (GUILayout.Button("Otwórz graf", GUILayout.Width(95))) OpenStage(st);
                        if (GUILayout.Button("Pokaż w scenie", GUILayout.Width(105))) SelectStageObject(st);
                    }
                    EditorGUILayout.LabelField(st.what, s_Small);
                    string key = st.file;
                    s_ShowConnections.TryGetValue(key, out bool show);
                    bool nshow = EditorGUILayout.Foldout(show, $"Połączenia ({st.connections.Length}) – co z czego");
                    if (nshow != show) s_ShowConnections[key] = nshow;
                    if (nshow)
                        for (int i = 0; i < st.connections.Length; i++)
                            EditorGUILayout.LabelField($"{i + 1}. {st.connections[i]}", s_Small);
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = task.Solution != null;
                if (GUILayout.Button("Otwórz rozwiązanie", GUILayout.Height(22)))
                    OpenStage(task.Solution);
                if (GUILayout.Button("Kopiuj rozwiązanie do „Moje”", GUILayout.Height(22)))
                    EditorApplication.delayCall += () => CopySolution(task);
                GUI.enabled = true;
            }
        }
    }
}
