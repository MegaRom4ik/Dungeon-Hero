# Изображения Светлого леса

Все четыре изображения созданы встроенным image_gen и сохранены в Assets/Dungeo2D/Art/LightForest. Предыдущие лесные изображения не заменялись.

- LightFar060.png — непрозрачная светлая долина с берёзами, известняковыми холмами и рекой.
- LightMiddle060.png — прозрачные рощи среднего плана.
- LightProps060.png — прозрачные деревья, брёвна, камни, арка, механизм, травы и тайник.
- Kyle060.png — стоящая опорная и сидящая раненая позы Кайла.

PropsRegistration.json и KyleRegistration.json содержат прямоугольники, полученные чтением альфа-канала. Python не редактирует PNG. PNG со спрайтами импортированы с сохранением прозрачности.

Кайл калибруется через KyleSkin.asset и HumanProportions2D: стоящая опорная фигура имеет высоту 1.5 мировой единицы, сидящая поза получает тот же масштаб. Она не растягивается до высоты стоящего героя.

Грунт и вода повторно используют существующие игровые ресурсы; решётка, сигналы и геометрия ворот собраны средствами сцены Unity.

## Дальний план

Use case: stylized-concept. Asset type: opaque distant parallax background for a 2D side scrolling medieval pixel art game. A NEW landscape called the Light Forest, distinctly different from a dark dense oak wood: sunlit white birch groves, pale gold young leaves, soft sage grass meadows, distant pale limestone hills, a silver river winding in a valley, small ancient stone ruins barely visible through morning mist, sunny blue-white sky. Crisp highly detailed pixel art matching detailed Hero Knight fantasy sprites. 3:1 landscape panorama, strictly side-on scenic elevation, soft distant scale. Upper third sky, lower two thirds distant wooded hills and bright hazy clearings. NO foreground trunks, NO walkable road or soil cross-section, NO people, NO text, NO UI. Atmospheric distance, luminous muted spring colors, warm shafts of light and cool blue shadows. This is ONLY the far background layer; separate transparent tree sprites will create the moving forest.

## Средний план

Use case: stylized-concept. Asset type: transparent middle-distance parallax forest layer for a 2D side scrolling pixel art game. One 3:1 wide strip showing an OPEN SUNLIT BIRCH GROVE, delicate white bark trunks with black scars, airy pale green and golden crowns, a few graceful willows. Deliberately leave large transparent gaps between groups of trees so distant sky and light meadows show through. Low shrubs, bluebells and pale meadow grasses at bottom. Strictly side on orthographic, full trees, generous headroom, crisp finely detailed fantasy PIXEL ART, sunny spring morning. GENUINE alpha transparency around crowns, between trunks and outside vegetation. NO sky or opaque background, NO road, NO soil cross-section, NO people, NO text. Do not fill all gaps with dark forest: it must be an airy clearing with discrete tree groups. Left and right edges may crop foliage for tiling.

## Атлас предметов

Use case: stylized-concept. Asset type: detailed pixel art prop atlas for a side scrolling fantasy game, transparent background. EXACTLY 4 columns and 2 rows, equal cells with broad transparent gutters, no text, no labels, no shadows painted outside objects. Strict side-on orthographic elevation, crisp high-detail PIXEL ART in warm sunlight and sage/white birch woodland palette. Row1 left to right: 1 full slender mature white birch with pale golden-green crown and mossy roots; 2 graceful full willow tree, light airy drooping branches; 3 fallen pale birch log with moss lying horizontally, a jumping obstacle; 4 low broad pale limestone rock ledge topped with grass and tiny flowers. Row2 left to right: 1 ANCIENT STONE ARCH GATE with two narrow square columns and an open doorway through its center, no doors, vines and worn pale limestone; 2 small waist-high rune shrine pedestal with a blue gemstone, clearly magical but weathered; 3 tiny distinct clump of blue medicinal flowers with green leaves and roots; 4 modest traveller supply chest beside a rolled blanket and a leather bottle. All eight objects FULLY within separate cells and not touching one another. Genuinely TRANSPARENT empty pixels, no background scenery, NO people.

## Кайл

Use case: stylized-concept. Asset type: two-pose NPC sprite sheet for the medieval 2D pixel art game Dungeo Hero, genuine transparent background. EXACTLY TWO EQUAL CELLS side by side with transparent gap, full bodies fully inside each cell, no labels or text. SAME human man Kyle in BOTH poses, consistent body proportions and fine crisp PIXEL ART matching detailed Hero Knight. Adult young former caravan companion, brown shoulder-length hair tied loosely, short beard, worn moss-green cloak, cream shirt, brown leather trousers and boots, leather belt and empty scabbard. No helmet, no hat, no weapon above his head. LEFT CELL: upright standing neutral reference pose, head to boot soles fully visible, arms relaxed, looking LEFT. RIGHT CELL: the SAME man seated wounded on the ground, knees bent, one hand holding his side, leaning slightly back against an INVISIBLE tree, looking LEFT with frightened regretful expression. Right pose must have the same head size and anatomical proportions as left, and naturally lower seated height. NO tree, NO blood or gore, NO ground, NO background, NO drop shadows. Genuine alpha transparency. Standing reference is needed for accurate human height calibration; do NOT enlarge the seated man to fill its cell.
