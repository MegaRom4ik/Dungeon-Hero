# Dungeon Hero — проект Unity

Проект для **Unity 6000.4.5f1**. В папке находятся сцены, C#-скрипты, графика и музыка Dungeon Hero, а также исходный код нативного модуля C++ и плагины для macOS и Windows x64.

## Открыть в Unity

1. Склонируйте репозиторий. Если у вас уже есть рабочая копия Dungeon Hero, скопируйте из её `Assets` папки `Hero Knight - Pixel Art` и `Bandits - Pixel Art` вместе с их файлами `.meta` в `UnityProject/Assets`.
2. Добавьте папку `UnityProject` в Unity Hub. Если пакеты ещё не скопированы, откройте **Window → Package Manager → My Assets** и импортируйте [Hero Knight – Pixel Art](https://assetstore.unity.com/packages/2d/characters/hero-knight-pixel-art-165188) и [Bandits – Pixel Art](https://assetstore.unity.com/packages/2d/characters/bandits-pixel-art-104130). Сохраните исходные пути и файлы `.meta` из пакетов. До импорта компилятор Unity может сообщать об отсутствующих типах `HeroKnight` и `Bandit`. Если откроется окно Safe Mode, можно выбрать **Ignore** и импортировать пакеты.
3. Дождитесь импорта и нажмите **Play**. Начальная сцена кампании — `Assets/Scenes/MainMenu240.unity`.

Для игрового проекта нужны пакеты Hero Knight и Bandits. Набор [Warrior-Free Animation Set](https://clembod.itch.io/warrior-free-animation-set) можно добавить отдельно для работы с его демонстрационной сценой. Лицензия на [Martial Hero](https://luizmelo.itch.io/martial-hero), который входит в проект, приведена в папке набора.

[Готовые сборки игры](https://github.com/MegaRom4ik/Dungeon-Hero/releases) запускаются отдельно. [История изменений](CHANGELOG.md) · [Нативный модуль](Docs/ARCHITECTURE.md)
