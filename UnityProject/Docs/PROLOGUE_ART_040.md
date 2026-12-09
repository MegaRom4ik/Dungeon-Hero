# Изображения первой сюжетной локации

Изображения созданы встроенным image_gen. Файлы сохранены в проекте, оригинальная мирная панорама не заменялась.

- `Assets/Dungeo2D/Art/Prologue/AshVillage040.png` — отдельное пепелище, 2164 × 727.
- `Assets/Dungeo2D/Art/Prologue/PrologueCharacters040.png` — прозрачный атлас: 8 поз гоблина, Стефан, мешок и указатель, 1448 × 1086.
- `Assets/Dungeo2D/Art/Prologue/PrologueRegistration.json` — прямоугольники, полученные чтением альфа-канала; Python не изменяет изображения.

Гоблин использует отдельные позы ходьбы, замаха, удара, ранения и смерти поверх существующего тела EnemyGuard2D. Боевые правила продолжают выполняться в C++.

## Запрос панорамы

Use case: stylized-concept. Asset type: 2D side scrolling game background panorama for Dungeo Hero. The attached image is a STYLE AND VILLAGE IDENTITY reference only. Generate a NEW separate ruined version: medieval village the morning after a monstrous fire, cold ash blue sky, blackened timber cottages, collapsed orange tiled roofs, smoldering beams, abandoned belongings. Main center landmark is a stone well with broken wooden roof at 50 percent image width; recognizable stone arch at right edge; broken cart and open sack on the left third. NO people, NO enemies, NO dead bodies, NO hero, NO text/UI. Side on orthographic platformer perspective exactly like reference, crisp highly detailed pixel art compatible with red scarf blue armor hero. Long 3:1 landscape panorama, level walkable road line exactly 72 percent down image, below line visible dirt cross section to bottom. Road horizontal throughout, no gaps. Houses behind the road not in front. Subtle glowing embers, muted desaturated steel and warm charcoal palette, readable silhouettes. Wide view containing 4 destroyed houses, well and cart, forest behind. Opaque background.

## Запрос атласа персонажей

Use case: stylized-concept. Asset type: game character sprite atlas on transparent background. Detailed crisp pixel art for a 2D medieval side scrolling action game. EXACT grid 4 columns by 3 rows, each cell same size, generous fully transparent padding, separate poses never touch. All characters face LEFT, full body with feet aligned to same baseline per cell, no text or labels or grid lines. Rows read left to right. A short wiry green goblin marauder with large pointed ears, ragged charcoal hood pushed back, brown vest, belt and boots, curved knife and small stolen sack. Row 1: goblin idle; walking left stride A; walking left stride B; goblin raising knife. Row 2: goblin slashing knife left; goblin recoiling hurt; goblin falling; goblin dead lying on side. Row 3: an OLD HUMAN VILLAGER STEFAN seated wounded against an invisible well, gray beard, worn cream shirt and dark trousers, hand on side, no gore (cell 9); separate small open brown loot sack with red scarf hanging from it (cell 10); broken wooden signpost (cell 11); empty transparent cell (cell 12). Consistent scale: standing goblin about 60 percent cell height, human seated about 55 percent cell height. Palette and linework match detailed Hero Knight fantasy pixel game. Clean alpha background genuinely transparent, no ground shadows, no scenery, no UI.

## Примечания

Вступление использует мирную и сожжённую панорамы с движением кадра, затемнением, титрами и четырьмя фрагментами повествования. Отдельной анимации каравана или дракона пока нет. Это первая версия постановки.
Пепел и тихий ветер создаются кодом в Unity; внешние звуковые записи не использовались.
Мелкие предметы для осмотра (лошадка, молот, верёвка, царапины) собраны средствами сцены.
