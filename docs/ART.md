# Kierunek graficzny

Bajkowy, kolorowy styl: pastelowe, ale nasycone kolory, miękkie ciepłe światło, matowe materiały jak z plasteliny, pulchne i zaokrąglone bryły z lekko przesadzonymi proporcjami. Dom ma wyglądać jak zabawka, którą chce się dotknąć.

Inspiracją jest ogólny klimat gier w stylu Slime Rancher. To wyłącznie inspiracja nastrojem: nie kopiujemy żadnych assetów, postaci, nazw, logo ani charakterystycznych elementów z tej gry.

## Zasady w skrócie

- Kształty proste i czytelne, bez drobnych detali. Detal zastępuje kolor i światło.
- Krawędzie zaokrąglone, nic nie jest ostre jak brzytwa.
- Materiały matowe, bez realistycznych tekstur. Kolor jednolity albo z bardzo delikatnym szumem.
- Cienie miękkie i lekko fioletowe, nigdy czarne.
- Pora dnia to zachód słońca: niskie ciepłe słońce, brzoskwiniowy horyzont, różowo-fioletowe niebo, okna świecące ciepłym światłem. Gracz ma się czuć przytulnie.
- Nic nie jest „z pieczątki”: dachówki, trawa i krzewy różnią się między sobą odcieniem, rozmiarem i kątem.
- Wzorem jest obrazek z menu głównego (`Art/AI/title.png`).

## Paleta

Źródło prawdy w grze to asset `Assets/_Project/Art/ArtPalette.asset` (ScriptableObject `ArtPalette`). Ta tabela jest jego opisem. Zmiana wartości domyślnych w kodzie nie zmienia assetu; robi to dopiero menu `HouseBuilder/Art/Reset Palette to Defaults`.

| Nazwa | Hex | Zastosowanie |
|---|---|---|
| WallCream | `#F4E9D8` | ściany (domyślnie) |
| WallPeach | `#F7C9A9` | ściany (wariant) |
| WallBrick | `#D98A6C` | ściany z cegły |
| RoofTeal | `#4FB3BF` | dach |
| RoofRaspberry | `#D96C75` | dach (wariant) |
| WoodHoney | `#C98B4E` | drewno, drzwi |
| FrameWhite | `#FFF8F0` | ramy okien, parapety |
| Glass | `#FFA845` | szyby (świecą od środka) |
| FlowerPink | `#F58FA0` | kwiaty |
| GrassLight | `#84C862` | trawa (jasna) |
| GrassDark | `#4C9A4C` | trawa (ciemna) |
| Path | `#D8CFC4` | kostka, chodnik, fundament |
| Soil | `#B58A63` | ziemia |
| AccentYellow | `#FFD166` | akcenty, podświetlenia, UI |
| SkyTop | `#B9A9DC` | niebo (góra) |
| SkyMiddle | `#FFC0B4` | niebo (środek), ambient |
| SkyHorizon | `#FFBE92` | horyzont, mgła |
| Ground | `#8FBF7A` | niebo (dół), domieszka ambientu z dołu |
| Sun | `#FFD8B0` | światło słońca |
| SunDisc | `#FFC850` | tarcza słońca i poświata na niebie |
| UiText | `#5B4636` | tekst interfejsu (ciemny brąz zamiast czerni) |
| WoodText | `#3A2212` | napisy na drewnianych przyciskach i ramkach |

## Geometria

- Wszystko dalej na siatce 1 m × 1 m (zasady z `CLAUDE.md` się nie zmieniają).
- Bryły generowane w kodzie jako prostopadłościany z zaokrąglonymi krawędziami (`RoundedBoxMesh`), nie jako zwykłe kostki.
- Proporcje „pulchne”: grubsze ściany i ramy, wyraźnie wystające parapety.

| Element | Wartość docelowa |
|---|---|
| Grubość ściany | 0.28 m |
| Promień zaokrąglenia ściany | 0.04 m |
| Grubość ramy okna | 0.12 m |
| Wysunięcie parapetu | 0.1 m |
| Szerokość otworu okna i drzwi | 0.72 m (1 m minus grubość ściany) |
| Wysokość parapetu okna / góra otworów | 0.9 m / 2.1 m |

Ściany na jednej linii łączą się w jeden odcinek (`WallRuns`), więc długa ściana nie ma rowków co metr. Odcinek wystaje o pół grubości za swoje końce i tym wypełnia narożniki i trójniki. Rama okna i drzwi leży na licu ściany wokół otworu, a nie w nim: nie zwęża przejścia i zakrywa styki kawałków ściany. Okno ma parapet, szybę i szprosy dzielące je na cztery szybki. Drzwi mają na razie drewnianą ramę bez skrzydła; skrzydło dojdzie z narzędziem do drzwi (obrót R, warianty Q/E).

Grubość ściany jest w `GridSettings`, reszta w `WallStyle`. Żadnych magicznych liczb w kodzie widoku.

### Dach

- Dach dwuspadowy kryją osobne, pulchne dachówki (`RoofTilesMesh`): zaokrąglone u dołu, ułożone na zakładkę, co drugi rząd przesunięty o pół dachówki. Każda ma trochę inny rozmiar i kąt oraz jeden z trzech odcieni koloru dachu.
- Krawędzie szczytów i kalenica to obłe wałki (`TubeMesh`), a na dachu od 4 × 4 m stoi ceglany komin (`GableRoofDetails`).
- Podgląd przy stawianiu i kolizje używają prostej bryły dachu. Połać większa niż 2500 dachówek zostaje gładka, z teksturą.
- Dach płaski ma obły brzeg i teksturę dachówki na wierzchu.

### Okna

Podstawowe okno (typ 1) ma od zewnątrz skrzynkę z kwiatami. Skrzynka jest tylko ozdobą i nie wpływa na zasady budowania.

## Materiały

- Shader `Universal Render Pipeline/Lit`, materiały w `Assets/_Project/Materials/Stylized/`, generowane skryptem z menu `HouseBuilder/Art/Create Stylized Materials` na podstawie palety.
- Matowe: Smoothness 0.15, Metallic 0.
- Szkło: Surface Type Transparent, alfa 0.72, Smoothness 0.6, emisja 0.35 koloru (okna wyglądają na oświetlone).
- Tekstury tylko wtedy, gdy kolor nie wystarcza (np. delikatny wzór dachówki), zawsze miękkie i mało kontrastowe. Są prawie białe i mnożą się przez kolor z palety (`TexturedMaterialsCreator`):

| Tekstura | Gdzie | Rozmiar w grze |
|---|---|---|
| `tex_roof_tiles` | połacie dachu dwuspadowego | 1,33 × 1,33 m |
| `tex_wood_planks` | drzwi, schody, furtka, podłoga piętra i jej spód | 0,6 × 2 m |
| `tex_paving` | fundament | 2 × 2 m |
| `tex_plaster` | ściany tynkowane i sufit pod dachem (odbicie lustrzane) | 2 × 2 m |
| `tex_bricks` | ściany z cegły | 1 × 1 m |

## Światło, mgła, niebo

Ustawiane skryptem z menu `HouseBuilder/Art/Apply Lighting Style` (`LightingStyleApplier`). Do oceny bez kolorów służy scena z szarych brył: `HouseBuilder/Art/Utwórz scenę testu światła`.

- **Ambient:** Gradient (Trilight): góra SkyMiddle rozjaśniony bielą, środek SkyMiddle, dół Ground zmieszany z SkyMiddle.
- **Słońce:** kolor Sun, intensywność 1.9, rotacja (24, 62, 0), miękkie, długie cienie o sile 0.8.
- **Mgła:** Linear, kolor SkyHorizon, od 30 do 120 m.
- **Niebo:** własny skybox (HLSL): gradient SkyHorizon, SkyMiddle, SkyTop oraz tarcza słońca z poświatą. Tarcza jest narysowana niżej (11°), niż świeci światło (24°): ma wisieć nad wzgórzami, a światło musi dosięgnąć ziemi.

## Post-processing

Profil `Assets/_Project/Settings/StylizedVolume.asset` na globalnym Volume:

| Efekt | Ustawienie |
|---|---|
| Tonemapping | Neutral |
| Color Adjustments | saturation +18, post exposure +0.35 |
| Bloom | intensity 0.7, threshold 0.95 |
| Vignette | intensity 0.22 |
| Lift Gamma Gain | cienie lekko fioletowe, światła lekko ciepłe |

Na kamerze musi być włączone Post Processing, w URP Asset włączone Post-processing i Soft Shadows.

## Plan na później

Rzeczy, które dopełnią styl, ale nie są potrzebne do MVP. Nie implementujemy ich teraz.

### Toon shading

Własny shader HLSL dla URP (jak skybox, bez Shader Graph), który zastąpi `URP/Lit` w materiałach z palety.

- **Stopnie światła:** 2–3 progi oświetlenia (światło, półcień, cień) zamiast płynnego przejścia. Granice progów lekko rozmyte (`smoothstep` o szerokości ok. 0.05), żeby nie było ostrych schodków.
- **Kolor cienia:** nie przyciemnienie bazowego koloru, tylko przesunięcie w stronę chłodnego fioletu, zgodnie z zasadą „cienie nigdy czarne”.
- **Rim light:** jasny obrys na krawędziach odwróconych od kamery (Fresnel), w kolorze SkyHorizon, słaby (ok. 0.2). Podkreśla zaokrąglone bryły.
- **Zgodność:** shader musi odbierać cienie z głównego światła, ambient z gradientu i mgłę, a materiał szkła zostaje na `URP/Lit`.
- **Wdrożenie:** `StylizedMaterialsCreator` dostaje przełącznik shadera, więc da się porównać oba style na scenie testu światła i wrócić do `URP/Lit` jednym kliknięciem.

### Stylizowana trawa (wdrożona: `GrassField`, `StylizedGrass.shader`)

- **Forma:** kępki z kilku zaokrąglonych źdźbeł (mesh generowany w kodzie albo model CC0), rozsiane po działce poza fundamentem i ścieżkami.
- **Rysowanie:** GPU instancing (`Graphics.RenderMeshInstanced`), bez osobnych GameObjectów na każdą kępkę.
- **Kolor:** gradient od GrassDark u podstawy do GrassLight na czubku, pomnożony przez łaty jaśniejszej i ciemniejszej zieleni (`GroundPatchesTexture`), wspólne z podłożem.
- **Ruch:** delikatne kołysanie na wietrze w vertex shaderze (sinus od pozycji w świecie i czasu), czubek rusza się, podstawa stoi.
- **Wydajność:** kępki znikają z odległością (ok. 40 m, zanim zacznie się mgła); trawa nie rzuca cieni.
- **Budowanie:** pod nowym fundamentem trawa znika, po jego usunięciu wraca. W trybie budowy jest niższa, żeby nie zasłaniała siatki.

### Kwiaty

Grupki białych i różowych kwiatów (`FlowerField`) rysowane instancjami; znikają pod fundamentem jak trawa. Część krzewów też kwitnie.

### Otoczenie

Drzewa, krzewy i wzgórza (`Scenery`) oraz chmury (`CloudField`) składają się z gładkich elipsoid (`BlobMesh`) w kolorach palety. Powstają w kodzie po starcie sceny, zawsze tak samo dla danego ziarna. Działka zostaje pusta.

## Prompty do generatorów grafik AI

Wspólny dopisek stylu do każdego promptu:

> stylized, cute, toy-like, soft pastel colors, saturated, clay-like matte material, rounded chunky shapes, soft warm lighting, no text, no logos

Lista grafik do wygenerowania, z rozmiarami i nazwami plików: `docs/CODEX_GRAFIKI.md`. Przykłady:

- **Tekstura dachówki:** „seamless tileable texture of rounded clay roof tiles, top-down, flat lighting, pastel teal, soft shading, stylized, no text”
- **Tekstura kostki brukowej:** „seamless tileable texture of rounded paving stones, top-down, flat lighting, warm light beige, stylized, soft edges”
- **Ikony narzędzi:** „game UI icon of a [hammer / wall / window / door / eraser], chunky rounded shapes, pastel colors, soft shading, centered, plain background”
- **Grafika tytułowa:** „cozy toy-like pastel house on a green hill, rounded chunky shapes, soft warm sunset light, peach horizon, stylized 3D render, wide shot, no text”

Każdą grafikę zapisz w `Assets/_Project/Art/AI/` i dopisz w `docs/AI_LOG.md`, jakim generatorem i promptem powstała. Przed publikacją sprawdź regulamin generatora.

## Źródła assetów

Do repo trafiają tylko assety, które wolno publikować (szczegóły: `docs/GDD.md`, sekcja o licencjach).

- **KayKit** (Kay Lousberg): paczki low-poly w podobnym, zaokrąglonym stylu, CC0.
- **Quaternius**: modele low-poly (natura, budynki, rośliny), CC0.
- **Kenney**: modele, tekstury i UI, CC0.

Przed dodaniem zawsze sprawdź licencję konkretnej paczki na jej stronie. Paczki z Asset Store (także darmowe) importuj tylko do `Assets/ThirdParty/`, który jest w `.gitignore`, i wypisz je w README jako wymagane do otwarcia projektu.

## Czcionka

Mali (SemiBold, a dla pogrubień Bold) z Google Fonts, licencja SIL Open Font License (`Assets/_Project/Art/Fonts/OFL.txt`). Ustawia ją `GameFont` we wszystkich napisach budowanej sceny. Zestaw znaków jest stały, więc nowy znak specjalny trzeba dopisać w `GameFont` i usunąć stare pliki `Mali-*.asset`.
