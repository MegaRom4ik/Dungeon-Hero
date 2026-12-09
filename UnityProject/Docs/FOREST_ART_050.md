# Изображения лесной дороги

Способ создания: встроенный image_gen. Все выбранные PNG сохранены в проекте, исходные изображения деревни не заменялись.

Папка: Assets/Dungeo2D/Art/Forest.

- ForestFar050.png — непрозрачный дальний лес и горы.
- ForestMiddle050.png — прозрачные деревья среднего плана.
- ForestProps050.png — прозрачный атлас деревьев, повозки, сундука, привала, брёвен и указателя.
- ForestGround050.png — прозрачный сверху слой грунта и дороги.
- ForestRegistration.json — прямоугольники объектов, полученные чтением альфа-канала. Python не изменяет PNG.

Четыре уровня параллакса: дальний пейзаж (0.86), средний лес (0.5), ближние деревья (0.13/0.22), передние папоротники (-0.08). Значение задаёт долю смещения камеры, за которой следует объект. Дорога и игровые предметы остаются в мировых координатах. Лёгкое покачивание добавлено к ближней листве.

Ручей и детали моста построены средствами Unity; вода использует ForestWater.shader с движущимися бликами.

## Запрос дальнего слоя

Use case: stylized-concept. Asset type: distant background layer for a 2D side-scrolling fantasy pixel art game, landscape 3:1 panorama, opaque. A lush but lonely medieval European forest in cold morning light: distant blue pine ridges, misty valley, soft warm dawn light filtering through tree crowns, faint smoke far behind at the left, increasingly deep woodland toward right, intricate foliage and rock textures. Camera strictly SIDE ON, no top-down perspective. Composition: layered blue-green distant fir silhouettes in bottom two thirds, hazy pale sky in upper third; no large close-up trunks, NO foreground ground cross-section, NO walkable road, NO characters, NO buildings, NO HUD, NO text. Seam-compatible edges with matching blue-green foliage. Painterly CRISP DETAILED PIXEL ART matching a detailed Hero Knight 2D medieval game. This image is ONLY far background; gameplay terrain and near trees will be separate transparent sprites. Keep horizon and sky readable.

## Запрос среднего слоя

Use case: stylized-concept. Asset type: transparent parallax midground strip for a 2D side-scrolling forest game. One continuous wide 3:1 strip of various European firs, tall pines, birches and mossy old oaks. Full tree silhouettes rising out of shrubs at bottom. Detailed CRISP PIXEL ART with natural irregular tree spacing and different height and bark patterns. Forest crowns and trunks medium forest green and muted teal, brighter moss, morning light on right-facing branches. STRICT side-on orthographic elevation. Genuine transparent background around all individual trees and canopy gaps, no sky, no opaque rectangular backdrop, NO terrain/road or soil cross section, NO people, NO text. Trees emerge from soft shrub band at bottom which will be hidden behind separate road. Top crowns entirely in frame, no cropping at top. Horizontal ends may crop trees for tiling. These are middle-distance trees to scroll independently from the opaque far background.

## Запрос объектов

Use case: stylized-concept. Asset type: fantasy forest platformer prop sprite atlas on genuine transparent background. Crisp detailed PIXEL ART matching a medieval Hero Knight game, side-on orthographic elevation, NO text, NO labels, NO grid lines, NO people. EXACTLY 4 equal columns by 2 equal rows, large transparent gutters. Each prop fully isolated within its own cell, no shadow or background. Row1: cell1 enormous mature oak tree trunk with mossy roots and a few branches, crown extends upward but fully inside cell; cell2 tall birch with green crown and white scarred trunk; cell3 small dense cluster of ferns and stones; cell4 fallen mossy tree log lying horizontally as a jumping obstacle. Row2: cell1 overturned medieval wooden wagon with BROKEN wheel, sacks and rope, large readable side silhouette; cell2 open wooden chest with silver cups, honey jars and a red cloth, no glowing fantasy treasure; cell3 cold abandoned campfire with small bedroll and cooking pot; cell4 small broken wooden signpost pointing right beside a milestone. Consistent fine pixel texture, dark moss and warm brown bark with warm light touching the edges. Objects don't touch across cells, feet/root base aligned low in each cell. All opaque only on actual objects, preserve full alpha in empty area.

## Запрос грунта

Use case: stylized-concept. Asset type: horizontally tileable 2D forest platformer terrain strip, wide 3:1 landscape image. Crisp HIGH DETAIL PIXEL ART, side-on orthographic platformer. Top 20 percent of image genuinely TRANSPARENT. At exactly 20 percent from top a continuous FLAT horizontal walkable forest road: narrow mossy grass edge, small roots and ferns, compact ochre-brown dirt with fallen leaves and pebbles. Beneath the road all the way to bottom is solid soil cross-section, dark earthy rocks, small roots, weathered stones, gradual darkening toward bottom. NO sky, NO trees above the grass, NO characters, NO structures, NO large objects, NO text. Road surface stays at a constant height without humps or holes across whole image. Left and right edges must match seamlessly for tiling. Thin grassy edge is detailed but only about 3 percent of total image height. Colors muted brown, olive moss, autumn leaves, subtle dawn warmth.
