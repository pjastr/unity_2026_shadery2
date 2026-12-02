# Shader Graph w Unity (URP) – kurs krok po kroku

Projekt Unity **6.3 LTS (6000.3.24f1)** – część „Shader Graph” z projektu `unity_2026_shadery`, wydzielona i rozbudowana:
**8 scen-lekcji**, w każdej **gotowe grafy kolejnych etapów** (widoczne od razu w scenie), **rozwiązanie do sprawdzenia**, ćwiczenie dodatkowe z rozwiązaniem i miejsce na **własny graf** z automatycznym sprawdzeniem.

- Render pipeline: **URP** (Forward+, Depth Texture i Opaque Texture włączone w `Assets/Settings/PC_RPAsset`)
- Pakiety: **Input System**, **uGUI** – bez dodatkowych pakietów (Shader Graph jest częścią URP)
- Wszystko widać **bez trybu Play** – grafy, materiały, etykiety i podpowiedzi działają w trybie edycji

---

## 1. Szybki start

1. Otwórz projekt w Unity Hub (wersja **6000.3.24f1**) albo uruchom `Narzedzia/Otworz_projekt_w_Unity.bat`.
2. Pytanie „Wygenerować teraz 8 scen?” – **Generuj** (Unity kompiluje grafy, ok. 1–2 minut). Otworzy się scena 01 i okno **Przewodnik**.
3. W scenie zobaczysz rząd obiektów: **etapy budowy grafu od lewej**, rozwiązanie (zielony podpis), ćwiczenie (niebieski) i na końcu **TWÓJ GRAF**.
4. Pracuj według Przewodnika: **1. Utwórz graf → 2. Otwórz → (buduj graf) → Save Asset → 3. Przypisz → 4. Sprawdź**.

> Animacje zależne od czasu (Time) poruszają się w oknie Scene po włączeniu **Always Refresh** (przycisk w panelu przewodnika).

---

## 2. Lekcje

| Scena | Twój graf | Etapy (gotowe grafy w `Assets/Shadery/Rozwiazania`) |
|---|---|---|
| 01_SG_Pierwszy_graf | `SG_01_Kolor` (Unlit) | kolor z właściwości → **Kolor × Jasnosc** → ćwiczenie: pulsowanie |
| 02_SG_Tekstura_UV_czas | `SG_02_Tekstura` (Unlit) | UV jako kolor → tekstura → kafelki → **przesuwanie w czasie** |
| 03_SG_Lit_i_Fresnel | `SG_03_Fresnel` (Lit) | PBR bez kodu → Fresnel → **kolor poświaty HDR** → ćwiczenie: od strony światła |
| 04_SG_Animacja_wierzcholkow | `SG_04_Fala` (Lit) | sygnał fali jako kolor → **przesunięcie wierzchołków** |
| 05_SG_Rozpuszczanie | `SG_05_Rozpuszczanie` (Lit) | szum → Alpha Clipping → **świecąca krawędź** |
| 06_SG_Przezroczystosc_i_glebia | `SG_06_Pole` (Unlit, Transparent) | Fresnel → przecięcie (Scene Depth) → **oba razem** → ćwiczenie: pasy |
| 07_SG_Custom_Function_i_Keywords | `SG_07_Szum` (Unlit) | Custom Function (plik HLSL) → **Boolean Keyword** → ćwiczenie: paski |
| 08_SG_Skrypt_steruje_grafem | `SG_08_Interakcja` (Lit) | odległość od kuli → **świecenie wokół kuli** (zmienna globalna + skrypt) |

Pogrubiony etap = **rozwiązanie** (plik `SG_NN_Rozwiazanie.shadergraph`).

---

## 3. Przewodnik (menu **Shadery → Przewodnik krok po kroku**)

Dla każdej lekcji:
- **opis i schemat grafu** (co z czym połączyć),
- **Twój graf**: *1. Utwórz graf* (Lit/Unlit w `Assets/Shadery/Moje`), *2. Otwórz graf*, *3. Przypisz graf do obiektu* (materiał na „Twoj_graf_tutaj”), *4. Sprawdź* – automatyczna lista: przypisanie, właściwości (nazwy Reference i typy), tryb HDR, słowo kluczowe, przezroczystość; punkty „sprawdź sam” odhacza się ręcznie,
- **Etapy**: każdy etap z opisem „co nowego”, przyciskami *Otwórz graf* / *Pokaż w scenie* i rozwijaną listą **połączeń** („Węzeł › wyjście → Węzeł › wejście”),
- **Otwórz rozwiązanie** i **Kopiuj rozwiązanie do „Moje”** (kopia do własnych zmian – oryginał zostaje),
- **krok po kroku** – instrukcja z nazwami węzłów, kategoriami w menu Create Node i dokładnymi połączeniami; pola do odhaczania,
- podpowiedzi odsłaniane po jednej i ćwiczenie.

Każdy graf etapu ma w środku **notatkę (Sticky Note)** z opisem i listą połączeń.

W oknie Scene: panel przewodnika (lewy dolny róg) i etykiety przy obiektach z bieżącymi wartościami właściwości.

---

## 4. Tryb Play (opcjonalnie)

**A / D** – parametr, **W / S** – wartość (Twój graf i rozwiązanie), **Spacja** – animacja, **LPM** – ruch (słońce / kula), **1 / 2** – sceny, **C** – opis, **przytrzymaj E** – reset.

---

## 5. Struktura

```
Assets/Shadery/
  Rozwiazania/NN/     gotowe grafy etapów, rozwiązania i ćwiczeń (.shadergraph)
  Shaders/Include/    ShaderyGraphFunctions.hlsl – funkcje dla węzła Custom Function
  Moje/               Twoje grafy i materiały
  Scripts/Core/       Lessons.cs (treść kursu), GraphSolutions.cs (etapy i połączenia), HUD, wejście
  Scripts/Demo/       MaterialParamDemo, GraphPropertyDriver, GlobalInteractor, PingPongMover, Spinner, Orbiter
  Editor/             generator scen, Przewodnik, ShaderGraphTools (tworzenie, przypisywanie, sprawdzanie)
  Materials/ Textures/ Scenes/ Data/   – tworzone przez generator
```

Ponowne generowanie scen przywraca domyślne wartości materiałów etapów; pliki w `Moje` nie są zmieniane.
