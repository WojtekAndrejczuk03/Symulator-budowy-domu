# Zadania graficzne dla Codexa

Codex generuje obrazy, a Claude Code podpina je w Unity (materiały, ikony, menu). Ten plik jest instrukcją dla Codexa.

## Jak uruchomić (dla Wojtka)

1. Otwórz w Codexie folder tego repozytorium.
2. Najpierw próba na jednym obrazie. Wklej:

   > Przeczytaj `docs/CODEX_GRAFIKI.md` i wykonaj tylko zadanie 1. Trzymaj się zasad z tego pliku.

3. Obejrzyj `Assets/_Project/Art/AI/tex_roof_tiles.png`. Jeśli styl pasuje, wklej:

   > Wykonaj pozostałe zadania z `docs/CODEX_GRAFIKI.md`. Styl ma być taki sam jak w zadaniu 1.

4. Wróć do Claude Code i napisz „grafiki gotowe”.

## Zasady dla Codexa

- Użyj wbudowanego generowania obrazów. Nie rysuj grafik kodem (SVG, canvas, skrypt) i nie pobieraj obrazów z internetu. Jeśli nie możesz generować obrazów, napisz to i zakończ.
- Zapisuj wyłącznie w `Assets/_Project/Art/AI/`, pod dokładnie takimi nazwami, jak niżej. Jeśli narzędzie zapisze obraz gdzie indziej, skopiuj go tam.
- Nie zmieniaj żadnych innych plików: kodu, scen, materiałów, plików `.meta`. Nie rób commitów.
- Format PNG. Bez napisów, liter, logo, znaków wodnych i ramek.
- Nie wzoruj się na konkretnej grze, marce ani artyście.
- Po każdym obrazie sprawdź go z listą „Kontrola”. Jeśli nie spełnia warunków, wygeneruj ponownie, najwyżej 3 razy, a potem zapisz najlepszy i opisz, co jest nie tak.
- Na koniec utwórz lub uzupełnij `Assets/_Project/Art/AI/PROMPTY.md`: nazwa pliku, data, użyte narzędzie lub model, pełny prompt, liczba prób, uwagi. To potrzebne do `docs/AI_LOG.md`.

## Styl

Dopisz do każdego promptu:

> stylized, cute, toy-like, soft pastel colors, saturated, clay-like matte material, rounded chunky shapes, soft warm lighting, no text, no logos

Kolory bierz z palety w `docs/ART.md`. Najważniejsze: krem `#F4E9D8`, brzoskwinia `#F7C9A9`, turkus `#4FB3BF`, malina `#D96C75`, drewno `#C98B4E`, zieleń `#8CCB5E` i `#5FA84A`, żółty `#FFD166`, brąz zamiast czerni `#5B4636`.

## Tekstury (1024 × 1024)

W grze tekstura jest **mnożona przez kolor z palety**, dlatego ma być **jasna i prawie bez koloru**: odcienie bieli i jasnej szarości, średnia jasność około 85%. Dzięki temu ta sama dachówka posłuży dla dachu turkusowego i malinowego.

Dopisz do każdej tekstury:

> seamless tileable texture, orthographic top-down view, flat even lighting, no cast shadows, no perspective, near-white and light grey tones only, very low contrast, large simple shapes

**Kontrola:** wzór łączy się na przeciwległych krawędziach, brak jednego rzucającego się w oczy elementu, brak perspektywy, brak wyraźnego koloru, niski kontrast.

| Nr | Plik | Prompt | Obszar w grze |
|---|---|---|---|
| 1 | `tex_roof_tiles.png` | rows of rounded clay roof tiles, scalloped lower edges, 6 tiles across and 6 rows, rows running horizontally | 2 × 2 m |
| 2 | `tex_wood_planks.png` | smooth wooden planks running vertically, 5 planks across, soft rounded edges, a few gentle grain lines | 1 × 1 m |
| 3 | `tex_paving.png` | rounded paving stones of slightly different sizes, about 6 stones across, soft grooves | 2 × 2 m |
| 4 | `tex_plaster.png` | hand-smoothed plaster wall, barely visible soft brush marks | 2 × 2 m |
| 5 | `tex_bricks.png` | chunky rounded bricks in running bond, 4 bricks across and 8 rows, soft grooves | 1 × 1 m |

## Ikony narzędzi (512 × 512, przezroczyste tło)

Dopisz do każdej ikony:

> game UI icon, single object, centered, three-quarter view, chunky rounded shapes, thick simple silhouette, soft shading, readable at 64 pixels, transparent background

**Kontrola:** jeden przedmiot, około 10% marginesu z każdej strony, naprawdę przezroczyste tło (nie namalowana szachownica), czytelna po zmniejszeniu do 64 × 64, wszystkie ikony wyglądają jak jeden zestaw.

| Nr | Plik | Prompt |
|---|---|---|
| 6 | `icon_foundation.png` | square slab of light stone foundation |
| 7 | `icon_wall.png` | short piece of cream plastered wall |
| 8 | `icon_window.png` | white framed window with four panes and light blue glass |
| 9 | `icon_door.png` | honey-colored wooden door in a frame |
| 10 | `icon_stairs.png` | short flight of honey-colored wooden stairs |
| 11 | `icon_roof.png` | teal gable roof |
| 12 | `icon_eraser.png` | raspberry pink eraser |
| 13 | `icon_fence.png` | piece of white picket fence |
| 15 | `icon_paint.png` | paint roller with a honey-colored handle and a peach roller |

Ikony powstały na jednolitym tle (magenta, dla gumki zieleń), które Claude Code zamienił na przezroczystość. Dokładne prompty są w `Assets/_Project/Art/AI/PROMPTY.md`.

## Grafika tytułowa (1536 × 1024)

**Kontrola:** miejsce na tytuł w górnej jednej trzeciej (samo niebo), dom w dolnej połowie, bez napisów i postaci.

| Nr | Plik | Prompt |
|---|---|---|
| 14 | `title.png` | cozy toy-like pastel house with a teal gable roof and a white picket fence on a green hill, round trees, puffy clouds, warm sunset light, peach horizon, empty sky in the upper third, wide shot |
