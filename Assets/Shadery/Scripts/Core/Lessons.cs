namespace Shadery
{
    /// <summary>Jeden krok kursu: scena, schemat, instrukcja krok po kroku, podpowiedzi, ćwiczenie i graf do zbudowania.</summary>
    public class Lesson
    {
        public string scene;      // nazwa pliku sceny (bez .unity)
        public string title;
        public string summary;    // krótki opis (panel opisu w grze, panel w oknie Scene)
        public string[] shaders = new string[0];  // (w tym projekcie brak shaderów HLSL)
        public string code;       // schemat grafu
        public string[] steps;    // co zrobić w edytorze – krok po kroku
        public string[] hints;    // podpowiedzi odsłaniane po kolei
        public string exercise;   // zadanie do samodzielnego wykonania
        public GraphTask graph;   // graf do zbudowania, etapy, rozwiązanie i automatyczne sprawdzenie
    }

    /// <summary>
    /// Treść kursu Shader Graph – jedno źródło dla panelu opisu (HUD), panelu w oknie Scene
    /// i okna Shadery > Przewodnik krok po kroku.
    /// Oznaczenia w instrukcjach:  „Węzeł › wyjście → Węzeł › wejście” = przeciągnij od portu wyjścia do portu wejścia.
    /// </summary>
    public static class Lessons
    {
        public static Lesson Find(string sceneName)
        {
            foreach (var l in All)
                if (l.scene == sceneName)
                    return l;
            return null;
        }

        public static int IndexOf(string sceneName)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].scene == sceneName)
                    return i;
            return -1;
        }

        public static readonly Lesson[] All =
        {
            // ------------------------------------------------------------------ 1
            new Lesson
            {
                scene = "01_SG_Pierwszy_graf",
                title = "Krok 1 – interfejs Shader Graph i pierwszy graf (Unlit, kolor)",
                summary =
                    "Shader Graph – shader budowany z węzłów (część URP, bez dodatkowych pakietów).\n" +
                    "• <b>Blackboard</b> (lewo) – właściwości materiału; <b>Graph Inspector</b> (prawo) – ustawienia,\n" +
                    "• <b>Master Stack</b> – wyjścia shadera: Vertex (pozycja) i Fragment (kolor, alfa…),\n" +
                    "• węzły łączy się przeciągając od portu wyjścia (prawa strona węzła) do portu wejścia (lewa).\n" +
                    "W scenie: etapy budowy (gotowe grafy) → rozwiązanie → ćwiczenie → <b>Twój graf</b>.",
                code =
                    "Blackboard:  Kolor (Color)                 Reference _Kolor\n" +
                    "             Jasnosc (Float, Slider 0–3)   Reference _Jasnosc\n\n" +
                    "Kolor › Out ────┐\n" +
                    "                ├─► Multiply ─► Fragment › Base Color\n" +
                    "Jasnosc › Out ──┘   (A, B)",
                steps = new[]
                {
                    "Obejrzyj rząd obiektów w scenie: każdy ma inny etap budowy grafu (podpis nad obiektem). W Przewodniku, w sekcji „Etapy”, przycisk „Otwórz” pokazuje graf danego etapu z notatką i listą połączeń.",
                    "Kliknij „1. Utwórz graf”. W oknie Project pojawi się nowy plik w Assets/Shadery/Moje – wpisz nazwę SG_01_Kolor i Enter. (Ręcznie: Project › prawy przycisk › Create › Shader Graph › URP › Unlit Shader Graph.)",
                    "Kliknij „2. Otwórz graf”. Okno Shader Graph: lewo – Blackboard (lista właściwości), prawo – Graph Inspector (zakładki Node Settings i Graph Settings), środek – Master Stack z blokami Vertex i Fragment. Jeśli panelu brak – przyciski Blackboard / Graph Inspector na pasku okna.",
                    "Blackboard › „+” › Color. Nazwa: Kolor. W Graph Inspector › Node Settings sprawdź Reference = _Kolor, Default = pomarańczowy.",
                    "Blackboard › „+” › Float. Nazwa: Jasnosc. Node Settings: Mode = Slider, Min 0, Max 3, Default 1.",
                    "Przeciągnij myszą Kolor i Jasnosc z Blackboard na pusty obszar grafu – powstaną dwa węzły właściwości (mają jedno wyjście Out).",
                    "Utwórz węzeł Multiply: Spacja nad pustym miejscem (albo prawy przycisk › Create Node), wpisz „Multiply” › Enter. Znajdziesz go też w kategorii Math › Basic.",
                    "Połącz: Kolor › Out → Multiply › A; Jasnosc › Out → Multiply › B; Multiply › Out → Fragment › Base Color.",
                    "Kliknij Save Asset (lewy górny róg okna grafu). W Unity: „3. Przypisz graf do obiektu” – kula „Twoj_graf_tutaj” dostaje materiał z Twojego grafu. Zmieniaj Kolor i Jasnosc w Inspektorze materiału.",
                    "Kliknij „4. Sprawdź”. Gdy coś nie przechodzi – czytaj podpowiedź pod punktem albo porównaj z „Otwórz rozwiązanie”.",
                },
                hints = new[]
                {
                    "Port wyjścia jest po prawej stronie węzła, port wejścia po lewej. Przeciągnięcie z portu w puste miejsce otwiera wyszukiwarkę i od razu łączy nowy węzeł.",
                    "Reference (np. _Jasnosc) to nazwa dla skryptów: material.SetFloat(\"_Jasnosc\", 2). Nazwa wyświetlana (Jasnosc) może się różnić.",
                    "Zmiany w grafie są widoczne w scenie dopiero po Save Asset (gwiazdka * w tytule okna = niezapisane).",
                    "Każdy węzeł ma podgląd wyniku (strzałka w dół na węźle) – to najszybszy sposób sprawdzenia, co węzeł liczy.",
                },
                exercise = "Pulsowanie jasności: Time › Sine Time → Remap (In Min Max −1, 1; Out Min Max 0.5, 1) → drugi Multiply z wynikiem Kolor × Jasnosc → Base Color. Rozwiązanie: etap „Ćwiczenie”.",
                graph = new GraphTask
                {
                    fileName = "SG_01_Kolor",
                    lit = false,
                    stages = GraphSolutions.L01,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Kolor", "Color", "Właściwość Kolor (Color, Reference _Kolor)", "Blackboard › + › Color, nazwa Kolor; Reference musi być _Kolor."),
                        GraphCheck.Prop("_Jasnosc", "Float", "Właściwość Jasnosc (Float, Reference _Jasnosc)", "Blackboard › + › Float, nazwa Jasnosc."),
                        GraphCheck.Manual("Kolor × Jasnosc podłączone do Base Color", "Multiply: A ← Kolor › Out, B ← Jasnosc › Out; Multiply › Out → Fragment › Base Color."),
                    },
                },
            },

            // ------------------------------------------------------------------ 2
            new Lesson
            {
                scene = "02_SG_Tekstura_UV_czas",
                title = "Krok 2 – tekstura, współrzędne UV i czas",
                summary =
                    "Tekstura w grafie:\n" +
                    "• <b>UV</b> – współrzędne tekstury zapisane w siatce (czerwony = U, zielony = V),\n" +
                    "• <b>Sample Texture 2D</b> – odczyt koloru tekstury w punkcie UV,\n" +
                    "• <b>Tiling And Offset</b> – powtarzanie (Tiling) i przesunięcie (Offset) UV,\n" +
                    "• <b>Time</b> × prędkość → Offset – tekstura płynie (taśma, woda, lawa).\n" +
                    "Etapy: UV → tekstura → kafelki → ruch.",
                code =
                    "Blackboard: Tekstura (Texture2D) _Tekstura   Kafelki (Vector2) _Kafelki   Predkosc (Vector2) _Predkosc\n\n" +
                    "Time › Time ─► Multiply (A) ◄─ (B) Predkosc\n" +
                    "                  └─► Tiling And Offset › Offset\n" +
                    "Kafelki ─────────► Tiling And Offset › Tiling\n" +
                    "Tiling And Offset › Out ─► Sample Texture 2D › UV\n" +
                    "Tekstura ────────────────► Sample Texture 2D › Texture\n" +
                    "Sample Texture 2D › RGBA ─► Fragment › Base Color",
                steps = new[]
                {
                    "Obejrzyj tablice w scenie od lewej: UV jako kolor → tekstura → kafelki → przesuwanie (włącz Always Refresh w panelu, żeby zobaczyć ruch bez trybu Play).",
                    "„1. Utwórz graf” (Unlit), nazwa SG_02_Tekstura; „2. Otwórz graf”.",
                    "Blackboard: „+” › Texture2D „Tekstura” (Node Settings › Default: Textures/UV_siatka); „+” › Vector2 „Kafelki” (Default 3, 1); „+” › Vector2 „Predkosc” (Default 0.5, 0).",
                    "Etap 1 (dla zrozumienia): węzeł UV (kategoria Input › Geometry) › Out → Fragment › Base Color. Zapisz i zobacz kolory UV na obiekcie. Potem usuń to połączenie.",
                    "Etap 2: węzeł Sample Texture 2D (Input › Texture). Połącz Tekstura › Out → Sample Texture 2D › Texture oraz Sample Texture 2D › RGBA → Fragment › Base Color.",
                    "Etap 3: węzeł Tiling And Offset (kategoria UV). Kafelki › Out → Tiling And Offset › Tiling; Tiling And Offset › Out → Sample Texture 2D › UV.",
                    "Etap 4: węzeł Time (Input › Basic) i Multiply. Time › Time → Multiply › A; Predkosc › Out → Multiply › B; Multiply › Out → Tiling And Offset › Offset.",
                    "Save Asset, „3. Przypisz graf do obiektu” (tablica „Twój graf”), „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Wyjścia Sample Texture 2D: RGBA (kolor z alfą) oraz osobno R, G, B, A – pojedyncze kanały przydają się jako maski.",
                    "Gdy wejście UV węzła Sample Texture 2D jest wolne, używane jest UV0 siatki (jak węzeł UV).",
                    "Time ma wyjścia: Time (sekundy), Sine Time, Cosine Time, Delta Time, Smooth Delta.",
                },
                exercise = "Druga warstwa: ta sama tekstura z innym Kafelki i ujemną prędkością, obie warstwy połączone Multiply.",
                graph = new GraphTask
                {
                    fileName = "SG_02_Tekstura",
                    lit = false,
                    stages = GraphSolutions.L02,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Tekstura", "Texture", "Właściwość Tekstura (Texture2D)", "Blackboard › + › Texture2D, nazwa Tekstura."),
                        GraphCheck.Prop("_Kafelki", "Vector", "Właściwość Kafelki (Vector2)", "Blackboard › + › Vector2, nazwa Kafelki."),
                        GraphCheck.Prop("_Predkosc", "Vector", "Właściwość Predkosc (Vector2)", "Blackboard › + › Vector2, nazwa Predkosc."),
                        GraphCheck.Manual("Tekstura przesuwa się w czasie (Always Refresh)", "Time › Time × Predkosc → Tiling And Offset › Offset."),
                    },
                },
            },

            // ------------------------------------------------------------------ 3
            new Lesson
            {
                scene = "03_SG_Lit_i_Fresnel",
                title = "Krok 3 – Lit Shader Graph (PBR) i efekt Fresnela",
                summary =
                    "<b>Lit Shader Graph</b> – oświetlenie PBR URP liczy się samo (cienie, światła, mgła, odbicia):\n" +
                    "• Fragment: Base Color, Metallic, Smoothness, Normal, Emission, Ambient Occlusion,\n" +
                    "• <b>Fresnel Effect</b> – jasność na krawędziach sylwetki: (1 − N·V)^Power,\n" +
                    "• kolor <b>HDR</b> w Emission – świecenie niezależne od świateł.\n" +
                    "Etapy: kolor PBR → Fresnel → kolor poświaty → (ćwiczenie) tylko od strony światła.",
                code =
                    "KolorBazowy › Out ───────────────────────► Fragment › Base Color\n" +
                    "Gladkosc › Out ──────────────────────────► Fragment › Smoothness\n" +
                    "Moc › Out ─► Fresnel Effect › Power\n" +
                    "Fresnel Effect › Out ─► Multiply (A) ◄─ (B) KolorPoswiaty (HDR)\n" +
                    "Multiply › Out ─────────────────────────► Fragment › Emission",
                steps = new[]
                {
                    "Obejrzyj etapy w scenie i obróć Directional Light (narzędzie Rotate, klawisz E) – oświetlenie działa bez trybu Play.",
                    "„1. Utwórz graf” – Lit Shader Graph, nazwa SG_03_Fresnel; „2. Otwórz graf”. Master Stack ma teraz więcej bloków (Metallic, Smoothness, Emission…).",
                    "Blackboard: KolorBazowy (Color), Gladkosc (Float, Slider 0–1, Default 0.6), KolorPoswiaty (Color; Node Settings › Mode = HDR), Moc (Float, Slider 0.5–8, Default 3).",
                    "Etap 1: KolorBazowy › Out → Fragment › Base Color; Gladkosc › Out → Fragment › Smoothness.",
                    "Etap 2: węzeł Fresnel Effect (Math › Vector). Moc › Out → Fresnel Effect › Power; Fresnel Effect › Out → Fragment › Emission (biała poświata). Wejścia Normal i View Dir zostaw puste – domyślnie normalna i kierunek kamery.",
                    "Etap 3: węzeł Multiply. Fresnel Effect › Out → Multiply › A; KolorPoswiaty › Out → Multiply › B; Multiply › Out → Fragment › Emission (zastępuje poprzednie połączenie).",
                    "Save Asset, „3. Przypisz graf do obiektu”, zmieniaj Moc w Inspektorze materiału, „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Do wejścia można podłączyć tylko jedno połączenie – nowe zastępuje stare.",
                    "Brakujący blok Master Stack (np. Specular, Alpha): prawy przycisk na stosie › Add Block Node.",
                    "Graph Settings › Workflow Mode: Metallic lub Specular – jak w materiale URP Lit.",
                },
                exercise = "Poświata tylko od strony światła: Dot Product(Normal Vector (World), Main Light Direction) → Saturate → Multiply z Fresnelem. Rozwiązanie: etap „Ćwiczenie”.",
                graph = new GraphTask
                {
                    fileName = "SG_03_Fresnel",
                    lit = true,
                    stages = GraphSolutions.L03,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_KolorBazowy", "Color", "Właściwość KolorBazowy (Color)", "Blackboard › + › Color, nazwa KolorBazowy."),
                        GraphCheck.Prop("_Gladkosc", "Float", "Właściwość Gladkosc (Float)", "Blackboard › + › Float, nazwa Gladkosc."),
                        GraphCheck.Hdr("_KolorPoswiaty", "KolorPoswiaty (Color, HDR)"),
                        GraphCheck.Prop("_Moc", "Float", "Właściwość Moc (Float)", "Blackboard › + › Float, nazwa Moc."),
                        GraphCheck.Manual("Fresnel × KolorPoswiaty → Emission", "Fresnel Effect › Out → Multiply › A, KolorPoswiaty › Out → Multiply › B, Multiply › Out → Emission."),
                    },
                },
            },

            // ------------------------------------------------------------------ 4
            new Lesson
            {
                scene = "04_SG_Animacja_wierzcholkow",
                title = "Krok 4 – animacja wierzchołków (Vertex › Position)",
                summary =
                    "Blok <b>Vertex › Position</b> przesuwa wierzchołki siatki (na GPU):\n" +
                    "• fala: sin(Position.y · Czestotliwosc + Time · Predkosc),\n" +
                    "• przesunięcie = fala · Amplituda · <b>Normal Vector</b> (wzdłuż normalnej),\n" +
                    "• nowa pozycja = <b>Position</b> + przesunięcie (przestrzeń Object!).\n" +
                    "Etap 1 pokazuje samą falę jako kolor, etap 2 przesuwa wierzchołki. Cień faluje automatycznie.",
                code =
                    "Position(Object) › Out ─► Split › In;   Split › G ─► Multiply (A) ◄─ Czestotliwosc\n" +
                    "Time › Time ─► Multiply (A) ◄─ Predkosc\n" +
                    "oba Multiply ─► Add (A, B) ─► Sine ─► Multiply (A) ◄─ Amplituda\n" +
                    "            ─► Multiply (A) ◄─ (B) Normal Vector (Object)\n" +
                    "Position(Object) ─► Add (A) ◄─ (B) przesunięcie ─► Vertex › Position",
                steps = new[]
                {
                    "Włącz Always Refresh (panel w oknie Scene) – etap 1 pokazuje pasy fali jako kolor, rozwiązanie pulsuje.",
                    "„1. Utwórz graf” (Lit), nazwa SG_04_Fala; „2. Otwórz graf”.",
                    "Blackboard: Kolor (Color), Amplituda (Float, Slider 0–0.5, Default 0.15), Czestotliwosc (Float, Default 6), Predkosc (Float, Default 3).",
                    "Węzeł Position (Input › Geometry) – w Node Settings (lub na węźle) Space = Object. Węzeł Split (kategoria Channel): Position › Out → Split › In. Split rozdziela wektor na R (x), G (y), B (z), A (w).",
                    "Multiply #1: Split › G → A, Czestotliwosc › Out → B. Węzeł Time; Multiply #2: Time › Time → A, Predkosc › Out → B.",
                    "Add: Multiply #1 › Out → A, Multiply #2 › Out → B. Sine (Math › Trigonometry): Add › Out → Sine › In. (Etap 1: Sine › Out → Remap (−1…1 → 0…1) → Base Color – sprawdź pasy, potem usuń.)",
                    "Multiply #3: Sine › Out → A, Amplituda › Out → B. Normal Vector (Input › Geometry, Space = Object); Multiply #4: Multiply #3 › Out → A, Normal Vector › Out → B.",
                    "Drugi węzeł Position (Space = Object) i Add: Position › Out → A, Multiply #4 › Out → B; Add › Out → Vertex › Position. Kolor › Out → Fragment › Base Color.",
                    "Save Asset, „3. Przypisz graf do obiektu”, „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Vertex › Position oczekuje pozycji w przestrzeni obiektu (Object) – dlatego Position i Normal Vector ustawiamy na Object.",
                    "Węzły podłączone do bloków Vertex liczą się raz na wierzchołek – kula potrzebuje dość wierzchołków.",
                    "Remap przekształca zakres: In Min Max = (−1, 1), Out Min Max = (0, 1) zamienia −1…1 na 0…1 (do podglądu jako kolor).",
                },
                exercise = "Zrób flagę na płaszczyźnie: przesuwaj Z o sin(X + czas) × UV.x, żeby brzeg przy maszcie stał w miejscu.",
                graph = new GraphTask
                {
                    fileName = "SG_04_Fala",
                    lit = true,
                    stages = GraphSolutions.L04,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Amplituda", "Float", "Właściwość Amplituda (Float)", "Blackboard › + › Float, nazwa Amplituda."),
                        GraphCheck.Prop("_Czestotliwosc", "Float", "Właściwość Czestotliwosc (Float)", "Blackboard › + › Float, nazwa Czestotliwosc."),
                        GraphCheck.Prop("_Predkosc", "Float", "Właściwość Predkosc (Float)", "Blackboard › + › Float, nazwa Predkosc."),
                        GraphCheck.Manual("Kula faluje (Always Refresh) i jej cień też", "Wynik → Vertex › Position (nie Fragment!), Position i Normal Vector w przestrzeni Object."),
                    },
                },
            },

            // ------------------------------------------------------------------ 5
            new Lesson
            {
                scene = "05_SG_Rozpuszczanie",
                title = "Krok 5 – rozpuszczanie (Alpha Clipping)",
                summary =
                    "Efekt rozpuszczania z wycinaniem pikseli:\n" +
                    "• Graph Settings › <b>Alpha Clipping</b> – piksel znika, gdy Alpha < Alpha Clip Threshold,\n" +
                    "• Alpha = szum (tekstura), Alpha Clip Threshold = Postep,\n" +
                    "• krawędź: (szum − postęp) → Smoothstep → One Minus → × kolor HDR → Emission.\n" +
                    "Etapy: szum jako kolor → wycinanie → świecąca krawędź.",
                code =
                    "Szum › Out ─► Sample Texture 2D › Texture\n" +
                    "Sample Texture 2D › R ─► Fragment › Alpha\n" +
                    "Postep › Out ─────────► Fragment › Alpha Clip Threshold\n" +
                    "R ─► Subtract (A) ◄─ (B) Postep ─► Smoothstep (In; Edge1 0, Edge2 0.05) ─► One Minus\n" +
                    "   ─► Multiply (A) ◄─ (B) KolorKrawedzi (HDR) ─► Fragment › Emission",
                steps = new[]
                {
                    "Obejrzyj etapy; w trybie Play rozwiązanie i Twój graf animują Postep (Spacja).",
                    "„1. Utwórz graf” (Lit), nazwa SG_05_Rozpuszczanie; „2. Otwórz graf”.",
                    "Graph Inspector › Graph Settings: zaznacz Alpha Clipping (pojawią się bloki Alpha i Alpha Clip Threshold), Render Face = Both.",
                    "Blackboard: Kolor (Color), Szum (Texture2D, Default: Textures/Szum), Postep (Float, Slider 0–1, Default 0.4), KolorKrawedzi (Color, Mode = HDR).",
                    "Etap 1: Sample Texture 2D; Szum › Out → Sample Texture 2D › Texture; Sample Texture 2D › R → Base Color (podgląd szumu). Potem: Kolor › Out → Base Color.",
                    "Etap 2: Sample Texture 2D › R → Fragment › Alpha; Postep › Out → Fragment › Alpha Clip Threshold.",
                    "Etap 3: Subtract (Math › Basic): R → A, Postep › Out → B. Smoothstep (Math › Interpolation): Subtract › Out → In, Edge1 = 0, Edge2 = 0.05. One Minus (Math › Range): Smoothstep › Out → In.",
                    "Multiply: One Minus › Out → A, KolorKrawedzi › Out → B; Multiply › Out → Fragment › Emission.",
                    "Save Asset, „3. Przypisz graf do obiektu”, przesuwaj Postep w Inspektorze materiału, „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Bez zaznaczonego Alpha Clipping blok Alpha Clip Threshold nie działa (jest szary).",
                    "Jedno wyjście (np. R) można podłączyć do wielu wejść naraz – tu do Alpha i do Subtract.",
                    "Zamiast tekstury można użyć węzła Simple Noise (Procedural › Noise) – szum liczony w shaderze.",
                },
                exercise = "Rozpuszczanie od dołu: Position (World) › Split › G → Remap (0…2 → 0…1) + R × 0.3 → Alpha.",
                graph = new GraphTask
                {
                    fileName = "SG_05_Rozpuszczanie",
                    lit = true,
                    stages = GraphSolutions.L05,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Szum", "Texture", "Właściwość Szum (Texture2D)", "Blackboard › + › Texture2D, nazwa Szum."),
                        GraphCheck.Prop("_Postep", "Float", "Właściwość Postep (Float)", "Blackboard › + › Float, nazwa Postep."),
                        GraphCheck.Hdr("_KolorKrawedzi", "KolorKrawedzi (Color, HDR)"),
                        GraphCheck.Manual("Przesuwanie Postep rozpuszcza obiekt, krawędź świeci", "Graph Settings › Alpha Clipping; R → Alpha, Postep → Alpha Clip Threshold."),
                    },
                },
            },

            // ------------------------------------------------------------------ 6
            new Lesson
            {
                scene = "06_SG_Przezroczystosc_i_glebia",
                title = "Krok 6 – przezroczystość i głębia sceny (pole siłowe)",
                summary =
                    "Przezroczysty graf:\n" +
                    "• Graph Settings: Surface Type = <b>Transparent</b>, Blending Mode = Additive, Render Face = Both,\n" +
                    "• <b>Scene Depth</b> (Eye) – odległość powierzchni sceny za pikselem,\n" +
                    "• <b>Screen Position</b> (Raw) › A – odległość samego piksela od kamery,\n" +
                    "• różnica bliska 0 = przecięcie z inną powierzchnią → świecenie; + Fresnel na krawędziach.",
                code =
                    "Scene Depth (Eye) › Out ─► Subtract (A)\n" +
                    "Screen Position (Raw) › Out ─► Split › In;  Split › A ─► Subtract (B)\n" +
                    "Subtract ─► Divide (A) ◄─ (B) Szerokosc ─► Saturate ─► One Minus   = przecięcie\n" +
                    "przecięcie ─► Add (A) ◄─ (B) Fresnel Effect (Power 3) ─► Saturate ─► Fragment › Alpha\n" +
                    "Kolor (HDR) ─► Fragment › Base Color",
                steps = new[]
                {
                    "Obejrzyj etapy: sama poświata (Fresnel) → samo przecięcie → oba razem → (ćwiczenie) pasy. Przesuń kulę etapu w oknie Scene – linia przecięcia z podłogą świeci.",
                    "„1. Utwórz graf” (Unlit), nazwa SG_06_Pole; „2. Otwórz graf”.",
                    "Graph Settings: Surface Type = Transparent, Blending Mode = Additive, Render Face = Both, Depth Write = Force Disabled (lub Auto).",
                    "Blackboard: Kolor (Color, Mode = HDR), Szerokosc (Float, Default 0.4). Kolor › Out → Fragment › Base Color.",
                    "Etap 1: Fresnel Effect (Power = 3 wpisane na węźle) › Out → Fragment › Alpha.",
                    "Etap 2: Scene Depth (Input › Scene; Sampling Mode = Eye). Screen Position (Input › Geometry; Mode = Raw) › Out → Split › In. Subtract: Scene Depth › Out → A, Split › A → B.",
                    "Divide: Subtract › Out → A, Szerokosc › Out → B. Saturate: Divide › Out → In. One Minus: Saturate › Out → In.",
                    "Etap 3: Add: One Minus › Out → A, Fresnel Effect › Out → B. Saturate: Add › Out → In; Saturate › Out → Fragment › Alpha.",
                    "Save Asset, „3. Przypisz graf do obiektu” (duża kula „Twój graf” przecina podłogę i sześcian), „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Screen Position w trybie Raw ma w kanale A (w) odległość piksela od kamery – tę samą jednostkę co Scene Depth w trybie Eye.",
                    "Scene Depth działa, gdy w URP Asset jest włączone Depth Texture (w projekcie: tak).",
                    "Additive tylko rozjaśnia – na jasnym tle efekt jest słabszy.",
                },
                exercise = "Przesuwające się pasy: UV › Split › G × 20 + Time › Time → Sine → Remap (−1…1 → 0…0.3) → dodane do Alpha. Rozwiązanie: etap „Ćwiczenie”.",
                graph = new GraphTask
                {
                    fileName = "SG_06_Pole",
                    lit = false,
                    stages = GraphSolutions.L06,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Transparent(),
                        GraphCheck.Hdr("_Kolor", "Kolor (Color, HDR)"),
                        GraphCheck.Prop("_Szerokosc", "Float", "Właściwość Szerokosc (Float)", "Blackboard › + › Float, nazwa Szerokosc."),
                        GraphCheck.Manual("Linia przecięcia z podłogą świeci", "Scene Depth (Eye) − Screen Position (Raw) › A; kula musi przecinać podłogę."),
                    },
                },
            },

            // ------------------------------------------------------------------ 7
            new Lesson
            {
                scene = "07_SG_Custom_Function_i_Keywords",
                title = "Krok 7 – Custom Function, słowo kluczowe i Sub Graph",
                summary =
                    "Rozszerzanie grafów:\n" +
                    "• <b>Custom Function</b> – własny kod HLSL w węźle (plik Shaders/Include/ShaderyGraphFunctions.hlsl,\n" +
                    "  funkcja ShaderyFbm_float – przyrostek _float/_half oznacza precyzję),\n" +
                    "• <b>Boolean Keyword</b> – dwa warianty grafu przełączane checkboxem materiału,\n" +
                    "• <b>Sub Graph</b> – zaznaczone węzły › Convert To › Sub-graph – własny węzeł wielokrotnego użytku.",
                code =
                    "UV › Out ─► Custom Function › UV;   Skala › Out ─► Custom Function › Scale\n" +
                    "  (Type File, Source ShaderyGraphFunctions.hlsl, Name ShaderyFbm, Output Out: Float)\n" +
                    "KolorA ─► Lerp › A;  KolorB ─► Lerp › B;  Custom Function › Out ─► Lerp › T\n" +
                    "Lerp › Out ─► UZYJ_KOLOROW › On;   Custom Function › Out ─► UZYJ_KOLOROW › Off\n" +
                    "UZYJ_KOLOROW › Out ─► Fragment › Base Color",
                steps = new[]
                {
                    "Otwórz plik Assets/Shadery/Shaders/Include/ShaderyGraphFunctions.hlsl – funkcja ShaderyFbm_float(float2 UV, float Scale, out float Out).",
                    "„1. Utwórz graf” (Unlit), nazwa SG_07_Szum; „2. Otwórz graf”. Blackboard: Skala (Float, Default 6), KolorA, KolorB (Color).",
                    "Węzeł Custom Function (kategoria Utility). Graph Inspector › Node Settings: Type = File, Source = ShaderyGraphFunctions.hlsl (przeciągnij plik lub wybierz kółkiem), Name = ShaderyFbm (bez _float).",
                    "W Node Settings: Inputs „+” › UV (Vector 2) i Scale (Float); Outputs „+” › Out (Float). Na węźle pojawią się porty.",
                    "Połącz: UV (węzeł Input › Geometry › UV) › Out → Custom Function › UV; Skala › Out → Custom Function › Scale. Etap 1: Custom Function › Out → Base Color (szary szum).",
                    "Etap 2: Blackboard › „+” › Keyword › Boolean, nazwa UZYJ_KOLOROW. Przeciągnij je na graf – węzeł ma wejścia On, Off i wyjście Out.",
                    "Lerp (Math › Interpolation): KolorA › Out → A, KolorB › Out → B, Custom Function › Out → T. Lerp › Out → UZYJ_KOLOROW › On; Custom Function › Out → UZYJ_KOLOROW › Off; UZYJ_KOLOROW › Out → Base Color.",
                    "Save Asset, „3. Przypisz graf do obiektu”; w Inspektorze materiału przełączaj checkbox UZYJ_KOLOROW.",
                    "Sub Graph: zaznacz Custom Function i Lerp (Ctrl + klik), prawy przycisk › Convert To › Sub-graph, zapisz jako SG_07_Kolorowy_szum – nowy węzeł pojawi się w wyszukiwarce. „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Kolejność i typy Inputs/Outputs w Node Settings muszą pasować do parametrów funkcji w pliku (out = wyjście).",
                    "Typ Custom Function = String – krótki kod wpisany w węźle, bez pliku (np. Out = In * 2;).",
                    "Keyword › Definition: Shader Feature (warianty tylko dla użytych materiałów) albo Multi Compile.",
                },
                exercise = "Druga funkcja z pliku: ShaderyStripes (UV, Count, Softness → Out). Pomnóż paski przez szum i użyj jako T w Lerp. Rozwiązanie: etap „Ćwiczenie”.",
                graph = new GraphTask
                {
                    fileName = "SG_07_Szum",
                    lit = false,
                    stages = GraphSolutions.L07,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Skala", "Float", "Właściwość Skala (Float)", "Blackboard › + › Float, nazwa Skala."),
                        GraphCheck.Keyword("KOLOR", "Słowo kluczowe UZYJ_KOLOROW (Boolean Keyword)", "Blackboard › + › Keyword › Boolean, nazwa UZYJ_KOLOROW."),
                        GraphCheck.Manual("Custom Function z pliku działa (szum na obiekcie)", "Type = File, Name = ShaderyFbm (bez _float), Inputs UV, Scale; Output Out."),
                        GraphCheck.Manual("Sub Graph utworzony", "Zaznacz węzły › prawy przycisk › Convert To › Sub-graph."),
                    },
                },
            },

            // ------------------------------------------------------------------ 8
            new Lesson
            {
                scene = "08_SG_Skrypt_steruje_grafem",
                title = "Krok 8 – skrypt C# steruje grafem (właściwość i zmienna globalna)",
                summary =
                    "Skrypt zmienia graf przez nazwy Reference:\n" +
                    "• właściwość materiału: SetFloat(\"_Jasnosc\", …) – komponent <b>Graph Property Driver</b>,\n" +
                    "• zmienna <b>globalna</b>: właściwość z Reference _Shadery_InteractorPos i Scope = Global\n" +
                    "  – ustawia ją kula (<b>Global Interactor</b>, Shader.SetGlobalVector).\n" +
                    "Przesuń kulę w oknie Scene – platformy świecą wokół niej (bez trybu Play).",
                code =
                    "InteractorPos (Vector4, Reference _Shadery_InteractorPos, Scope Global)\n" +
                    "Position (World) › Out ─► Distance › A;  InteractorPos ─► Swizzle (xyz) ─► Distance › B\n" +
                    "InteractorPos ─► Split › In;  Distance › Out ─► Divide (A) ◄─ (B) Split › A (promień)\n" +
                    "Divide ─► One Minus ─► Saturate ─► Multiply ◄─ KolorPoswiaty ─► Multiply ◄─ Jasnosc ─► Emission\n" +
                    "KolorBazowy ─► Base Color",
                steps = new[]
                {
                    "Przesuń „Kula_sterujaca” (narzędzie Move, klawisz W) – etapy reagują. Komponent Global Interactor na kuli wywołuje Shader.SetGlobalVector(\"_Shadery_InteractorPos\", pozycja + promień).",
                    "„1. Utwórz graf” (Lit), nazwa SG_08_Interakcja; „2. Otwórz graf”.",
                    "Blackboard: KolorBazowy (Color), KolorPoswiaty (Color, HDR), Jasnosc (Float, Default 1).",
                    "„+” › Vector4, nazwa InteractorPos. Node Settings: Reference = _Shadery_InteractorPos, Scope = Global (właściwość znika z Inspektora materiału – wartość daje skrypt).",
                    "Position (Space = World). Swizzle (Channel): InteractorPos › Out → Swizzle › In, Mask = xyz. Distance (Math › Advanced): Position › Out → A, Swizzle › Out → B. (Etap 1: Distance × 0.25 → Base Color.)",
                    "Split: InteractorPos › Out → Split › In. Divide: Distance › Out → A, Split › A → B (A = w = promień).",
                    "One Minus: Divide › Out → In. Saturate: One Minus › Out → In. Multiply: Saturate › Out → A, KolorPoswiaty › Out → B. Drugi Multiply: poprzedni › Out → A, Jasnosc › Out → B; wynik → Fragment › Emission. KolorBazowy › Out → Base Color.",
                    "Save Asset, „3. Przypisz graf do obiektu” (platforma „Twój graf”). Zaznacz ją: komponent Graph Property Driver – suwak Value zmienia _Jasnosc. „4. Sprawdź”.",
                },
                hints = new[]
                {
                    "Scope = Global: graf czyta zmienną globalną zamiast wartości materiału. Jeśli zostawisz Per Material, skrypt globalny nic nie zmieni.",
                    "Nazwa referencyjna w skrypcie i grafie musi być identyczna – wielkość liter ma znaczenie.",
                    "Animator i Timeline też mogą animować właściwości grafu (ścieżka Material._Jasnosc).",
                },
                exercise = "Zamiast świecenia odepchnij wierzchołki od kuli: kierunek (Position − InteractorPos) × siła → Vertex › Position (w przestrzeni World → Object: węzeł Transform).",
                graph = new GraphTask
                {
                    fileName = "SG_08_Interakcja",
                    lit = true,
                    placeholder = "Twoj_graf_tutaj",
                    stages = GraphSolutions.L08,
                    checks = new[]
                    {
                        GraphCheck.Assigned(),
                        GraphCheck.Prop("_Jasnosc", "Float", "Właściwość Jasnosc (Float) – steruje nią skrypt", "Blackboard › + › Float, nazwa Jasnosc."),
                        GraphCheck.Hdr("_KolorPoswiaty", "KolorPoswiaty (Color, HDR)"),
                        GraphCheck.Manual("Świecenie podąża za kulą (zmienna globalna)", "InteractorPos: Reference _Shadery_InteractorPos, Scope = Global."),
                    },
                },
            },
        };
    }
}
