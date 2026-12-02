namespace Shadery
{
    public enum GraphCheckKind
    {
        Assigned,      // graf (.shadergraph) przypisany do obiektu-miejsca w scenie
        Property,      // graf ma właściwość o podanej nazwie referencyjnej i typie
        HdrColor,      // właściwość koloru ma tryb HDR
        Keyword,       // graf ma słowo kluczowe zawierające podany tekst
        Transparent,   // graf jest przezroczysty (kolejka Transparent)
        Manual,        // do sprawdzenia "na oko" – odhaczane przez ucznia
    }

    /// <summary>Jeden punkt sprawdzenia grafu ucznia.</summary>
    public class GraphCheck
    {
        public GraphCheckKind kind;
        public string name;          // Reference właściwości / fragment nazwy słowa kluczowego
        public string propertyType;  // Color, Float, Vector, Texture
        public string label;         // co sprawdzamy (po polsku)
        public string hint;          // co zrobić, gdy sprawdzenie nie przechodzi

        public static GraphCheck Assigned() => new GraphCheck
        {
            kind = GraphCheckKind.Assigned,
            label = "Graf zapisany i przypisany do obiektu „Twoj_graf_tutaj”",
            hint = "Zapisz graf (Save Asset w oknie Shader Graph), potem kliknij „Przypisz graf do obiektu”.",
        };

        public static GraphCheck Prop(string reference, string type, string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Property, name = reference, propertyType = type, label = label, hint = hint };

        public static GraphCheck Hdr(string reference, string label) => new GraphCheck
        {
            kind = GraphCheckKind.HdrColor, name = reference, label = label,
            hint = "Zaznacz właściwość w Blackboard i w Graph Inspector › Node Settings ustaw Mode = HDR.",
        };

        public static GraphCheck Keyword(string part, string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Keyword, name = part, label = label, hint = hint };

        public static GraphCheck Transparent() => new GraphCheck
        {
            kind = GraphCheckKind.Transparent, label = "Surface Type = Transparent",
            hint = "Graph Inspector › Graph Settings › Surface Type = Transparent, potem Save Asset.",
        };

        public static GraphCheck Manual(string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Manual, label = label, hint = hint };
    }

    /// <summary>Gotowy graf jednego etapu (Assets/Shadery/Rozwiazania/NN/plik.shadergraph).</summary>
    public class GraphStage
    {
        public string file;           // "01/SG_01_Rozwiazanie" (względem GraphSolutions.Root, bez rozszerzenia)
        public string title;          // np. "Etap 2 (rozwiązanie): Kolor × Jasnosc"
        public string what;           // co nowego w tym etapie
        public bool exercise;         // rozwiązanie ćwiczenia dodatkowego
        public bool solution;         // rozwiązanie zadania głównego
        public string[] connections;  // lista połączeń: "Węzeł › wyjście  →  Węzeł › wejście"

        public string AssetPath => GraphSolutions.Root + "/" + file + ".shadergraph";
        public string ObjectName => "Etap_" + System.IO.Path.GetFileName(file);
    }

    /// <summary>Graf Shader Graph budowany w lekcji.</summary>
    public class GraphTask
    {
        public string fileName;               // proponowana nazwa pliku ucznia, np. SG_01_Kolor
        public bool lit;                       // Lit (PBR) czy Unlit Shader Graph
        public string placeholder = "Twoj_graf_tutaj";
        public GraphCheck[] checks;
        public GraphStage[] stages;           // kolejne etapy – gotowe grafy widoczne w scenie

        public GraphStage Solution
        {
            get
            {
                if (stages == null) return null;
                foreach (var s in stages)
                    if (s.solution) return s;
                return stages.Length > 0 ? stages[stages.Length - 1] : null;
            }
        }
    }
}
