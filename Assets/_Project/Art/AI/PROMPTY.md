# Prompty grafik AI

## tex_roof_tiles.png
- Data: 2026-12-28
- Narzędzie/model: wbudowane image_gen (model nieudostępniony)
- Liczba prób: 3
- Prompt (ostatnia próba): A perfectly seamless repeatable 1024x1024 material texture, orthographic top-down, exactly 6 rounded clay roof tiles across and exactly 6 horizontal rows. Rounded scalloped lower edges, rows horizontally. Strictly monochrome neutral white and light grey only, absolutely no peach, pink, beige, brown, or other color. Average brightness about 85 percent, extremely low contrast, subtle shallow grooves only, large simple shapes. Flat even diffuse lighting, no cast shadows, no highlights, no perspective. Ensure all tile contours and rows continue precisely across all four image borders for seamless tiling. stylized, cute, toy-like, soft pastel colors, saturated, clay-like matte material, rounded chunky shapes, soft warm lighting, no text, no logos
- Uwagi: Wynik ma neutralne jasne szarości, układ 6 × 6, bez perspektywy i bez pojedynczego wyróżnionego elementu. Pozostały delikatne cienie. Krawędzie góra/dół nie łączą się idealnie, a wygenerowany PNG ma 1087 × 1087 px zamiast wymaganych 1024 × 1024 px. Zapisano najlepszy wynik po trzech próbach.
- Obróbka: Claude Code wyciął z wyniku powtarzalny fragment 4 × 4 dachówki i przeskalował go do 1024 × 1024 px, a kontrast wzmocnił 2,6 raza. Powody: łuki przy dolnej krawędzi były ucięte, a wzór niknął z daleka. W grze pokrywa 1,33 × 1,33 m.

## tex_wood_planks.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt (ostatnia próba): Create a seamless tileable 1024 x 1024 square texture for a game material. Orthographic top-down, perfectly flat even lighting. Smooth wooden planks run vertically, five evenly spaced plank lanes across. Critical edge rule: left and right image borders are cuts through the continuing texture, never the outer edge of a plank; the pixel pattern and groove positions at the left border must match the right border exactly so repeated tiles join invisibly. Top and bottom also continue naturally. Soft rounded board edges; several subtle longitudinal grain lines per board. Delicate grooves between planks, clearly readable from a distance, but low contrast overall. Neutral grayscale only, near-white and light grey, no warm cast, no peach, beige or brown; average brightness around 85%. Large simple shapes, no focal board, no perspective, no shadows. stylized, cute, toy-like, soft pastel colors, saturated, clay-like matte material, rounded chunky shapes, soft warm lighting, no text, no logos. seamless tileable texture, orthographic top-down view, flat even lighting, no cast shadows, no perspective, near-white and light grey tones only, very low contrast, large simple shapes.
- Obróbka (Claude Code): wycięte 3 pełne deski (od rowka do rowka) i dołożone odbicie lustrzane w pionie, żeby słoje się łączyły; 1024 × 2048 px, kontrast × 2,2.

## tex_paving.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt (ostatnia próba): Create a seamless tileable texture, exactly 1024 x 1024, orthographic top-down view, flat even lighting, no cast shadows, no perspective. Rounded paving stones of slightly different sizes, about 6 stones across, arranged in a calm regular repeating grid with evenly spaced joints so opposite edges align seamlessly. Soft shallow grooves that remain clearly visible from a distance, large simple shapes, no focal stone. Neutral near-white and light grey tones only, strictly grayscale with no peach, cream, beige, or other color cast; very low contrast, average brightness around 85%. Stylized, cute, toy-like, clay-like matte material, rounded chunky shapes, soft warm lighting, no text, no logos, no watermark, no frame.
- Obróbka (Claude Code): zmniejszona do 1024 × 1024 px, kontrast × 0,7 i rozjaśnienie, bo jasne i ciemne kamienie tworzyły szachownicę.

## tex_plaster.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 3
- Prompt (ostatnia próba): seamless tileable texture of a smooth hand-troweled plaster wall seen straight on, almost completely flat and plain, only faint broad soft cloudy trowel marks in random directions, evenly spread, very subtle. No lines, no waves, no ridges, no grooves, no rows, no cracks, no focal point. Flat even lighting, no shadows, no perspective, no vignette, strictly neutral near-white and very light grey, very low contrast, average brightness about 88 percent, clay-like matte material, no text, no logos.
- Obróbka (Claude Code): zmniejszona do 1024 × 1024 px, kontrast × 1,5. Dwie pierwsze próby miały fale jak dachówka, dlatego trzecia dostała nowy prompt bez linii i rowków. W grze powtarza się lustrzanie, więc nie widać szwów.

## tex_bricks.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt (ostatnia próba): Use case: game texture. Asset type: seamless 1024 x 1024 tileable texture for a building game. Primary request: chunky rounded bricks in running bond, 4 bricks across and 8 rows, soft shallow grooves. Make the pattern exactly seamless at all four borders: top and bottom borders must show identical brick boundaries at identical horizontal positions; left and right borders must continue the same courses with matching groove positions. Use alternating half-brick offsets for the middle rows while ensuring the top and bottom courses align identically for vertical tiling. Keep all bricks evenly spaced and consistent in size. Orthographic top-down view, flat even lighting, no cast shadows, no perspective. Near-white and light neutral grey only, strictly neutral grayscale with no peach, beige, or other color tint; average brightness around 85%, very low contrast. Grooves are delicate yet clearly readable from a distance. Large simple shapes, no focal brick or standout element. Stylized, cute, toy-like, clay-like matte material, rounded chunky shapes, soft warm lighting kept neutral white in color. No text, letters, logos, watermark, frame, or border.
- Obróbka (Claude Code): zmniejszona do 1024 × 1024 px, kontrast × 1,6.
