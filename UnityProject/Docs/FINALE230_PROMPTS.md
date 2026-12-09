# Finale230 — imagegen prompts

Mode: built-in `image_gen.imagegen`. No fallback CLI. Original files retained; project assets copied into `Assets/Dungeo2D/Art/Finale230/`. Sprite slicing is performed by Unity import code. Alpha transparency was sampled and validated in Unity (2877 transparent samples for the selected dragon).

## Crater230.png

Use case: stylized-concept. Asset type: production 2D side-scroller game background, wide landscape 1536x1024. A breathtaking dark fantasy scorched impact crater, no characters no dragon no text. Pixel art with detailed deliberate clustered pixels like premium 32-bit action RPG. Huge broken black basalt arches frame left and right, distant ruined gothic castle silhouette, concentric volcanic crater and glowing lava fissures, crimson eclipse in swirling burgundy storm sky, glowing embers, atmospheric layers of mauve smoke and jagged distant mountains. Ground combat plane is a straight horizontal black basalt ledge at 22 percent from bottom, open uncluttered foreground with room for small hero left and giant dragon right. Luminous orange and molten gold against deep plum and midnight navy. Side view orthographic composition, cinematic dramatic rim light, highly polished, no UI no labels no borders.

## Dragon230.png — initial generation

Use case: stylized-concept. Asset type: finished transparent 2D boss sprite for a premium pixel-art side-scrolling dark fantasy RPG. A single colossal ancient obsidian dragon in full body side / three-quarter profile FACING LEFT, head lowered menacingly to left at lower half of composition, long neck, powerful legs, long curled tail toward right, enormous bat wings spread upward, all wing tips and tail fully contained with generous transparent margins. Beautiful highly detailed deliberate pixel clusters, 32-bit game sprite, layered midnight indigo scales, jagged horn crown, violet shadow planes, molten orange cracks between breast scales, ember eyes, glowing open mouth ready to breathe fire to LEFT. Orange rim lighting, dramatic readable silhouette. No floor no rocks no cast background no smoke cloud no fire stream, no other dragons, no panels no text no UI. Genuine transparent background.

## Dragon230.png — selected extraction edit

Input: initial dragon generation. `transparent_background: true`.

Use case: background-extraction. Edit target: the attached dragon sprite. Remove ALL the brown, orange, purple and black BACKGROUND around the dragon, and all background visible THROUGH the gaps between its wings, legs and neck. Preserve the dragon itself exactly and preserve crisp pixel art details, no other changes. Output the isolated complete dragon cutout on genuinely transparent RGBA alpha background. No colored rectangular backdrop, no glow behind the creature, no checkerboard drawn into the image. Keep the same canvas and dragon pose.

## Storm230.png

Input: Crater230.png. `transparent_background: false`.

Use case: lighting-weather. Edit target: the pixel art crater background. Keep exact framing, castle, arches, mountains, crater and straight foreground combat ledge geometry. Transform the SKY and illumination into a catastrophic firestorm, for second phase of dragon battle. Eclipse is covered by churning burning orange clouds, bright forks of gold lightning across dark violet storm sky, vertical columns of volcanic fire far in the background, lava brighter. Smoky magenta atmosphere and cinders. Keep rich deep dark shadows and readable foreground for sprites, same detailed pixel art, no dragon, no characters, no UI or text.

## Dawn230.png

Use case: illustration-story. Asset type: landscape cinematic 2D pixel-art RPG ending background, 1536x1024. A burned medieval village at sunrise, rebuilding begins. No characters (animated game people will be composited separately). Charred wooden cottages and burned beams in distant middle ground left, simple new timber house frame in middle ground right, neat stack of cut planks and stones below it, old village well in distance. Fresh delicate grass coming up between blackened earth. Golden sunrise piercing blue-gray retreating clouds with shafts of warm light, hopeful tranquil mood, faint smoke far on the horizon. Detailed premium pixel art with careful clustered pixels and rich atmosphere, painterly 32-bit RPG background. Straight walkable side-view ground at 22 percent from bottom for compositing human sprites. No text, no UI, no watermark.

## Survivors230.png

`transparent_background: true`.

Use case: stylized-concept. Asset type: production pixel-art human NPC sprite sheet, 1536x1024. Six different rescued medieval village ADULT civilians, all STANDING upright in a single straight horizontal row, full body, each same head-to-foot height, feet on identical baseline. Exactly six equal-width columns, each character completely inside own column with generous empty margin and no overlap. From left: bearded blacksmith with leather apron, woman with russet shawl, elderly farmer with cane, young adult woman with blue dress, male woodworker with green tunic, adult woman with cream headscarf. Ordinary tired human civilians, no weapons no armor, hopeful faces, simple 3/4 side view facing LEFT. Premium detailed 32-bit pixel art, deliberate clustered pixels, warm earth colors, consistent anatomy. All standing adults must have same anatomical height. GENUINE TRANSPARENT BACKGROUND around and between all figures. No ground, no rectangular backdrop, no shadows outside feet, no labels no text no dividers.
