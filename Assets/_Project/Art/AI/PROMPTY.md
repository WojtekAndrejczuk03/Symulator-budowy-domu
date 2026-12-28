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

## icon_foundation.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a thick low square slab of light warm grey stone foundation with a few rounded paving stones on top. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_wall.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a short thick piece of cream plastered wall (#F4E9D8), wider than tall, with a few peach bricks showing in one corner. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_window.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a thick white framed window with four panes of light blue glass and a sill. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px. Przyciemnione, żeby biel odcinała się od jasnego paska narzędzi.

## icon_door.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a honey-colored wooden door (#C98B4E) in a thick wooden frame, closed, with a round yellow knob. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_stairs.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a short flight of four chunky honey-colored wooden steps (#C98B4E). Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_roof.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a teal gable roof (#4FB3BF) with rounded tiles, only the roof, no house. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_fence.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a piece of white picket fence with three chunky rounded pickets and two rails. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px. Przyciemnione, żeby biel odcinała się od jasnego paska narzędzi.

## icon_paint.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a paint roller with a honey-colored wooden handle and a peach (#F7C9A9) paint-covered roller. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid magenta #FF00FF color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## icon_eraser.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: game UI icon for a house building game, one single object: a chunky raspberry pink rubber eraser block (#D96C75) with a cream paper sleeve. Part of a matching icon set: same three-quarter view from slightly above with the front facing lower left, same soft light from the upper left, clay-like matte toy material, chunky rounded shapes, thick simple silhouette, soft pastel saturated colors, few details, readable at 64 pixels. Object centered and filling about 80 percent of the square frame. Background: perfectly flat, uniform, solid green #00FF00 color over the whole image, no gradient, no floor, no cast shadow, no reflection, no glow, no outline, and none of that color on the object. No text, no letters, no logo, no frame. Square 1024x1024.
- Obróbka (Claude Code): tło zamienione na przezroczyste, przedmiot wyśrodkowany, 512 × 512 px.

## title.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 1
- Prompt: cozy toy-like house on a gentle green hill: cream walls (#F4E9D8), teal gable roof with rounded tiles (#4FB3BF), honey wooden door, white framed windows, white picket fence, round trees, puffy clouds, soft hills behind, warm sunset light, peach horizon. House in the lower half of the picture and to the right of the center, empty calm sky in the upper third. Wide shot, landscape 1536x1024. Stylized, cute, toy-like, soft pastel saturated colors, clay-like matte material, rounded chunky shapes. No people, no animals, no text, no letters, no logo, no frame.
- Obróbka (Claude Code): bez zmian.

# Menu w stylu bajkowym

## title.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt: Magical fairy-tale storybook landscape for the title screen of a cozy house building game. On the right a charming whimsical cottage with cream walls, a tall slightly curved teal shingle roof, a crooked chimney with a soft curl of smoke, round glowing windows, an arched honey wooden door, flower boxes and climbing roses, a small wooden balcony, a white picket fence and a stone path. Around it big round friendly trees with tiny hanging lanterns, giant pastel flowers and mushrooms, a small stream with a wooden bridge, fireflies and soft sparkles, rolling hills with a distant tiny fairy-tale castle, puffy clouds, a faint rainbow, dreamy golden and pink evening light. The left third is calmer: meadow, hills and sky without large objects, as space for menu buttons. The upper quarter is calm sky. Rich, detailed, enchanting children storybook illustration in 3D toy style, clay-like matte materials, rounded chunky shapes, soft pastel saturated colors, soft depth. No people, no animals, no text, no letters, no logo, no frame. Landscape 1536x1024.
- Obróbka (Claude Code): bez zmian; zastępuje pierwszą wersję title.png opisaną wyżej.

## ui_button.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt: One single long horizontal wooden plank used as a menu button, about six times wider than tall, fully visible and centered with margin around it, rounded ends, a small round wooden peg near the left end and one near the right end, plain calm light middle with straight horizontal grain so that dark text is easy to read on it. Landscape 1536x1024. Game UI element, seen exactly from the front, perfectly straight and symmetrical, no perspective, no tilt. Storybook toy style, hand-carved warm honey-brown wood (#C98B4E) with soft darker grooves and gentle grain, chunky rounded edges, soft light from above, clay-like matte finish. Completely empty surface: no text, no letters, no icons, no logo. Background: perfectly flat uniform solid magenta #FF00FF everywhere outside the wood, no cast shadow, no glow, no gradient, and no magenta on the wood.
- Obróbka (Claude Code): tło magenta zamienione na przezroczyste, przycięte. Środek rozjaśniony kremem, żeby napisy były czytelne.

## ui_panel.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt: One large rectangular wooden notice board used as a menu panel: a thick rounded frame of darker planks around a flat lighter surface made of wide horizontal planks with low contrast, simple rounded corners with one wooden peg each, frame thickness the same on all four sides. Fully visible, centered, filling most of the picture. Landscape 1536x1024. Game UI element, seen exactly from the front, perfectly straight and symmetrical, no perspective, no tilt. Storybook toy style, hand-carved warm honey-brown wood (#C98B4E) with soft darker grooves and gentle grain, chunky rounded edges, soft light from above, clay-like matte finish. Completely empty surface: no text, no letters, no icons, no logo. Background: perfectly flat uniform solid magenta #FF00FF everywhere outside the wood, no cast shadow, no glow, no gradient, and no magenta on the wood.
- Obróbka (Claude Code): tło magenta zamienione na przezroczyste, przycięte. Środek rozjaśniony kremem, żeby napisy były czytelne.

## ui_slot.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt: One small square wooden tile used as a tool slot: a thick rounded darker wooden rim around a flat, light, calm wooden surface of two horizontal planks with low contrast. Fully visible, centered, filling about 85 percent of the picture. Square 1024x1024. Game UI element, seen exactly from the front, perfectly straight and symmetrical, no perspective, no tilt. Storybook toy style, hand-carved warm honey-brown wood (#C98B4E) with soft darker grooves and gentle grain, chunky rounded edges, soft light from above, clay-like matte finish. Completely empty surface: no text, no letters, no icons, no logo. Background: perfectly flat uniform solid magenta #FF00FF everywhere outside the wood, no cast shadow, no glow, no gradient, and no magenta on the wood.
- Obróbka (Claude Code): tło magenta zamienione na przezroczyste, przycięte. Środek rozjaśniony kremem, żeby napisy były czytelne.

## ui_sign.png
- Data: 2026-12-28
- Narzędzie/model: Codex, wbudowane image_gen (model nieudostępniony)
- Liczba prób: 2
- Prompt: One wide wooden sign board for a game title, about three and a half times wider than tall, made of two long horizontal planks with softly uneven rounded ends, small green ivy leaves and a few tiny pink flowers only at the outer left and right corners, plain calm light middle for a title. No ropes, no posts. Fully visible, centered with margin. Landscape 1536x1024. Game UI element, seen exactly from the front, perfectly straight and symmetrical, no perspective, no tilt. Storybook toy style, hand-carved warm honey-brown wood (#C98B4E) with soft darker grooves and gentle grain, chunky rounded edges, soft light from above, clay-like matte finish. Completely empty surface: no text, no letters, no icons, no logo. Background: perfectly flat uniform solid magenta #FF00FF everywhere outside the wood, no cast shadow, no glow, no gradient, and no magenta on the wood.
- Obróbka (Claude Code): tło magenta zamienione na przezroczyste, przycięte.
