using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Definicje 8 scen kursu Shader Graph. Każda scena pokazuje bez trybu Play:
    /// rząd gotowych grafów kolejnych etapów (Assets/Shadery/Rozwiazania), rozwiązanie,
    /// ćwiczenie dodatkowe i obiekt „Twoj_graf_tutaj” na graf ucznia.
    /// </summary>
    public static partial class SceneBuilder
    {
        public static readonly SceneDef[] Scenes =
        {
            new SceneDef("01_SG_Pierwszy_graf", S01),
            new SceneDef("02_SG_Tekstura_UV_czas", S02),
            new SceneDef("03_SG_Lit_i_Fresnel", S03),
            new SceneDef("04_SG_Animacja_wierzcholkow", S04),
            new SceneDef("05_SG_Rozpuszczanie", S05),
            new SceneDef("06_SG_Przezroczystosc_i_glebia", S06),
            new SceneDef("07_SG_Custom_Function_i_Keywords", S07),
            new SceneDef("08_SG_Skrypt_steruje_grafem", S08),
        };

        static void CreateSharedAssets()
        {
            UvGridTexture();
            NoiseTexture();
            VerticalGradientTexture();
        }

        const string GraphHint = "<b>Przewodnik</b> (menu Shadery): 1. Utwórz graf  2. Otwórz  3. Przypisz  4. Sprawdź";

        // =====================================================================
        //  Wspólny układ sceny: rząd etapów + „Twój graf” na końcu rzędu
        // =====================================================================

        class Row
        {
            public List<GameObject> stages = new List<GameObject>();
            public List<Material> materials = new List<Material>();
            public GameObject mine;
            public GameObject solution;
        }

        static string StageLabel(GraphStage st)
        {
            // "Etap 2 (rozwiązanie): Kolor × Jasnosc" → "Etap 2 (rozwiązanie)\nKolor × Jasnosc"
            int c = st.title.IndexOf(':');
            return c > 0 ? st.title.Substring(0, c) + "\n" + st.title.Substring(c + 1).Trim() : st.title;
        }

        /// <summary>
        /// Tworzy rząd obiektów: kolejne etapy (gotowe grafy) i na końcu „Twoj_graf_tutaj”.
        /// make(nazwa, pozycja, materiał) tworzy obiekt danego kształtu.
        /// </summary>
        static Row StageRow(Lesson l, float spacing, float y, float z, Func<string, Vector3, Material, GameObject> make,
                            Action<Material> setup = null, string[] hintProps = null, float signLine = 0.15f)
        {
            var row = new Row();
            var stages = l.graph.stages;
            int count = stages.Length + 1;
            float x0 = -(count - 1) * spacing * 0.5f;
            for (int i = 0; i < stages.Length; i++)
            {
                var st = stages[i];
                var mat = StageMat(st, setup);
                var go = make(st.ObjectName, new Vector3(x0 + i * spacing, y, z), mat);
                row.stages.Add(go);
                row.materials.Add(mat);
                if (st.solution) row.solution = go;
                Hint(go, st.title, st.what + "\nGraf: " + st.AssetPath, hintProps ?? new string[0]);
                Color col = st.solution ? new Color(0.55f, 1f, 0.55f) : st.exercise ? new Color(0.75f, 0.8f, 1f) : Color.white;
                var sign = SignAbove(go, StageLabel(st), signLine);
                sign.GetComponentInChildren<TextMesh>().color = col;
            }
            var mine = make(l.graph.placeholder, new Vector3(x0 + stages.Length * spacing, y, z),
                Mat("Lit_szary_twoj_graf", new Color(0.7f, 0.7f, 0.72f), 0.3f));
            Hint(mine, "Tu przypisz swój graf (" + l.graph.fileName + ")",
                "Przewodnik › „3. Przypisz graf do obiektu” (albo przeciągnij materiał grafu na ten obiekt).", hintProps ?? new string[0]);
            var ms = SignAbove(mine, "TWÓJ GRAF\n" + l.graph.fileName, signLine);
            ms.GetComponentInChildren<TextMesh>().color = ColTitle;
            row.mine = mine;
            s_Lesson.exerciseSpot = mine.transform.position + new Vector3(0f, 0f, -2f);
            LessonMaterials(row.materials.ToArray());
            return row;
        }

        static GameObject MakeBall(string n, Vector3 p, Material m, float d) => Ball(n, p, d, m);

        static Renderer[] PlayTargets(Row r)
        {
            var list = new List<Renderer> { R(r.mine) };
            if (r.solution != null) list.Add(R(r.solution));
            return list.ToArray();
        }

        // =====================================================================
        //  01 – pierwszy graf
        // =====================================================================
        static void S01()
        {
            var l = Lessons.All[0];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 2.4f, 0.8f, 0f, (n, p, m) => MakeBall(n, p, m, 1.4f), null, new[] { "_Kolor", "_Jasnosc" });
            Cam(new Vector3(0f, 2.6f, -7.6f), new Vector3(0f, 0.9f, 0f));
            Sign("<b>Krok 1</b>: pierwszy graf – kolor × jasność", new Vector3(0f, 3.1f, 2f), 0.26f, ColTitle);
            var d = PlayParams(PlayTargets(row), "Twój graf i rozwiązanie: _Jasnosc.",
                P("Jasnosc", "_Jasnosc", 0f, 3f, 0.1f));
            PlayAnimation(d, "_Jasnosc", 0.2f, 2f, 3f, false);
        }

        // =====================================================================
        //  02 – tekstura, UV, czas (tablice)
        // =====================================================================
        static void S02()
        {
            var l = Lessons.All[1];
            BeginLesson(l.scene, GraphHint);
            var tex = UvGridTexture();
            var row = StageRow(l, 2.4f, 1.3f, 0f,
                (n, p, m) => Prim(PrimitiveType.Quad, n, p, new Vector3(2.1f, 2.1f, 1f), m),
                m => { if (m.HasProperty("_Tekstura")) m.SetTexture("_Tekstura", tex); },
                new[] { "_Kafelki", "_Predkosc" });
            Cam(new Vector3(0f, 1.6f, -8.4f), new Vector3(0f, 1.3f, 0f));
            Sign("<b>Krok 2</b>: UV → tekstura → kafelki → ruch", new Vector3(0f, 3.4f, 1f), 0.26f, ColTitle);
            PlayParams(PlayTargets(row), "Twój graf i rozwiązanie: _Predkosc (x).",
                P("Predkosc x", "_Predkosc.r", -2f, 2f, 0.1f),
                P("Kafelki x", "_Kafelki.r", 1f, 8f, 0.5f, "0.0"));
        }

        // =====================================================================
        //  03 – Lit + Fresnel
        // =====================================================================
        static void S03()
        {
            var l = Lessons.All[2];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 2.4f, 0.8f, 0f, (n, p, m) => MakeBall(n, p, m, 1.4f), null, new[] { "_Moc", "_Gladkosc", "_KolorPoswiaty" });
            Cam(new Vector3(0f, 2.6f, -8.6f), new Vector3(0f, 0.9f, 0f));
            Sign("<b>Krok 3</b>: Lit (PBR) + Fresnel", new Vector3(0f, 3.1f, 2f), 0.26f, ColTitle);
            Spin(Sun.gameObject, 25f).spinning = false;
            PlayParams(PlayTargets(row), "LPM – obrót słońca.",
                P("Moc", "_Moc", 0.5f, 8f, 0.25f),
                P("Gladkosc", "_Gladkosc", 0f, 1f, 0.05f));
        }

        // =====================================================================
        //  04 – animacja wierzchołków
        // =====================================================================
        static void S04()
        {
            var l = Lessons.All[3];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 2.6f, 0.9f, 0f, (n, p, m) => MakeBall(n, p, m, 1.4f), null, new[] { "_Amplituda", "_Czestotliwosc", "_Predkosc" });
            Cam(new Vector3(0f, 2.6f, -7f), new Vector3(0f, 0.9f, 0f));
            Sign("<b>Krok 4</b>: Vertex › Position (włącz Always Refresh)", new Vector3(0f, 3.1f, 2f), 0.24f, ColTitle);
            var d = PlayParams(PlayTargets(row), "Twój graf i rozwiązanie.",
                P("Amplituda", "_Amplituda", 0f, 0.5f, 0.02f),
                P("Czestotliwosc", "_Czestotliwosc", 0f, 20f, 0.5f, "0.0"),
                P("Predkosc", "_Predkosc", 0f, 10f, 0.25f));
            PlayAnimation(d, "_Amplituda", 0f, 0.3f, 4f, false);
        }

        // =====================================================================
        //  05 – rozpuszczanie
        // =====================================================================
        static void S05()
        {
            var l = Lessons.All[4];
            BeginLesson(l.scene, GraphHint);
            var noise = NoiseTexture();
            var row = StageRow(l, 2.4f, 0.8f, 0f, (n, p, m) => MakeBall(n, p, m, 1.4f),
                m => { if (m.HasProperty("_Szum")) m.SetTexture("_Szum", noise); }, new[] { "_Postep", "_KolorKrawedzi" });
            Cam(new Vector3(0f, 2.5f, -7f), new Vector3(0f, 0.9f, 0f));
            Sign("<b>Krok 5</b>: szum → Alpha Clipping → krawędź", new Vector3(0f, 3.1f, 2f), 0.26f, ColTitle);
            var d = PlayParams(PlayTargets(row), "Spacja – animacja postępu.",
                P("Postep", "_Postep", 0f, 1f, 0.02f));
            PlayAnimation(d, "_Postep", 0f, 1f, 5f, true);
        }

        // =====================================================================
        //  06 – przezroczystość i głębia
        // =====================================================================
        static void S06()
        {
            var l = Lessons.All[5];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 3f, 0.55f, 0f, (n, p, m) =>
            {
                var go = MakeBall(n, p, m, 2.2f);
                go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                NoCollider(go);
                // sześcian wewnątrz – przecięcie widać także na nim
                Box("Szescian_" + n, p + new Vector3(-0.5f, -0.15f, 0.3f), Vector3.one * 0.7f, M_Teal, null, Quaternion.Euler(0f, 30f, 0f));
                return go;
            }, null, new[] { "_Szerokosc", "_Kolor" }, 0.14f);
            Cam(new Vector3(0f, 3.2f, -9.5f), new Vector3(0f, 0.6f, 0f));
            Sign("<b>Krok 6</b>: Transparent + Scene Depth (pole siłowe)", new Vector3(0f, 3.3f, 2.5f), 0.24f, ColTitle);
            PlayParams(PlayTargets(row), "Twój graf i rozwiązanie.",
                P("Szerokosc", "_Szerokosc", 0.01f, 2f, 0.05f));
        }

        // =====================================================================
        //  07 – Custom Function + Keyword (tablice)
        // =====================================================================
        static void S07()
        {
            var l = Lessons.All[6];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 2.4f, 1.3f, 0f,
                (n, p, m) => Prim(PrimitiveType.Quad, n, p, new Vector3(2.1f, 2.1f, 1f), m),
                m =>
                {
                    // rozwiązanie: włączony wariant kolorowy
                    if (m.HasProperty("_UZYJ_KOLOROW"))
                    {
                        m.SetFloat("_UZYJ_KOLOROW", 1f);
                        m.EnableKeyword("_UZYJ_KOLOROW");
                    }
                }, new[] { "_Skala", "_UZYJ_KOLOROW" });
            Cam(new Vector3(0f, 1.6f, -7.6f), new Vector3(0f, 1.3f, 0f));
            Sign("<b>Krok 7</b>: Custom Function + Keyword + Sub Graph", new Vector3(0f, 3.4f, 1f), 0.24f, ColTitle);
            PlayParams(PlayTargets(row), "Twój graf i rozwiązanie: _Skala.",
                P("Skala", "_Skala", 1f, 20f, 0.5f, "0.0"));
        }

        // =====================================================================
        //  08 – skrypt steruje grafem (platformy + kula)
        // =====================================================================
        static void S08()
        {
            var l = Lessons.All[7];
            BeginLesson(l.scene, GraphHint);
            var row = StageRow(l, 3.2f, 0.1f, 0.6f,
                (n, p, m) => Box(n, p, new Vector3(2.8f, 0.2f, 2.8f), m),
                null, new[] { "_Jasnosc", "_KolorPoswiaty" }, 0.15f);
            foreach (var go in row.stages)
                go.AddComponent<GraphPropertyDriver>().value = 1.5f;
            row.mine.AddComponent<GraphPropertyDriver>().value = 1.5f;

            var ball = Ball("Kula_sterujaca", new Vector3(-1.6f, 0.6f, 0.6f), 0.6f,
                UnlitMat("Kula_sterujaca", new Color(1f, 0.8f, 0.25f)));
            NoCollider(ball);
            ball.AddComponent<GlobalInteractor>().radius = 1.6f;
            Hint(ball, "Kula sterująca – Shader.SetGlobalVector", "Przesuń kulę (W) – grafy z właściwością globalną reagują bez trybu Play.");
            var mover = ball.AddComponent<PingPongMover>();
            mover.minX = -4.8f;
            mover.maxX = 4.8f;
            Cam(new Vector3(0f, 4.6f, -6.8f), new Vector3(0f, 0.2f, 0.6f));
            Sign("<b>Krok 8</b>: skrypt steruje grafem (zmienna globalna)", new Vector3(0f, 2.4f, 3.2f), 0.24f, ColTitle);
        }
    }
}
