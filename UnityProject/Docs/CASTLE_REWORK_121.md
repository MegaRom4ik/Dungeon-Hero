# Человеческий масштаб замка и новые воины

Историческая итерация 121. Композиция, камера, размеры комнаты и рост воинов ниже заменены итерацией 140: см. CASTLE_COMPOSITION_140.md. Исходники рисунков и четыре одиночные встречи сохранены.

Двор теперь разделён на дальние башни и ближнюю галерею нормального масштаба. Дальний слой использует верхнюю часть прежней панорамы с параллаксом .94, ближние арки — меньшие секции с параллаксом .12. Мягкий верхний край галереи и каменные опоры скрывают стыки. Исходная панорама сохранена.

Ширина повторяемого участка каменной кладки уменьшена с 12 до 6 единиц; физическая поверхность земли не переносилась. Боковые двери уменьшены до 54% прежнего размера, лебёдка до 60%, стол лорда до 43%. Камера двора приближена с orthographicSize 4.1 до 3.3; герой сохраняет прежний размер и коллайдер.

Интерьер секретной комнаты уменьшен по ширине с 28 до 16 единиц, высота мебели дополнительно согласована с ростом героя. Комнатные предметы и интерактивные точки перенесены вместе, камера ограничена новым интерьером. Гербы, тайная запись, вход и возврат сохраняют прежнюю механику.

Вместо шести пар бандитов размещены четыре одиночных воина: мечник у X=38 и 232, алебардист у X=123 и 306. Мечник использует C++ kind 1 (50 HP, 5 урона), алебардист — kind 2 (70 HP, 7 урона) с более длинным подготовленным ударом. Новые изображения: Assets/Dungeo2D/Art/Castle121/CastleWarriors121.png, созданные встроенным imagegen. У каждого по четыре подробные позы. Один равномерный масштаб для всего набора вычисляется HumanProportions2D.ScaleFor; опорная фигура обоих имеет высоту 1.5, как герой. Позы поражения естественно ниже. Старый BanditDetailRenderer2D удалён с новых экземпляров, исходный ассет бандитов сохранён.

Вход в секретную комнату открывается после второй одиночной встречи, итог — после четвёртой. Головоломка остаётся необязательной.

CastleChecks120.Run обновлён под четыре встречи и проверяет рост новых воинов, отсутствие прежнего подробного слоя, решётку, мост, комнату, награду, обе ветки исследования и перезапуск. Fixture использует перемещение между контрольными точками и не измеряет ручную сложность.

Результат: проверки головоломки и интеграционный сценарий прошли с четырьмя воинами и пятью native handles. Подтверждены обе ветки исследования, пересечение моста и решётки, вход и возврат из комнаты, однократная награда и сброс при перезапуске; после выхода native handles освобождены. Превью Castle121-*.png находятся в outputs.

## Промпт новых воинов

Use case: stylized-concept. Create a brand-new character sprite atlas for a detailed painterly pixel-art medieval side-scrolling game. Supplied castle image is STYLE/COLOR reference only. Exactly EIGHT separate fully visible sprites on genuine transparent background, STRICT 4 columns by 2 rows equal cells, generous margins and no overlap. TOP ROW: same HUMAN castle swordsman in 4 poses: idle standing facing LEFT, forward walking facing LEFT, clearly committed horizontal sword attack facing LEFT, defeated lying sideways facing LEFT. Helmet with open face, steel plate armor, muted midnight blue tabard with small burgundy trim, practical round shield and one-handed sword. BOTTOM ROW: same HUMAN halberd castle soldier in four corresponding poses idle, walk, attack, lying defeated. Worn steel helmet, chainmail with burgundy surcoat, steel pauldrons, long halberd held diagonally forward LOW with blade at shoulder height or below (not above his head), attack a forward thrust/sweep toward LEFT. Both human adults same anatomical height and body proportions as a normal human hero. Do not make them monsters or giants. Keep each character's body scale consistent across all four poses and common foot/ground baseline within each row. High texture detail, warm subtle rimlight and cold violet shadows matching castle. No blood, no gore, no floor shadows, no other props, no background, text, letters, labels, borders, gridlines or UI. Full heads, weapons and boots visible in each isolated cell.
