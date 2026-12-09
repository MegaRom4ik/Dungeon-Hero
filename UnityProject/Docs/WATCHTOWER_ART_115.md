# Сторожевая башня у входа в Тёмный лес

Изменяется только изображение кладбища слева на панораме пятой главы: вместо крестов, надгробий и статуи — разрушенная сторожевая башня. Исходный DarkForest100.png сохранён. Новая версия генерируется встроенным imagegen по исходной панораме и сохраняется в Assets/Dungeo2D/Art/Watchtower115/WatchtowerPanorama115.png.

WatchtowerPanorama115.shader смешивает новую картинку с исходной только в левой области. Правая часть и верхние ветви вне области замены читаются из исходной текстуры. Границы смешивания настраиваются в материале. Sprite, положение, PPU, масштаб и коэффициент параллакса .95 исходного фона сохранены. Передний план, персонажи, коллизии и интерактивы не меняются.

Для повторной установки: WatchtowerSetup115.ApplyAndRender в отдельной копии Unity. Генератор DarkForestSetup100 также подключает материал башни.

Проверка: сцена успешно импортирована и отрисована из двух положений камеры. Шейдер без ошибок, коэффициент параллакса .95 сохранён. Сравнение YAML подтвердило, что в сцене изменился только материал одного SpriteRenderer; геометрия, коллайдеры, персонажи и взаимодействия не изменялись. Превью: Watchtower115-entrance.png и Watchtower115-moving.png в папке outputs.

Промпт:

> Use case: precise-object-edit. Edit target: the supplied 3:1 dark fantasy pixel-art game panorama. Replace ONLY the graveyard objects in the LEFT 30 percent of the image (all gravestones, crosses, the shrine with statue and candles) with ONE ruined medieval stone watchtower, a broken battlement and partially collapsed timber lookout roof, dark doorway, narrow arrow slits, crumbled masonry, moss and burgundy ivy, a small warm lantern. Tower stands grounded behind the existing walkable foreground, comparable height to former shrine or slightly taller. Keep the EXACT same composition, aspect ratio, colors, detailed painterly pixel-art texture, lighting and camera. Preserve existing trees behind the new tower and the huge left tree. STRICTLY UNCHANGED: the entire right 68 percent of the panorama including forest, ruined aqueduct, moon, castle, gate, braziers and lower wall. Preserve the sky and upper branches. The new tower must look like part of an abandoned military outpost, no religious imagery, crosses, statues or cemetery left. No characters, UI, labels, text or new ground platform. Seamless restrained local edit only.
