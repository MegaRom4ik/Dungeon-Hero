# Главный герой — 0.3.3

Новые атласы созданы встроенным image_gen по отрисованным контактным листам исходного Hero Knight.
Исходная папка Hero Knight – Pixel Art не редактировалась.

- Assets/Dungeo2D/Art/HeroDetailed/HeroActionsA.png — 24 позы (покой, бег, первый удар).
- Assets/Dungeo2D/Art/HeroDetailed/HeroActionsB.png — 24 позы (второй/третий удары, прыжок, падение, ранение).
- Assets/Dungeo2D/Art/HeroDetailed/HeroDeath.png — 10 поз смерти без крови.

Регистрация записана в HeroRegistration.json. Анализ альфа-канала читает PNG и записывает
метаданные; изображения не изменяются. Исходные белые вспышки оставлены без перерисовки.
CharacterSkin2D и CharacterDetailRenderer2D теперь общие для героя и бандитов;
HeroDetailRenderer2D и BanditDetailRenderer2D выбирают свой дочерний объект рисования.
Физика, C++, тайминги и клипы анимаций не меняются. Для ещё не подключённых состояний
(например, переката) доступен исходный кадр, чтобы избежать зависания изображения.

## Финальный запрос: основные позы

```text
Use case: identity-preserve and precise-object-edit. Asset type: production animated HERO sprite atlas. Upgrade this exact reference sheet of 24 poses into a richly detailed higher-resolution sheet at approximately 2400x880, same 30:11 aspect ratio. EXACTLY 6 columns and 4 rows, same pose registration as reference. These are eight idle poses, ten running poses and six sword attack poses in row-major sequence. All 24 cells must remain present, separate and in the same order. Each reference cell is 100x55 pixels; upscale its canvas and preserve the pose within it. Keep the large unused horizontal margins within cells; never crowd neighboring sword poses. Detailed handcrafted fantasy pixel-painted style matching the improved bandits: fine facial features, layered cloth folds, leather stitching, belt buckles, steel bevels and restrained light reflections. HERO identity in every frame: a young clean-shaven adventurer with short chestnut-brown hair, warm skin, red neck scarf trailing behind, dark navy/royal-blue tunic and armor, polished gray steel shoulder guards, brown leather belt and boots, straight steel sword with simple crossguard, blue shield with red rim. No helmet, no beard. Maintain the right-facing orientation, shield placement and silhouette from the input; do not turn him into a bandit or alter his equipment. No background, no drop shadows, no ground, no UI, no labels, no grid, no lettering, no border, no watermark; true alpha transparency around every sprite and slash. Preserve each pose, pose order and all empty spaces. Use real new fine pixel-painted detail rather than blur or simple upscaling.
```

## Финальный запрос: бой и движение в воздухе

```text
Use case: identity-preserve and precise-object-edit. Asset type: production animated HERO sprite atlas. Upgrade this exact reference sheet of 24 poses into a richly detailed higher-resolution sheet at approximately 2400x880, same 30:11 aspect ratio. EXACTLY 6 columns and 4 rows, all cells present in the SAME row-major order as reference. These are six second sword attack poses, eight third sword attack poses, three jump poses, four falling poses and three hurt poses. Preserve long sword slash shapes, airborne poses, and the white damage-flash silhouette at row 4 column 4. Each reference cell is 100x55 pixels; preserve canvas registration and generous horizontal margins around each pose. Detailed handcrafted fantasy pixel-painted style matching the improved bandits: fine facial features, layered cloth folds, leather stitching, belt buckles, steel bevels and restrained light reflections. HERO identity in every frame: a young clean-shaven adventurer with short chestnut-brown hair, warm skin, red neck scarf trailing behind, dark navy/royal-blue tunic and armor, polished gray steel shoulder guards, brown leather belt and boots, straight steel sword with simple crossguard, blue shield with red rim. No helmet, no beard. Maintain the right-facing orientation, shield placement and silhouette from the input; do not turn him into a bandit or alter his equipment. No background, no drop shadows, no ground, no UI, no labels, no grid, no lettering, no border, no watermark; true alpha transparency around every sprite and slash. Preserve each pose, pose order and all empty spaces. Use real new fine pixel-painted detail rather than blur or simple upscaling.
```

## Финальный запрос: смерть без крови

```text
Use case: identity-preserve and precise-object-edit. Asset type: production animated HERO death sprite atlas. Upgrade this exact reference sheet of 10 poses into a detailed higher-resolution transparent sheet at approximately 2000x800, same 5:2 aspect ratio. EXACTLY 5 columns and 2 rows, same cell order and generous empty spacing as reference, NO blood and NO gore. First cell is the all-white damage silhouette (preserve it); remaining nine frames are sequential falling down to lying still with shield and sword. Maintain every intermediate pose and the final three lying-down frames, do not replace them with standing figures. Keep large transparent margins above the lying poses; do not add a floor. Detailed handcrafted fantasy pixel-painted style matching the improved bandits: fine facial features, layered cloth folds, leather stitching, belt buckles, steel bevels and restrained light reflections. HERO identity in every frame: a young clean-shaven adventurer with short chestnut-brown hair, warm skin, red neck scarf trailing behind, dark navy/royal-blue tunic and armor, polished gray steel shoulder guards, brown leather belt and boots, straight steel sword with simple crossguard, blue shield with red rim. No helmet, no beard. Maintain the right-facing orientation, shield placement and silhouette from the input; do not turn him into a bandit or alter his equipment. No background, no drop shadows, no ground, no UI, no labels, no grid, no lettering, no border, no watermark; true alpha transparency around every sprite and slash. Preserve each pose, pose order and all empty spaces. Use real new fine pixel-painted detail rather than blur or simple upscaling.
```

