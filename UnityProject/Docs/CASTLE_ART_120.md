# Графика замка и тайной комнаты

Новые изображения созданы встроенным imagegen по стилю существующей DarkForest100.png. Исходные PNG сохранены без перезаписи других ассетов. Рабочая папка: Assets/Dungeo2D/Art/Castle120.

- Courtyard120.png — панорама двора с параллаксом .94.
- SecretStudy120.png — отдельный интерьер секретной комнаты.
- Props120.png — мост, лебёдка, дверь, барельеф, стол и тайник.
- StoneFloor120.png — каменный настил и кладка под ним.

Спрайты регистрируются и нарезаются средствами Unity. Гербы берутся из барельефа; небольшой шейдер ограничивает их круглыми медальонами, не меняя исходную текстуру. Высота видимого каменного настила выровнена по его непрозрачной поверхности. Противники используют существующие анимации и подробные изображения бандитов; их пропорции не менялись.

## Courtyard120.png — промпт

Use case: stylized-concept. Create a brand-new detailed painterly pixel-art background panorama for the SIXTH chapter of a medieval 2D side-scrolling game, castle Redcliffe courtyard. The supplied image is STYLE AND COLOR REFERENCE ONLY. Wide 3:1 panoramic composition. Cold blue violet twilight, stone arches, huge weathered castle walls, arrow slit windows, bridges in the distance, warm lanterns, burgundy banners bearing simple unlettered emblems, a glimpse of fortified throne hall on the far right. Left side a small service gate and ruined watch post, center courtyard masonry and stacked supplies, right side grand closed doors. Side-on camera, same richly textured pixel-painted medieval style as reference. Dense architectural detail but clear readable silhouettes. Groundless backdrop: scenery roots/stonewall bases extend all the way to bottom edge; NO cutaway soil, NO grass platform, NO foreground walkable ledges, NO characters or enemies, NO text, UI, borders, lettering, crosses or graveyard. This will sit behind a separately built stone walkway and scroll with parallax. No near foreground bars obscuring action. Entire image filled, no transparency.

## SecretStudy120.png — промпт

Use case: stylized-concept. Create a richly detailed painterly pixel-art background of a secret medieval castle study, for a side-on 2D game. Wide 3:2 image. Same dark blue violet castle masonry and warm amber lantern palette as the reference image, use reference only for style. Small vaulted stone room, left wooden entrance door, three round empty stone recesses aligned at chest height in the middle wall (the game overlays rotating heraldic discs), a dusty desk with scrolls and books on the right, closed stone wall niche above the desk, cobwebs, stacked old books, subtle carved animal motifs, narrow moonlit window. NO readable text, NO symbols inside the three empty recesses, NO people or enemies. Side view, no strong isometric floor. Lower edge masonry extends into bottom border, no cutaway platform or soil. Maintain visual consistency with a medieval fantasy pixel-art platformer. Entire image filled, opaque.

## Props120.png — промпт

Use case: stylized-concept. Detailed painterly pixel-art transparent sprite atlas for a medieval castle 2D side-scroller. SIX isolated fully visible props, strict 3 columns by 2 rows, generous transparent separation and outer margins. Row1: left heavy wooden-and-iron drawbridge horizontal plank span with chains at its ends; middle weathered wooden winch with coiled rope, small frayed vertical tether visibly reachable by a sword, brass cog; right ornate closed stone doorway with violet banner and dark wooden door. Row2: left cracked stone plaque with three carved heraldic animal heads arranged left to right WOLF, STAG, RAVEN (no letters or text), middle antique wooden writing desk with a sealed parchment and small amber candle; right standalone closed wall niche framed in rough stone and ivy, front facing, small golden scroll within a closed lattice. Same richly detailed dark violet and muted gray medieval stone, burgundy cloth and amber light as supplied style reference. NO background, NO floors, NO characters, NO text, labels, gridlines, or UI. Genuine transparent background. All six objects separated and no overlap, full silhouettes visible.

## StoneFloor120.png — промпт

Use case: stylized-concept. Single horizontal tileable 3:1 stone platform strip for a detailed painterly pixel art medieval 2D side-scrolling castle game. Side elevation, top walkable surface at about 20% down from upper edge: uneven but nearly level worn gray flagstones with very sparse moss, warm lantern highlights and cool blue violet shadows. Below surface, deep cutaway masonry of large ancient stone blocks and cracked mortar, no soil, no roots, no holes, darkening toward lower edge. The upper 15% of canvas is genuinely transparent air, irregular few chipped stone silhouettes around 20% line. Bottom edge and left/right sides fully covered by stone, left and right edges tile seamlessly. No characters, stairs, text, UI or props. Rich texture and readable brick sizes like a medieval fantasy platformer.
