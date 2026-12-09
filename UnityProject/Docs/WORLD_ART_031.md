# Арт расширения мира 0.3.1

Оба новых изображения созданы встроенным image_gen и сохранены в проект.
Оригинальная панорама Тихого Брода не редактировалась.

- Assets/Dungeo2D/Art/Village/EastStreet-panorama.png — новая улица с четырьмя домами.
- Assets/Dungeo2D/Art/Vault/Vault-panorama.png — фон подземелья.

Длина деревни: 32 → 62 единицы. Первые 32 единицы используют прежнюю панораму;
на последних двух единицах отдельный слой плавно подмешивает продолжение.
Дом, колодец, манекен и старт героя сохранены. Вход в подземелье перенесён к x=60.3.
Подземелье изменено визуально: новый фон, материал камня и мерцающие ореолы факелов.
WorldUpgrade031 проверяет неизменность коллизий, врагов, ловушек и реликвий до/после.

## Запрос: продолжение деревни

```text
Use case: stylized-concept. Asset type: NEW companion background panorama for the eastern extension of a 2D side-scrolling village. The supplied existing village image is a REFERENCE ONLY. Do not edit or replace it; create a NEW adjoining street with FOUR additional distinct houses. Match its hand-crafted richly detailed pixel-art rendering, late-afternoon golden lighting, warm window glow, terracotta roofing, moss, blue-green shadows, misty blue pines, mountains and cream-blue sky. Ultra wide 3:1 panorama, preferably 2172x724. Strict side elevation, horizontal orthographic platformer view, no top-down or isometric. Flat horizontal walkable road baseline at EXACTLY 71 percent down the image; bottom 29 percent is earth cutaway with rocks, same scale and soil colors as reference. Leave leftmost 10% mostly trees and open path so the new panorama joins the original image's right forest edge. Four houses distributed across the middle 75%: a stone and timber baker's cottage with bread stall, a modest blue-shuttered two-floor house with flower boxes, a weathered red-roof house with laundry line, and a small ivy-covered cottage with woodpile. Different silhouettes, roofs and door arrangements; no duplicate of any existing reference building. Small gardens, low fences, pots, baskets and lanterns. At the far right, an ancient mossy stone stairless doorway leading into a dark hillside vault, for the dungeon entrance. Foundations all on same baseline. Similar building-to-canvas proportions to reference. Keep foreground road unobstructed and continuous. No characters, no UI, no text, no lettering, no watermark, no logo. Edge-to-edge image, no frame.
```

## Запрос: подземелье

```text
Use case: stylized-concept. Asset type: original panoramic BACKGROUND WALL plate for a playable 2D side-scrolling fantasy dungeon, to match a richly detailed pixel-art medieval village and Hero Knight sprites. Ultra wide 3:1 panorama, preferably 2172x724. Strict horizontal orthographic side elevation, absolutely not isometric or top down. A moody abandoned amber vault: massive timeworn slate stone arches, layered receding crypt alcoves, chipped carved columns, locked iron doors, aged chains, broken reliefs, exposed tree roots and restrained moss. A few richly glowing amber wall torches contrast with deep teal and indigo stone shadows; shafts of cool blue light through high cracks, drifting dust and mist, depth in the wall recesses. Three distinct background zones left to right: entrance chambers, ruined central sanctuary, mysterious amber-lit vault at the far right. Beautiful detailed crisp pixel clusters, hand-crafted game environment, readable forms, warm and cool color contrast, not photographic, no smooth 3D render. IMPORTANT: this is only the distant/back wall BEHIND separately implemented platforms, traps, enemies and ground. NO foreground floor edge, NO continuous walkable ledge, NO bridges, NO foreground platforms, NO foreground spikes, NO foreground pillars obstructing player silhouettes. The wall/recesses continue below the lower edge. Keep lower middle region dim and low contrast so separate game terrain and enemies are easy to see. No characters, no UI, no text, no lettering, no watermark. Full bleed, no frame.
```

