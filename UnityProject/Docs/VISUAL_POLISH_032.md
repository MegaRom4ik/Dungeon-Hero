# Визуальная доработка 0.3.2

Новые изображения созданы встроенным image_gen; исходные ассеты Bandits и панорама деревни не редактировались.

Файлы:
- Assets/Dungeo2D/Art/Village/ForestConnector032.png — связующий фрагмент леса.
- Assets/Dungeo2D/Art/BanditsDetailed/LightBanditDetailed.png — подробные позы лёгкого бандита.
- Assets/Dungeo2D/Art/BanditsDetailed/HeavyBanditDetailed.png — подробные позы тяжёлого бандита.

Генератор сохранил последовательность поз, но изменил их размещение на листе.
Поэтому PNG не подставляется по старой сетке: Registration.json содержит границы каждой позы.
Анализ альфа-канала только читает изображения и записывает метаданные; PNG не изменяются.
BanditSkin2D хранит 36 соответствий и смещения/масштабы по видимым границам исходных поз.
Белый кадр вспышки повреждения остаётся исходным. Отдельный дочерний SpriteRenderer
следует выбору кадров, цвету и направлению исходного Animator. Корневой SpriteRenderer
не рисуется, но остаётся целью анимационных клипов. C++ и коллизии не меняются.

На стыке деревни подробная растительность больше не смешивается широкой прозрачной полосой:
там используются непрозрачные фрагменты и отдельный цельный рисунок леса с мягкими краями.

## Финальный запрос: лёгкий бандит

```text
Use case: identity-preserve and precise-object-edit. Asset type: production 2D game ANIMATED CHARACTER SPRITE ATLAS. Edit the supplied 512x256 transparent sprite sheet into a much more detailed 2048x1024 transparent sheet, EXACTLY four times its width and height. Maintain EXACTLY the same frame layout, all poses, facing LEFT, animation sequence, relative figure size, per-frame canvas bounds and transparent spacing. The source uses 48x48 cells in the TOP LEFT: 8 columns across the first 384 source pixels, 5 rows down the first 240 pixels; the first four rows have eight figures each and the fifth row has four figures. Rightmost 128px source area and bottom 16px source area stay transparent. In the output each original cell becomes exactly 192x192 pixels, with 8 columns occupying the leftmost 1536 pixels and 5 rows occupying the topmost 960 pixels. Do not spread cells over the full width, do not add figures to empty cells. Keep the silhouette position within EACH cell exactly aligned to source. Keep the all-white damage-flash silhouette in bottom row first cell and lying-down death poses. Keep every action including idle, running, sword slash, hurt, falling and death. Add genuine fine pixel-painted detail inside the characters: facial features, hair strands, creased cloth, leather stitching, belt buckle, boot seams, metal blade highlights and believable shadow planes. Match detailed handcrafted fantasy pixel art in a side-scrolling medieval game, crisp small pixel clusters, no blur and no soft resampling. Full alpha transparency outside every figure and weapon slash; no grid, no background, no labels, no drop shadows, no ground, no border, no watermark. Preserve animation registration and pose count above all. Character: LIGHT BANDIT from reference, warm brown hair, cream rough linen tunic with rolled sleeves, olive scarf, brown leather trousers, worn brown boots and short curved steel sword. Maintain agile lightly-armored build. Preserve every original pose and blade silhouette.
```

## Финальный запрос: тяжёлый бандит

```text
Use case: identity-preserve and precise-object-edit. Asset type: production 2D game ANIMATED CHARACTER SPRITE ATLAS. Edit the supplied 512x256 transparent sprite sheet into a much more detailed 2048x1024 transparent sheet, EXACTLY four times its width and height. Maintain EXACTLY the same frame layout, all poses, facing LEFT, animation sequence, relative figure size, per-frame canvas bounds and transparent spacing. The source uses 48x48 cells in the TOP LEFT: 8 columns across the first 384 source pixels, 5 rows down the first 240 pixels; the first four rows have eight figures each and the fifth row has four figures. Rightmost 128px source area and bottom 16px source area stay transparent. In the output each original cell becomes exactly 192x192 pixels, with 8 columns occupying the leftmost 1536 pixels and 5 rows occupying the topmost 960 pixels. Do not spread cells over the full width, do not add figures to empty cells. Keep the silhouette position within EACH cell exactly aligned to source. Keep the all-white damage-flash silhouette in bottom row first cell and lying-down death poses. Keep every action including idle, running, sword slash, hurt, falling and death. Add genuine fine pixel-painted detail inside the characters: facial features, hair strands, creased cloth, leather stitching, belt buckle, boot seams, metal blade highlights and believable shadow planes. Match detailed handcrafted fantasy pixel art in a side-scrolling medieval game, crisp small pixel clusters, no blur and no soft resampling. Full alpha transparency outside every figure and weapon slash; no grid, no background, no labels, no drop shadows, no ground, no border, no watermark. Preserve animation registration and pose count above all. Character: HEAVY BANDIT from reference, steel chainmail hood and blue-gray padded armor, tan leather straps and belt, layered dark leather boots, larger steel sword. Show individual chainmail hints, worn plate edges, leather stitching and metal reflections. Maintain heavier armored build. Preserve every original pose and blade silhouette.
```

## Финальный запрос: лес

```text
Use case: precise-object-edit. Asset type: seamless connecting background plate for a 2D fantasy platformer, matching this exact 1280x800 gameplay-camera frame (aspect 8:5). This is a BACKGROUND ONLY image. Remove the blue-armored swordsman in the lower center completely and naturally fill the path/fence behind him. Fix the abrupt join in the central forest/tree region: replace the sliced, mismatched or doubled tree trunks/canopies with ONE coherent continuous woodland backdrop, softly merging blue distant pines into the warm leafy trees on the right. Every branch and trunk should connect naturally. Keep the stone arch on the left, training straw target dummy, blue banner, fences, lanterns, bakery building on the right, ground/road baseline, horizon and all their positions and scales exactly as shown. Do not move any architecture or create additional foreground objects. Preserve the road at exactly the same horizontal height as input, around 78 percent down the canvas. Keep all edge regions (outer 15% left/right and outer 10% top/bottom) as close to the input as possible so this plate blends back into the existing backgrounds. Match the exact handcrafted detailed pixel art style, lighting, colors and pixel scale. NO characters, NO UI, NO text, NO lettering, NO weapons, NO extra props, no frame, no watermark. Opaque image, not transparent.
```

