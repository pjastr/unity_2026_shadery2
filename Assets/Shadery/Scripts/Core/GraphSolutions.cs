// Plik wygenerowany automatycznie (lessons_sg.py) – etapy i rozwiązania lekcji Shader Graph.
namespace Shadery
{
    public static class GraphSolutions
    {
        public const string Root = "Assets/Shadery/Rozwiazania";

        public static readonly GraphStage[] L01 =
        {
            new GraphStage
            {
                file = "01/SG_01_Etap1_Kolor",
                title = "Etap 1: kolor z właściwości",
                what = "Właściwość Kolor (Blackboard) przeciągnięta na graf i podłączona do Base Color.",
                exercise = false,
                solution = false,
                connections = new[] { "Kolor (właściwość) › Kolor  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "01/SG_01_Rozwiazanie",
                title = "Etap 2 (rozwiązanie): Kolor × Jasnosc",
                what = "Węzeł Multiply mnoży kolor przez liczbę Jasnosc (wartość > 1 rozjaśnia, < 1 przyciemnia).",
                exercise = false,
                solution = true,
                connections = new[] { "Kolor (właściwość) › Kolor  →  Multiply › A", "Jasnosc (właściwość) › Jasnosc  →  Multiply › B", "Multiply › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "01/SG_01_Cwiczenie_pulsowanie",
                title = "Ćwiczenie: pulsowanie",
                what = "Time › Sine Time (−1…1) → Remap do 0.5…1 → drugi Multiply: jasność pulsuje w czasie.",
                exercise = true,
                solution = false,
                connections = new[] { "Kolor (właściwość) › Kolor  →  Multiply › A", "Jasnosc (właściwość) › Jasnosc  →  Multiply › B", "Time › Sine Time  →  Remap › In", "Multiply › Out  →  Multiply › A", "Remap › Out  →  Multiply › B", "Multiply › Out  →  Fragment › Base Color" },
            },
        };

        public static readonly GraphStage[] L02 =
        {
            new GraphStage
            {
                file = "02/SG_02_Etap1_UV",
                title = "Etap 1: współrzędne UV jako kolor",
                what = "Węzeł UV → Base Color: czerwony = U (poziomo), zielony = V (pionowo). Tak tekstura „wie”, który piksel pokazać.",
                exercise = false,
                solution = false,
                connections = new[] { "UV › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "02/SG_02_Etap2_Tekstura",
                title = "Etap 2: odczyt tekstury",
                what = "Właściwość Tekstura → Sample Texture 2D (wejście Texture); wyjście RGBA → Base Color.",
                exercise = false,
                solution = false,
                connections = new[] { "Tekstura (właściwość) › Tekstura  →  Sample Texture 2D › Texture", "Sample Texture 2D › RGBA  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "02/SG_02_Etap3_Kafelki",
                title = "Etap 3: kafelkowanie",
                what = "Kafelki → Tiling And Offset (Tiling); jego Out → wejście UV węzła Sample Texture 2D.",
                exercise = false,
                solution = false,
                connections = new[] { "Kafelki (właściwość) › Kafelki  →  Tiling And Offset › Tiling", "Tiling And Offset › Out  →  Sample Texture 2D › UV", "Tekstura (właściwość) › Tekstura  →  Sample Texture 2D › Texture", "Sample Texture 2D › RGBA  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "02/SG_02_Rozwiazanie",
                title = "Etap 4 (rozwiązanie): przesuwanie w czasie",
                what = "Time › Time × Predkosc (Multiply) → Tiling And Offset (Offset): tekstura płynie.",
                exercise = false,
                solution = true,
                connections = new[] { "Time › Time  →  Multiply › A", "Predkosc (właściwość) › Predkosc  →  Multiply › B", "Kafelki (właściwość) › Kafelki  →  Tiling And Offset › Tiling", "Multiply › Out  →  Tiling And Offset › Offset", "Tiling And Offset › Out  →  Sample Texture 2D › UV", "Tekstura (właściwość) › Tekstura  →  Sample Texture 2D › Texture", "Sample Texture 2D › RGBA  →  Fragment › Base Color" },
            },
        };

        public static readonly GraphStage[] L03 =
        {
            new GraphStage
            {
                file = "03/SG_03_Etap1_Lit",
                title = "Etap 1: Lit Shader Graph – PBR bez kodu",
                what = "KolorBazowy → Base Color, Gladkosc → Smoothness. Oświetlenie, cienie i odbicia liczy URP.",
                exercise = false,
                solution = false,
                connections = new[] { "KolorBazowy (właściwość) › KolorBazowy  →  Fragment › Base Color", "Gladkosc (właściwość) › Gladkosc  →  Fragment › Smoothness" },
            },
            new GraphStage
            {
                file = "03/SG_03_Etap2_Fresnel",
                title = "Etap 2: Fresnel Effect",
                what = "Fresnel Effect (Power = Moc) → Emission: biała poświata na krawędziach sylwetki.",
                exercise = false,
                solution = false,
                connections = new[] { "KolorBazowy (właściwość) › KolorBazowy  →  Fragment › Base Color", "Gladkosc (właściwość) › Gladkosc  →  Fragment › Smoothness", "Moc (właściwość) › Moc  →  Fresnel Effect › Power", "Fresnel Effect › Out  →  Fragment › Emission" },
            },
            new GraphStage
            {
                file = "03/SG_03_Rozwiazanie",
                title = "Etap 3 (rozwiązanie): kolor poświaty HDR",
                what = "Fresnel Effect × KolorPoswiaty (Multiply) → Emission. Kolor HDR (jasność > 1) świeci.",
                exercise = false,
                solution = true,
                connections = new[] { "KolorBazowy (właściwość) › KolorBazowy  →  Fragment › Base Color", "Gladkosc (właściwość) › Gladkosc  →  Fragment › Smoothness", "Moc (właściwość) › Moc  →  Fresnel Effect › Power", "Fresnel Effect › Out  →  Multiply › A", "KolorPoswiaty (właściwość) › KolorPoswiaty  →  Multiply › B", "Multiply › Out  →  Fragment › Emission" },
            },
            new GraphStage
            {
                file = "03/SG_03_Cwiczenie_od_swiatla",
                title = "Ćwiczenie: poświata od strony światła",
                what = "Dot Product(Normal Vector, Main Light Direction) → Saturate → mnożymy przez Fresnela.",
                exercise = true,
                solution = false,
                connections = new[] { "KolorBazowy (właściwość) › KolorBazowy  →  Fragment › Base Color", "Gladkosc (właściwość) › Gladkosc  →  Fragment › Smoothness", "Moc (właściwość) › Moc  →  Fresnel Effect › Power", "Normal Vector › Out  →  Dot Product › A", "Main Light Direction › Direction  →  Dot Product › B", "Dot Product › Out  →  Saturate › In", "Fresnel Effect › Out  →  Multiply › A", "Saturate › Out  →  Multiply › B", "Multiply › Out  →  Multiply › A", "KolorPoswiaty (właściwość) › KolorPoswiaty  →  Multiply › B", "Multiply › Out  →  Fragment › Emission" },
            },
        };

        public static readonly GraphStage[] L04 =
        {
            new GraphStage
            {
                file = "04/SG_04_Etap1_Sygnal_fali",
                title = "Etap 1: sygnał fali jako kolor",
                what = "sin(Position.y × Czestotliwosc + Time × Predkosc), przeskalowany Remap do 0…1 i pokazany jako kolor – widać pasy fali.",
                exercise = false,
                solution = false,
                connections = new[] { "Position › Out  →  Split › In", "Split › G  →  Multiply › A", "Czestotliwosc (właściwość) › Czestotliwosc  →  Multiply › B", "Time › Time  →  Multiply › A", "Predkosc (właściwość) › Predkosc  →  Multiply › B", "Multiply › Out  →  Add › A", "Multiply › Out  →  Add › B", "Add › Out  →  Sine › In", "Sine › Out  →  Remap › In", "Remap › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "04/SG_04_Rozwiazanie",
                title = "Etap 2 (rozwiązanie): przesunięcie wierzchołków",
                what = "Fala × Amplituda × Normal Vector (Object) + Position (Object) → Vertex › Position. Kula pulsuje, cień też.",
                exercise = false,
                solution = true,
                connections = new[] { "Position › Out  →  Split › In", "Split › G  →  Multiply › A", "Czestotliwosc (właściwość) › Czestotliwosc  →  Multiply › B", "Time › Time  →  Multiply › A", "Predkosc (właściwość) › Predkosc  →  Multiply › B", "Multiply › Out  →  Add › A", "Multiply › Out  →  Add › B", "Add › Out  →  Sine › In", "Sine › Out  →  Multiply › A", "Amplituda (właściwość) › Amplituda  →  Multiply › B", "Multiply › Out  →  Multiply › A", "Normal Vector › Out  →  Multiply › B", "Position › Out  →  Add › A", "Multiply › Out  →  Add › B", "Add › Out  →  Vertex › Position", "Kolor (właściwość) › Kolor  →  Fragment › Base Color" },
            },
        };

        public static readonly GraphStage[] L05 =
        {
            new GraphStage
            {
                file = "05/SG_05_Etap1_Szum",
                title = "Etap 1: tekstura szumu jako kolor",
                what = "Szum → Sample Texture 2D; kanał R → Base Color. Ciemne miejsca znikną jako pierwsze.",
                exercise = false,
                solution = false,
                connections = new[] { "Szum (właściwość) › Szum  →  Sample Texture 2D › Texture", "Sample Texture 2D › R  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "05/SG_05_Etap2_Alpha_Clip",
                title = "Etap 2: Alpha Clipping",
                what = "Graph Settings: Alpha Clipping, Render Face = Both. R → Alpha, Postep → Alpha Clip Threshold: piksel znika, gdy szum < Postep.",
                exercise = false,
                solution = false,
                connections = new[] { "Szum (właściwość) › Szum  →  Sample Texture 2D › Texture", "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "Sample Texture 2D › R  →  Fragment › Alpha", "Postep (właściwość) › Postep  →  Fragment › Alpha Clip Threshold" },
            },
            new GraphStage
            {
                file = "05/SG_05_Rozwiazanie",
                title = "Etap 3 (rozwiązanie): świecąca krawędź",
                what = "R − Postep → Smoothstep(0, 0.05) → One Minus → × KolorKrawedzi (HDR) → Emission.",
                exercise = false,
                solution = true,
                connections = new[] { "Szum (właściwość) › Szum  →  Sample Texture 2D › Texture", "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "Sample Texture 2D › R  →  Fragment › Alpha", "Postep (właściwość) › Postep  →  Fragment › Alpha Clip Threshold", "Sample Texture 2D › R  →  Subtract › A", "Postep (właściwość) › Postep  →  Subtract › B", "Subtract › Out  →  Smoothstep › In", "Smoothstep › Out  →  One Minus › In", "One Minus › Out  →  Multiply › A", "KolorKrawedzi (właściwość) › KolorKrawedzi  →  Multiply › B", "Multiply › Out  →  Fragment › Emission" },
            },
        };

        public static readonly GraphStage[] L06 =
        {
            new GraphStage
            {
                file = "06/SG_06_Etap1_Fresnel",
                title = "Etap 1: przezroczysta poświata",
                what = "Graph Settings: Transparent, Additive, Render Face Both. Fresnel Effect → Alpha, Kolor (HDR) → Base Color.",
                exercise = false,
                solution = false,
                connections = new[] { "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "Fresnel Effect › Out  →  Fragment › Alpha" },
            },
            new GraphStage
            {
                file = "06/SG_06_Etap2_Przeciecie",
                title = "Etap 2: przecięcie z głębią sceny",
                what = "Scene Depth (Eye) − Screen Position (Raw) › A → Divide (Szerokosc) → Saturate → One Minus → Alpha.",
                exercise = false,
                solution = false,
                connections = new[] { "Screen Position › Out  →  Split › In", "Scene Depth › Out  →  Subtract › A", "Split › A  →  Subtract › B", "Subtract › Out  →  Divide › A", "Szerokosc (właściwość) › Szerokosc  →  Divide › B", "Divide › Out  →  Saturate › In", "Saturate › Out  →  One Minus › In", "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "One Minus › Out  →  Fragment › Alpha" },
            },
            new GraphStage
            {
                file = "06/SG_06_Rozwiazanie",
                title = "Etap 3 (rozwiązanie): przecięcie + Fresnel",
                what = "Add(przecięcie, Fresnel) → Saturate → Alpha.",
                exercise = false,
                solution = true,
                connections = new[] { "Screen Position › Out  →  Split › In", "Scene Depth › Out  →  Subtract › A", "Split › A  →  Subtract › B", "Subtract › Out  →  Divide › A", "Szerokosc (właściwość) › Szerokosc  →  Divide › B", "Divide › Out  →  Saturate › In", "Saturate › Out  →  One Minus › In", "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "One Minus › Out  →  Add › A", "Fresnel Effect › Out  →  Add › B", "Add › Out  →  Saturate › In", "Saturate › Out  →  Fragment › Alpha" },
            },
            new GraphStage
            {
                file = "06/SG_06_Cwiczenie_pasy",
                title = "Ćwiczenie: przesuwające się pasy",
                what = "UV › G × 20 + Time → Sine → Remap(−1…1 → 0…0.3) → dodane do Alpha.",
                exercise = true,
                solution = false,
                connections = new[] { "Screen Position › Out  →  Split › In", "Scene Depth › Out  →  Subtract › A", "Split › A  →  Subtract › B", "Subtract › Out  →  Divide › A", "Szerokosc (właściwość) › Szerokosc  →  Divide › B", "Divide › Out  →  Saturate › In", "Saturate › Out  →  One Minus › In", "Kolor (właściwość) › Kolor  →  Fragment › Base Color", "UV › Out  →  Split › In", "Split › G  →  Multiply › A", "Multiply › Out  →  Add › A", "Time › Time  →  Add › B", "Add › Out  →  Sine › In", "Sine › Out  →  Remap › In", "One Minus › Out  →  Add › A", "Fresnel Effect › Out  →  Add › B", "Add › Out  →  Add › A", "Remap › Out  →  Add › B", "Add › Out  →  Saturate › In", "Saturate › Out  →  Fragment › Alpha" },
            },
        };

        public static readonly GraphStage[] L07 =
        {
            new GraphStage
            {
                file = "07/SG_07_Etap1_Custom_Function",
                title = "Etap 1: Custom Function z pliku HLSL",
                what = "UV i Skala → Custom Function (File: Include/ShaderyGraphFunctions.hlsl, Name: ShaderyFbm) → Base Color: szum w odcieniach szarości.",
                exercise = false,
                solution = false,
                connections = new[] { "UV › Out  →  ShaderyFbm (Custom Function) › UV", "Skala (właściwość) › Skala  →  ShaderyFbm (Custom Function) › Scale", "ShaderyFbm (Custom Function) › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "07/SG_07_Rozwiazanie",
                title = "Etap 2 (rozwiązanie): słowo kluczowe UZYJ_KOLOROW",
                what = "Lerp(KolorA, KolorB, szum) → wejście On; sam szum → wejście Off; wyjście słowa kluczowego → Base Color. Checkbox w materiale przełącza wariant.",
                exercise = false,
                solution = true,
                connections = new[] { "UV › Out  →  ShaderyFbm (Custom Function) › UV", "Skala (właściwość) › Skala  →  ShaderyFbm (Custom Function) › Scale", "KolorA (właściwość) › KolorA  →  Lerp › A", "KolorB (właściwość) › KolorB  →  Lerp › B", "ShaderyFbm (Custom Function) › Out  →  Lerp › T", "Lerp › Out  →  UZYJ_KOLOROW (słowo kluczowe) › On", "ShaderyFbm (Custom Function) › Out  →  UZYJ_KOLOROW (słowo kluczowe) › Off", "UZYJ_KOLOROW (słowo kluczowe) › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "07/SG_07_Cwiczenie_paski",
                title = "Ćwiczenie: szum × paski",
                what = "Druga funkcja z pliku: ShaderyStripes(UV, Count, Softness); szum × paski → Lerp kolorów.",
                exercise = true,
                solution = false,
                connections = new[] { "UV › Out  →  ShaderyFbm (Custom Function) › UV", "Skala (właściwość) › Skala  →  ShaderyFbm (Custom Function) › Scale", "UV › Out  →  ShaderyStripes (Custom Function) › UV", "ShaderyFbm (Custom Function) › Out  →  Multiply › A", "ShaderyStripes (Custom Function) › Out  →  Multiply › B", "KolorA (właściwość) › KolorA  →  Lerp › A", "KolorB (właściwość) › KolorB  →  Lerp › B", "Multiply › Out  →  Lerp › T", "Lerp › Out  →  Fragment › Base Color" },
            },
        };

        public static readonly GraphStage[] L08 =
        {
            new GraphStage
            {
                file = "08/SG_08_Etap1_Odleglosc",
                title = "Etap 1: odległość od kuli",
                what = "Position (World) i InteractorPos › xyz (Swizzle) → Distance; × 0.25 → Base Color: ciemno przy kuli, jasno dalej.",
                exercise = false,
                solution = false,
                connections = new[] { "InteractorPos (właściwość) › InteractorPos  →  Swizzle › In", "Position › Out  →  Distance › A", "Swizzle › Out  →  Distance › B", "Distance › Out  →  Multiply › A", "Multiply › Out  →  Fragment › Base Color" },
            },
            new GraphStage
            {
                file = "08/SG_08_Rozwiazanie",
                title = "Etap 2 (rozwiązanie): świecenie wokół kuli",
                what = "Distance ÷ InteractorPos › w (promień) → One Minus → Saturate → × KolorPoswiaty × Jasnosc → Emission.",
                exercise = false,
                solution = true,
                connections = new[] { "InteractorPos (właściwość) › InteractorPos  →  Swizzle › In", "Position › Out  →  Distance › A", "Swizzle › Out  →  Distance › B", "InteractorPos (właściwość) › InteractorPos  →  Split › In", "Distance › Out  →  Divide › A", "Split › A  →  Divide › B", "Divide › Out  →  One Minus › In", "One Minus › Out  →  Saturate › In", "Saturate › Out  →  Multiply › A", "KolorPoswiaty (właściwość) › KolorPoswiaty  →  Multiply › B", "Multiply › Out  →  Multiply › A", "Jasnosc (właściwość) › Jasnosc  →  Multiply › B", "Multiply › Out  →  Fragment › Emission", "KolorBazowy (właściwość) › KolorBazowy  →  Fragment › Base Color" },
            },
        };

    }
}
